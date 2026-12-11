using cc105_pose_proj.Data;
using cc105_pose_proj.Data.Interfaces;
using cc105_pose_proj.Models;
using cc105_pose_proj.Services.Interfaces;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Services
{
    public enum RangePeriod
    {
        Daily,
        Monthly,
        Yearly
    }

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

        public List<Sale> GetSalesByBusinessId(int businessId)
        {
            if (CurrentUser == null) return [];
            if (!IsAdmin && CurrentBusinessId != businessId) return [];

            return _saleRepo.GetByBusinessId(businessId);
        }

        public Sale? GetSaleById(long id)
        {
            if (CurrentUser == null) return null;

            var sale = _saleRepo.GetById(id);
            if (sale == null) return null;

            if (!IsAdmin && sale.Cashier.Id != CurrentBusinessId)
                return null;

            return sale;
        }

        public List<(String ItemName, int Quantity, decimal Price, decimal Subtotal)> GetSaleItems(long id)
        {
            if (CurrentUser == null) return [];

            return _saleRepo.GetSaleItems(id);
        }

        public (decimal Daily, decimal Monthly, decimal Yearly) GetRevenueSummary(int businessId, DateTime? referenceDate = null)
        {
            if (CurrentUser == null) return (0m, 0m, 0m);
            if (!IsAdmin && CurrentBusinessId != businessId) return (0m, 0m, 0m);

            var date = referenceDate ?? DateTime.Today;
            var completedSales = _saleRepo.GetByBusinessId(businessId)
                .Where(s => s.Status == SaleStatus.COMPLETED)
                .ToList();

            decimal daily = completedSales
                .Where(s => s.SaleDate.Date == date.Date)
                .Sum(s => s.Total);

            decimal monthly = completedSales
                .Where(s => s.SaleDate.Year == date.Year && s.SaleDate.Month == date.Month)
                .Sum(s => s.Total);

            decimal yearly = completedSales
                .Where(s => s.SaleDate.Year == date.Year)
                .Sum(s => s.Total);

            return (daily, monthly, yearly);
        }

        public List<(string Name, decimal Price, int TotalSold)> GetTopProducts(int businessId, RangePeriod period, DateTime? referenceDate = null)
        {
            if (CurrentUser == null) return [];
            if (!IsAdmin && CurrentBusinessId != businessId) return [];

            var date = (referenceDate ?? DateTime.Today).Date;
            var (startDate, endDate) = period switch
            {
                RangePeriod.Daily => (date, date.AddDays(1)),
                RangePeriod.Monthly => (new DateTime(date.Year, date.Month, 1), new DateTime(date.Year, date.Month, 1).AddMonths(1)),
                RangePeriod.Yearly => (new DateTime(date.Year, 1, 1), new DateTime(date.Year + 1, 1, 1)),
                _ => throw new ArgumentOutOfRangeException(nameof(period), period, null)
            };

            return _saleRepo.GetTopProducts(businessId, startDate, endDate);
        }

        public bool ProcessSale(SaleSummary summary, decimal amountPaid, int businessId, User cashier)
        {
            if (summary.LineItems.Count == 0)
                throw new InvalidOperationException("Cannot complete a sale with an empty cart.");

            if (summary.GrandTotal < 0)
                throw new InvalidOperationException("Grand total cannot be negative.");

            if (amountPaid < summary.GrandTotal)
                throw new InvalidOperationException($"Amount paid ({amountPaid:C2}) cannot be less than grand total ({summary.GrandTotal:C2}).");

            var sale = new Sale
            {
                Cashier = new Business
                {
                    Id = businessId,
                    Name = cashier.Business?.Name ?? string.Empty
                },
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
