using cc105_pose_proj.Models;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Presenters;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls.Interfaces;
using System.ComponentModel;
using System.Data;

namespace cc105_pose_proj.UserControls
{
    public partial class InventoryMovementView : UserControl, IInventoryMovementView
    {
        public event EventHandler? BackRequest;

        private readonly InventoryMovementViewPresenter _presenter;
        private readonly DataTable _movements = new();

        public InventoryMovementView(
            INavigator nav,
            IInventoryMovementService movementService
            )
        {
            InitializeComponent();
            SetupGridColumns();

            _presenter = new InventoryMovementViewPresenter(this, nav, movementService);

            backBtn.Click += (_, _) => BackRequest?.Invoke(this, EventArgs.Empty);
        }

        private void SetupGridColumns()
        {
            _movements.Columns.Add("ID", typeof(int));
            _movements.Columns.Add("Product", typeof(string));
            _movements.Columns.Add("Type", typeof(string));
            _movements.Columns.Add("Quantity", typeof(int));
            _movements.Columns.Add("Created By", typeof(string));
            _movements.Columns.Add("Business", typeof(string));
            _movements.Columns.Add("Created At", typeof(DateTime));

            movementGrid.DataSource = _movements;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<InventoryMovement> AllMovement
        {
            set
            {
                _movements.Rows.Clear();
                foreach (var m in value)
                {
                    DataRow row = _movements.NewRow();
                    row["ID"] = m.Id;
                    row["Product"] = m.Product.Name;
                    row["Type"] = m.Type.ToString();
                    row["Quantity"] = m.Quantity;
                    row["Created By"] = m.CreatedBy.Username;
                    row["Business"] = m.CreatedBy.Business?.Name ?? "N/A";
                    row["Created At"] = m.CreatedAt;
                    _movements.Rows.Add(row);
                }
            }
        }

        private void InventoryMovementView_Resize(object sender, EventArgs e)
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

            movementGrid.Width = mainViewPanel.Width - mainViewPanel.Padding.Left - mainViewPanel.Padding.Right;
            movementGrid.Height = mainViewPanel.Height - mainViewPanel.Padding.Top - mainViewPanel.Padding.Bottom;
            movementGrid.Top = mainViewPanel.Padding.Top;
            movementGrid.Left = mainViewPanel.Padding.Left;
        }
    }
}
