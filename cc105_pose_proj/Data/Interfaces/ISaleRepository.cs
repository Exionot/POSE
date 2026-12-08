using cc105_pose_proj.Models;
using MySql.Data.MySqlClient;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Data.Interfaces
{
    public interface ISaleRepository
    {
        List<Sale> GetAll();
        Sale? GetById(long id);
        List<Sale> GetByBusinessId(int businessId);
        List<(String ItemName, int Quantity, decimal Price, decimal Subtotal)> GetSaleItems(long id);
        List<(string Name, decimal Price, int TotalSold)> GetTopProducts(int businessId, DateTime startDate, DateTime endDate);
        bool CreateSaleTransaction(Sale sale, List<LineItem> items, User cashier);
    }
}
