using cc105_pose_proj.Forms;
using cc105_pose_proj.Models;

namespace cc105_pose_proj.UserControls
{
    public partial class EditStock : UserControl, IDialogControl
    {
        public event EventHandler<DialogResult>? RequestClose;
        private readonly int _currentStock;
        private bool IsAdjust;
        public int AdjustedQuantity { get; private set; }
        public MovementType SelectedType { get; private set; }

        public EditStock(int stock = 0)
        {
            _currentStock = stock;
            InitializeComponent();
        }

        private void EditStock_Load(object sender, EventArgs e)
        {
            buttonPanel.Left = (this.ClientSize.Width - buttonPanel.Width) / 2;
            movementReasonComboBox.DataSource = MovementReasonItem.All;
            movementReasonComboBox.SelectedIndex = -1;
        }

        private void confirmBtn_Click(object sender, EventArgs e)
        {
            if (movementReasonComboBox.SelectedItem is not MovementReasonItem selected)
            {
                ShowError("Select a reason first.");
                return;
            }

            if (!int.TryParse(quantityField.Text.Trim(), out int quantity) || quantity < 0)
            {
                ShowError("Enter a valid number (0 or greater).");
                return;
            }

            if (IsAdjust)
            {
                if (selected.Type == MovementType.ADJUST_IN && quantity < _currentStock)
                {
                    ShowError($"Adjustment (+) total must be at least current stock ({_currentStock}).");
                    return;
                }
                if (selected.Type == MovementType.ADJUST_OUT && quantity > _currentStock)
                {
                    ShowError($"Adjustment (−) total must be at most current stock ({_currentStock}).");
                    return;
                }
                if (quantity == _currentStock)
                {
                    ShowError("Total stock is already at that value — nothing to adjust.");
                    return;
                }

                SelectedType = selected.Type;
                AdjustedQuantity = Math.Abs(quantity - _currentStock);
            }
            else
            {
                if (quantity == 0)
                {
                    ShowError("Quantity must be greater than 0.");
                    return;
                }

                SelectedType = selected.Type;
                AdjustedQuantity = quantity;
            }

            RequestClose?.Invoke(this, DialogResult.OK);
        }

        private static void ShowError(string message) =>
            MessageBox.Show(message, "Edit Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void movementReasonComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (movementReasonComboBox.SelectedItem is not MovementReasonItem selected)
                return;

            IsAdjust = selected.Type is MovementType.ADJUST_IN or MovementType.ADJUST_OUT;

            quantityLabel.Text = IsAdjust ? "Total Stock" : "Quantity";
            quantityField.Text = IsAdjust ? _currentStock.ToString() : "0";
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            RequestClose?.Invoke(this, DialogResult.Cancel);
        }
    }
}
