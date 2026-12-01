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
        bool CreateSaleTransaction(Sale sale, List<LineItem> items, User cashier);
    }
}
