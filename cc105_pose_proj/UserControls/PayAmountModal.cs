using cc105_pose_proj.Forms;
using cc105_pose_proj.Util;
using Timer = System.Windows.Forms.Timer;

namespace cc105_pose_proj.UserControls
{
    public partial class PayAmountModal : UserControl, IDialogControl
    {
        public event EventHandler<DialogResult>? RequestClose;
        public decimal PaidAmount { get; private set; }
        public decimal Change { get; private set; }

        private readonly Timer typeTimer = new();
        private readonly decimal _total;

        public PayAmountModal(decimal total)
        {
            InitializeComponent();

            _total = total;

            typeTimer.Interval = 500;
            typeTimer.Tick += TypeStop;
            paidAmountField.KeyPress += InputUtil.DecimalOnly;
        }

        private void PayAmountModal_Load(object sender, EventArgs e)
        {
            paidAmountLabel.CenterHorizontally(this);
            paidAmountField.CenterHorizontally(this);
            buttonPanel.CenterHorizontally(this);
        }

        private void paidAmountField_TextChanged(object sender, EventArgs e)
        {
            typeTimer.Stop();
            typeTimer.Start();
        }
        private void TypeStop(object? sender, EventArgs e)
        {
            typeTimer.Stop();

            if (decimal.TryParse(paidAmountField.Text, out var paidAmount))
            {
                decimal change = paidAmount - _total;

                changeLabel.Text = change.ToString("C2");
            }
        }

        private void confirmBtn_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(paidAmountField.Text, out var paidAmount)
                && paidAmount >= _total)
            {
                decimal change = paidAmount - _total;
                PaidAmount = paidAmount;
                Change = change;

                RequestClose?.Invoke(this, DialogResult.OK);
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            RequestClose?.Invoke(this, DialogResult.Cancel);
        }
    }
}
