using cc105_pose_proj.Data;
using cc105_pose_proj.Data.Interfaces;
using cc105_pose_proj.Models;
using cc105_pose_proj.Services.Interfaces;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Services
{
    public class SaleService : BaseService, ISaleService
    {
        private readonly ISaleRepository _saleRepo;

        public SaleService(ISaleRepository? saleRepo = null)
        {
            _saleRepo = saleRepo ?? new SaleRepository();
        }

        public List<Sale> GetSales()
        {
            if (CurrentUser == null) return [];

            if (IsAdmin)
                return _saleRepo.GetAll();

            if (CurrentBusinessId == null)
                return [];

            return _saleRepo.GetByBusinessId(CurrentBusinessId.Value);
        }

        public Sale? GetSaleById(long id)
        {
            if (CurrentUser == null) return null;

            var sale = _saleRepo.GetById(id);
            if (sale == null) return null;

            if (!IsAdmin && sale.CashierId != CurrentBusinessId)
                return null;

            return sale;
        }

        public bool ProcessSale(SaleSummary summary, decimal amountPaid, int businessId, User cashier)
        {
            if (summary.LineItems.Count == 0)
                throw new InvalidOperationException("Cannot complete a sale with an empty cart.");

            if (amountPaid < summary.GrandTotal)
                throw new InvalidOperationException($"Amount paid ({amountPaid:C2}) cannot be less than grand total ({summary.GrandTotal:C2}).");

            var sale = new Sale
            {
                CashierId = businessId,
                SaleDate = DateTime.Now,
                Subtotal = summary.Subtotal,
                Discount = summary.TotalSaved,
                Total = summary.GrandTotal,
                AmountPaid = amountPaid,
                Change = Math.Max(0m, amountPaid - summary.GrandTotal),
                Status = SaleStatus.COMPLETED
            };

            return _saleRepo.CreateSaleTransaction(sale, summary.LineItems, cashier);
        }
    }
}
