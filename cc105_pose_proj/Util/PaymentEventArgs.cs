namespace cc105_pose_proj.Util
{
    public class PaymentEventArgs : EventArgs
    {
        public decimal AmountPaid { get; }
        public decimal Change {  get; }

        public PaymentEventArgs(decimal ampuntPaid, decimal change)
        {
            AmountPaid = ampuntPaid;
            Change = change;
        }
    }
}
