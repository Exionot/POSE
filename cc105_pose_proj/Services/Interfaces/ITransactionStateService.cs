using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Services.Interfaces
{
    public interface ITransactionStateService
    {
        bool IsTransactionActive { get; }
        SaleSummary? CurrentSale { get; }

        void StartTransaction();
        void UpdateSale(SaleSummary summary);
        void UpdateChange(decimal change);
        void EndTransaction();

        event EventHandler<SaleSummary?>? TransactionChanged;
        event EventHandler<decimal?>? UpdateChangeRequest;
    }
}
