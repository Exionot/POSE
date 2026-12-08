using cc105_pose_proj.Models;
using cc105_pose_proj.Services;
using System.Data;

namespace cc105_pose_proj.UserControls
{
    public partial class OpenSale : UserControl
    {
        private readonly SaleService _saleService = new();

        private readonly Sale _sale;
        private readonly DataTable _saleItems = new();
        public OpenSale(Sale sale)
        {
            _sale = sale;
            InitializeComponent();
            SetupItemGrid();
            LoadData();
            CenterHeaderLabels();
            FixValueLabels();
            AlignItems();
        }

        private void LoadData()
        {
            saleIdLabel.Text = _sale.Id.ToString();
            saleDateLabel.Text = _sale.CreatedAt.ToString();
            saleCashierLabel.Text = _sale.Cashier.ToString();
            subtotalPriceLabel.Text = _sale.Subtotal.ToString("C2");
            discountAmountLabel.Text = _sale.Discount.ToString("C2");
            totalPriceLabel.Text = _sale.Total.ToString("C2");
            paidAmountLabel.Text = _sale.AmountPaid.ToString("C2");
            changeAmountLabel.Text = _sale.Change.ToString("C2");

            var saleItems = _saleService.GetSaleItems(_sale.Id);
            SetSaleItems(saleItems);
        }

        private void SetupItemGrid()
        {
            _saleItems.Columns.Add("Name", typeof(string));
            _saleItems.Columns.Add("Qty", typeof(int));
            _saleItems.Columns.Add("Price", typeof(decimal));
            _saleItems.Columns.Add("Subtotal", typeof(decimal));

            saleItemGrid.DataSource = _saleItems;
            saleItemGrid.Columns["Price"]!.DefaultCellStyle.Format = "C2";
            saleItemGrid.Columns["Subtotal"]!.DefaultCellStyle.Format = "C2";
            saleItemGrid.Columns["Qty"]!.FillWeight = 25f;
            saleItemGrid.Columns["Price"]!.FillWeight = 50f;
            saleItemGrid.Columns["Subtotal"]!.FillWeight = 50f;
        }

        private void SetSaleItems(List<(String ItemName, int Quantity, decimal Price, decimal Subtotal)> items)
        {
            _saleItems.Clear();
            foreach (var item in items)
            {
                _saleItems.Rows.Add(item.ItemName, item.Quantity, item.Price, item.Subtotal);
            }
        }

        private void FixValueLabels()
        {
            foreach (var row in this.Controls.OfType<Panel>().OrderBy(r => r.TabIndex).Skip(1))
            {
                var valueLabel = row.Controls.OfType<Label>().FirstOrDefault();
                if (valueLabel == null) return;
                
                valueLabel.Left = this.Width - this.Padding.Right - valueLabel.Width;
            }
        }

        private void CenterHeaderLabels()
        {
            var headerLabels = headerPanel.Controls.OfType<Label>();
            int headerContentHeight = headerLabels.Sum(l => l.Height);
            headerPanel.Height = headerPanel.Padding.Top + headerPanel.Padding.Bottom + headerContentHeight;

            int headerY = headerPanel.Padding.Top;
            foreach (Label label in headerLabels.OrderBy(l => l.TabIndex))
            {
                label.Left = (headerPanel.Width - label.Width) / 2;
                label.Top = headerY;
                headerY += label.Height;
            }
        }

        private void AlignItems()
        {
            int y = 0;
            foreach (var control in this.Controls.Cast<Control>().OrderBy(c => c.TabIndex))
            {
                control.Top = y;
                y += control.Height;
            }
        }

        private void OpenSale_Resize(object sender, EventArgs e)
        {
            
        }
    }
}
