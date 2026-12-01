using cc105_pose_proj.Forms.Interfaces;
using cc105_pose_proj.Presenters;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.Util;
using System.ComponentModel;
using System.Data;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Forms
{
    public partial class BuyerForm : Form, IBuyerForm
    {
        private readonly BuyerFormPresenter _presenter;
        private readonly DataTable _itemsTable = new();
        public BuyerForm(ITransactionStateService transactionStateService)
        {
            InitializeComponent();
            SetupGridColumns();
            changeLabel.Text = "--";
            LayoutUtil.SetAutoFitEvents(totalsPanel);

            _presenter = new BuyerFormPresenter(this, transactionStateService);
        }

        private void SetupGridColumns()
        {
            _itemsTable.Columns.Add("Name", typeof(string));
            _itemsTable.Columns.Add("Price", typeof(decimal));
            _itemsTable.Columns.Add("Qty", typeof(int));
            _itemsTable.Columns.Add("Discount", typeof(string));
            _itemsTable.Columns.Add("Total", typeof(decimal));

            transactionGrid.DataSource = _itemsTable;
            transactionGrid.Columns["Price"]!.DefaultCellStyle.Format = "C2";
            transactionGrid.Columns["Total"]!.DefaultCellStyle.Format = "C2";
            transactionGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            transactionGrid.Columns["Name"]!.FillWeight = 42f;
            transactionGrid.Columns["Price"]!.FillWeight = 16f;
            transactionGrid.Columns["Qty"]!.FillWeight = 8f;
            transactionGrid.Columns["Discount"]!.FillWeight = 18f;
            transactionGrid.Columns["Total"]!.FillWeight = 16f;
        }

        private void UpdateLayout()
        {
            if (transactionPanel.Visible)
            {
                adPanel.Left = adPanel.Margin.Left;
                transactionPanel.Left = adPanel.Right + adPanel.Margin.Right + transactionPanel.Margin.Left;
            }
            else adPanel.Left = (this.ClientSize.Width - adPanel.Width) / 2;
        }

        public void ShowIdle()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ShowIdle));
                return;
            }

            _itemsTable.Rows.Clear();
            changeLabel.Text = "--";
            transactionPanel.Visible = false;
            UpdateLayout();
        }

        public void ShowTransactionItems(List<LineItem> lineItems)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowTransactionItems(lineItems)));
                return;
            }

            transactionPanel.Visible = true;
            UpdateLayout();

            _itemsTable.Rows.Clear();
            foreach (var line in lineItems)
            {
                DataRow row = _itemsTable.NewRow();
                row["Name"] = line.Name;
                row["Price"] = line.Price;
                row["Qty"] = line.Quantity;
                row["Discount"] = line.AppliedDiscount != null ? line.AppliedDiscount.Name : "N/A";
                row["Total"] = line.LineTotal;
                _itemsTable.Rows.Add(row);
            }
        }

        private void BuyerForm_Resize(object sender, EventArgs e)
        {
            int adPanelPadding = adPanel.Margin.Left + adPanel.Margin.Right;

            adPanel.Width = (this.Width / 2) - adPanelPadding;
            adPanel.Top = adPanel.Margin.Top;
            adPanel.Height = this.Height - (adPanel.Margin.Top + adPanel.Margin.Bottom);

            int transactionPanelPadding = transactionPanel.Margin.Right + transactionPanel.Margin.Left;

            transactionPanel.Width = (this.Width / 2) - transactionPanelPadding;
            transactionPanel.Top = transactionPanel.Margin.Top;
            transactionPanel.Left = adPanel.Right + adPanel.Margin.Right + transactionPanel.Margin.Left;
            transactionPanel.Height = this.Height - (transactionPanel.Margin.Top + transactionPanel.Margin.Bottom);

            UpdateLayout();

            int totalsPanelTop = totalsPanel.Padding.Top;
            foreach(Panel rowPanel in totalsPanel.Controls.OfType<Panel>().OrderBy(r => r.TabIndex))
            {
                var labels = rowPanel.Controls.OfType<Label>().ToList();
                if (labels.Count == 0) continue;

                rowPanel.Top = totalsPanelTop;
                rowPanel.Height = labels.Max(l => l.Height);
                rowPanel.Width = totalsPanel.Width;

                LayoutUtil.FitTotalLabel(labels);

                totalsPanelTop += rowPanel.Height;
            }

            totalsPanel.Height = totalsPanel.Controls.OfType<Panel>().Sum(r => r.Height);
            transactionGrid.Height = transactionPanel.Height - transactionPanel.Padding.Top 
                - transactionPanel.Padding.Bottom - transactionGrid.Margin.Bottom - totalsPanel.Height;

            transactionGrid.Top = transactionPanel.Padding.Top;
            totalsPanel.Top = transactionGrid.Bottom + transactionGrid.Margin.Bottom;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SubTotal { set => subTotalLabel.Text = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SavedTotal { set => discountLabel.Text = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Total { set => totalLabel.Text = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Change { set => changeLabel.Text = value; }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            transactionGrid.DataSource = null;

            base.OnFormClosing(e);
        }
    }
}
