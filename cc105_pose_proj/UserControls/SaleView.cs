using System.ComponentModel;
using System.Data;
using Krypton.Toolkit;
using cc105_pose_proj.Models;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Presenters;
using cc105_pose_proj.Services;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls.Interfaces;
using cc105_pose_proj.Forms;

namespace cc105_pose_proj.UserControls
{
    public partial class SaleView : UserControl, ISaleView
    {
        public event EventHandler<RangePeriod>? RangePeriodChanged;
        public event EventHandler<long>? OpenSaleRequest;
        public event EventHandler? BackRequest;

        private readonly SaleViewPresenter _presenter;
        private readonly DataTable _topProducts = new();
        private readonly DataTable _sales = new();
        private bool _isBindingRangePeriods;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Day
        {
            get => dayLabel.Text;
            set => dayLabel.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Month
        {
            get => monthLabel.Text;
            set => monthLabel.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Year
        {
            get => yearLabel.Text;
            set => yearLabel.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DailyRevenue
        {
            get => dailyRevenueLabel.Text;
            set => dailyRevenueLabel.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MonthlyRevenue
        {
            get => monthlyRevenueLabel.Text;
            set => monthlyRevenueLabel.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string YearlyRevenue
        {
            get => yearlyRevenueLabel.Text;
            set => yearlyRevenueLabel.Text = value;
        }

        public SaleView(INavigator nav, ISaleService saleService)
        {
            InitializeComponent();
            SetupGridColumns();
            _presenter = new SaleViewPresenter(this, nav, saleService);
            backBtn.Click += (_, _) => BackRequest?.Invoke(this, EventArgs.Empty);
            rangeComboBox.SelectedIndexChanged += (_, _) =>
            {
                if (_isBindingRangePeriods) return;
                if (rangeComboBox.SelectedItem is RangePeriod period)
                    RangePeriodChanged?.Invoke(this, period);
            };
        }

        public void Initialize(Business business)
        {
            _presenter.Initialize(business);
        }

        public void SetRangePeriods(IEnumerable<RangePeriod> periods, RangePeriod selectedPeriod)
        {
            _isBindingRangePeriods = true;
            try
            {
                rangeComboBox.DataSource = periods.ToList();
                rangeComboBox.SelectedItem = selectedPeriod;
            }
            finally
            {
                _isBindingRangePeriods = false;
            }
        }

        public void SetTopProducts(List<(string Name, decimal Price, int TotalSold)> products)
        {
            _topProducts.Rows.Clear();
            for (int i = 0; i < products.Count; i++)
            {
                var item = products[i];
                _topProducts.Rows.Add(i + 1, item.Name, item.Price, item.TotalSold);
            }
        }

        public void SetSales(List<Sale> sales)
        {
            _sales.Rows.Clear();
            foreach (var sale in sales)
            {
                _sales.Rows.Add(sale.Id, sale.CreatedAt);
            }
        }

        public void OpenSaleDialog(Sale sale)
        {
            PopupForm.Open(this, new OpenSale(sale), $"Sale {sale.Id}", showExit: true, customSize: true);
        }

        private void SetupGridColumns()
        {
            _topProducts.Columns.Add("#", typeof(int));
            _topProducts.Columns.Add("Name", typeof(string));
            _topProducts.Columns.Add("Price", typeof(decimal));
            _topProducts.Columns.Add("Total Sold", typeof(int));

            topProductGrid.DataSource = _topProducts;
            topProductGrid.Columns["Price"]!.DefaultCellStyle.Format = "C2";
            topProductGrid.Columns["#"]!.FillWeight = 12f;
            topProductGrid.Columns["Name"]!.FillWeight = 46f;
            topProductGrid.Columns["Price"]!.FillWeight = 21f;
            topProductGrid.Columns["Total Sold"]!.FillWeight = 21f;

            SetupSalesGridColumns();
        }

        private void SetupSalesGridColumns()
        {
            _sales.Columns.Add("Sale ID", typeof(long));
            _sales.Columns.Add("Created At", typeof(DateTime));

            salesGrid.DataSource = _sales;
            salesGrid.Columns["Sale ID"]!.FillWeight = 18f;
            salesGrid.Columns["Created At"]!.FillWeight = 32f;

            var buttonPalette = new KryptonCustomPaletteBase();
            buttonPalette.ButtonStyles.ButtonCustom1.StateCommon.Back.Color1 = Color.Goldenrod;
            buttonPalette.ButtonStyles.ButtonCustom1.StateCommon.Back.ColorStyle = PaletteColorStyle.Solid;
            buttonPalette.ButtonStyles.ButtonCustom1.StateCommon.Border.Rounding = 5F;
            buttonPalette.ButtonStyles.ButtonCustom1.StateCommon.Content.ShortText.Color1 = SystemColors.Control;
            buttonPalette.ButtonStyles.ButtonCustom1.StateCommon.Content.ShortText.Font = new Font("Inter", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            salesGrid.Palette = buttonPalette;

            var openColumn = new KryptonDataGridViewButtonColumn
            {
                Name = "Open",
                HeaderText = string.Empty,
                Text = "Open",
                UseColumnTextForButtonValue = true,
                ButtonStyle = ButtonStyle.Custom1,
                FillWeight = 10f
            };

            salesGrid.Columns.Add(openColumn);
        }

        private void SaleView_Resize(object sender, EventArgs e)
        {
            headerPanel.Width = this.ClientSize.Width - headerPanel.Margin.Left - headerPanel.Margin.Right;
            headerPanel.Top = headerPanel.Margin.Top;
            headerPanel.Left = headerPanel.Margin.Left;

            mainViewPanel.Width = this.ClientSize.Width - mainViewPanel.Margin.Left - mainViewPanel.Margin.Right;
            mainViewPanel.Height =
                this.ClientSize.Height - headerPanel.Height -
                mainViewPanel.Margin.Bottom - mainViewPanel.Margin.Top -
                headerPanel.Margin.Bottom - headerPanel.Margin.Top;
            mainViewPanel.Top = headerPanel.Bottom + headerPanel.Margin.Bottom + mainViewPanel.Margin.Top;
            mainViewPanel.Left = mainViewPanel.Margin.Left;

            rightPanel.Height = mainViewPanel.Height - mainViewPanel.Padding.Top - mainViewPanel.Padding.Bottom;
            rightPanel.Width = (mainViewPanel.Width / 2) - mainViewPanel.Padding.Right - rightPanel.Margin.Left;
            rightPanel.Top = mainViewPanel.Padding.Top;
            rightPanel.Left = mainViewPanel.Width - mainViewPanel.Padding.Right - rightPanel.Width;

            leftPanel.Height = mainViewPanel.Height - mainViewPanel.Padding.Top - mainViewPanel.Padding.Bottom;
            leftPanel.Width = (mainViewPanel.Width / 2) - mainViewPanel.Padding.Left - rightPanel.Margin.Right;
            leftPanel.Top = mainViewPanel.Padding.Top;
            leftPanel.Left = mainViewPanel.Padding.Left;

            salesGrid.Height = leftPanel.Height - salesLabel.Height;
            salesGrid.Top = salesLabel.Bottom;

            revenueStatPanel.Width = rightPanel.ClientSize.Width - rightPanel.Padding.Left - rightPanel.Padding.Right - revenueStatPanel.Margin.Left - revenueStatPanel.Margin.Right;
            revenueStatPanel.Height = (int)(rightPanel.Height * 0.45);
            revenueStatPanel.Top = rightPanel.Padding.Top + revenueStatPanel.Margin.Top;
            revenueStatPanel.Left = rightPanel.Padding.Left + revenueStatPanel.Margin.Left;

            int boxSize = (int)(revenueStatPanel.Height * 0.75);
            int x = 0;
            int maxHeight = 0;
            var revenueBoxes = new (Control Box, Label TitleLabel, Label RevenueLabel)[]
            {
                (dailyPanel, dayLabel, dailyRevenueLabel),
                (monthlyPanel, monthLabel, monthlyRevenueLabel),
                (yearlyPanel, yearLabel, yearlyRevenueLabel)
            };

            foreach (var (box, titleLabel, revenueLabel) in revenueBoxes)
            {
                box.Size = new Size(boxSize, boxSize);
                box.Left = x + box.Margin.Left;
                box.Top = box.Margin.Top;
                x = box.Right + box.Margin.Right;
                maxHeight = Math.Max(maxHeight, box.Bottom + box.Margin.Bottom);

                titleLabel.Top = box.Padding.Top + titleLabel.Margin.Top;
                titleLabel.Left = (box.ClientSize.Width - titleLabel.Width) / 2;

                revenueLabel.Left = (box.ClientSize.Width - revenueLabel.Width) / 2;
                revenueLabel.Top = (box.ClientSize.Height - revenueLabel.Height) / 2;
            }

            revenueBoxContainer.Size = new Size(x, maxHeight);
            revenueBoxContainer.Left = (revenueStatPanel.Width - revenueBoxContainer.Width) / 2;
            revenueBoxContainer.Top = (revenueStatPanel.Height - revenueBoxContainer.Height) / 2;

            productStatPanel.Top = revenueStatPanel.Bottom + revenueStatPanel.Margin.Bottom + productStatPanel.Margin.Top;
            productStatPanel.Left = rightPanel.Padding.Left + productStatPanel.Margin.Left;
            productStatPanel.Width = rightPanel.ClientSize.Width - rightPanel.Padding.Left - rightPanel.Padding.Right - productStatPanel.Margin.Left - productStatPanel.Margin.Right;
            productStatPanel.Height = rightPanel.ClientSize.Height - rightPanel.Padding.Bottom - productStatPanel.Top - productStatPanel.Margin.Bottom;

            topProductLabel.Top = productStatPanel.Padding.Top + topProductLabel.Margin.Top;
            topProductLabel.Left = productStatPanel.Padding.Left + topProductLabel.Margin.Left;

            rangeComboBox.Top = productStatPanel.Padding.Top + rangeComboBox.Margin.Top;
            rangeComboBox.Left = productStatPanel.ClientSize.Width - productStatPanel.Padding.Right - rangeComboBox.Margin.Right - rangeComboBox.Width;

            selectRangeLabel.Left = rangeComboBox.Left - rangeComboBox.Margin.Left - selectRangeLabel.Margin.Right - selectRangeLabel.Width;
            selectRangeLabel.Top = rangeComboBox.Top + (rangeComboBox.Height - selectRangeLabel.Height) / 2;

            int productHeaderBottom = Math.Max(
                topProductLabel.Bottom + topProductLabel.Margin.Bottom,
                Math.Max(
                    rangeComboBox.Bottom + rangeComboBox.Margin.Bottom,
                    selectRangeLabel.Bottom + selectRangeLabel.Margin.Bottom));

            topProductGrid.Top = productHeaderBottom + topProductGrid.Margin.Top;
            topProductGrid.Left = productStatPanel.Padding.Left + topProductGrid.Margin.Left;
            topProductGrid.Width = productStatPanel.ClientSize.Width - productStatPanel.Padding.Left - productStatPanel.Padding.Right - topProductGrid.Margin.Left - topProductGrid.Margin.Right;
            topProductGrid.Height = productStatPanel.ClientSize.Height - productStatPanel.Padding.Bottom - topProductGrid.Top - topProductGrid.Margin.Bottom;
        }

        private void SaleView_Load(object sender, EventArgs e)
        {

        }

        private void salesGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (salesGrid.Columns[e.ColumnIndex].Name != "Open")
                return;

            long saleId = Convert.ToInt64(
                salesGrid.Rows[e.RowIndex].Cells["Sale ID"].Value
            );

            OpenSaleRequest?.Invoke(this, saleId);
        }
    }
}
