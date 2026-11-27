namespace cc105_pose_proj.Models
{
    public enum SaleStatus
    {
        COMPLETED,
        PENDING,
        VOIDED,
        REFUNDED
    }

    public class Sale
    {
        public long Id { get; set; }
        public required int CashierId { get; set; } // References business.id
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Change { get; set; }
        public SaleStatus Status { get; set; } = SaleStatus.COMPLETED;
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}
