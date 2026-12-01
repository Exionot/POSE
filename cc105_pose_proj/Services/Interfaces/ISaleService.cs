using cc105_pose_proj.Models;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Services.Interfaces
{
    public interface ISaleService
    {
        List<Sale> GetSales();
        Sale? GetSaleById(long id);
        bool ProcessSale(SaleSummary summary, decimal amountPaid, int businessId, User cashier);
    }
}
