using cc105_pose_proj.Models;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Services.Interfaces
{
    public interface ISaleService
    {
        List<Sale> GetSales();
        List<Sale> GetSalesByBusinessId(int businessId);
        Sale? GetSaleById(long id);
        List<(String ItemName, int Quantity, decimal Price, decimal Subtotal)> GetSaleItems(long id);
        (decimal Daily, decimal Monthly, decimal Yearly) GetRevenueSummary(int businessId, DateTime? referenceDate = null);
        List<(string Name, decimal Price, int TotalSold)> GetTopProducts(int businessId, RangePeriod period, DateTime? referenceDate = null);
        bool ProcessSale(SaleSummary summary, decimal amountPaid, int businessId, User cashier);
    }
}
