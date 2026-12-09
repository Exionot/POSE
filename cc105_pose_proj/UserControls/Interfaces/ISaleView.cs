using cc105_pose_proj.Models;
using cc105_pose_proj.Services;

namespace cc105_pose_proj.UserControls.Interfaces
{
    public interface ISaleView
    {
        string Day { get; set; }
        string Month { get; set; }
        string Year { get; set; }
        string DailyRevenue { get; set; }
        string MonthlyRevenue { get; set; }
        string YearlyRevenue { get; set; }

        void SetRangePeriods(IEnumerable<RangePeriod> periods, RangePeriod selectedPeriod);
        void SetTopProducts(List<(string Name, decimal Price, int TotalSold)> products);
        void SetSales(List<Sale> sales);
        void OpenSaleDialog(Sale sale);

        event EventHandler<RangePeriod>? RangePeriodChanged;
        event EventHandler<long> OpenSaleRequest;
        event EventHandler? BackRequest;
    }
}
