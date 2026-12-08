using cc105_pose_proj.Models;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Services;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls;
using cc105_pose_proj.UserControls.Interfaces;

namespace cc105_pose_proj.Presenters
{
    public class SaleViewPresenter
    {
        private readonly ISaleView _view;
        private readonly INavigator _nav;
        private readonly ISaleService _saleService;
        private readonly Dictionary<long, Sale> _sales = new();
        private Business? _currentBusiness;
        private RangePeriod _selectedPeriod = RangePeriod.Daily;

        public SaleViewPresenter(ISaleView view, INavigator nav, ISaleService saleService)
        {
            _view = view;
            _nav = nav;
            _saleService = saleService;

            _view.BackRequest += (_, _) => _nav.NavigateTo<Home>();
            _view.RangePeriodChanged += OnRangePeriodChanged;
            _view.OpenSaleRequest += OpenSaleRequest;

            _view.SetRangePeriods(Enum.GetValues<RangePeriod>(), _selectedPeriod);
            LoadData();
        }

        public void Initialize(Business business)
        {
            _currentBusiness = business;
            LoadData();
        }

        private void OnRangePeriodChanged(object? sender, RangePeriod period)
        {
            _selectedPeriod = period;
            LoadTopProducts();
        }

        private void OpenSaleRequest(object? sender, long saleId)
        {
            if (!_sales.TryGetValue(saleId, out var sale))
                return;

            _view.OpenSaleDialog(sale);
        }

        private void LoadData()
        {
            var now = DateTime.Now;
            _view.Day = now.ToString("MMM dd");
            _view.Month = now.ToString("MMMM");
            _view.Year = now.ToString("yyyy");

            if (_currentBusiness == null)
            {
                string zeroRevenue = 0m.ToString("C2");
                _view.DailyRevenue = zeroRevenue;
                _view.MonthlyRevenue = zeroRevenue;
                _view.YearlyRevenue = zeroRevenue;
                _view.SetTopProducts([]);
                _view.SetSales([]);
                return;
            }

            var (daily, monthly, yearly) = _saleService.GetRevenueSummary(_currentBusiness.Id, now);
            _view.DailyRevenue = daily.ToString("C2");
            _view.MonthlyRevenue = monthly.ToString("C2");
            _view.YearlyRevenue = yearly.ToString("C2");

            LoadSales();
            LoadTopProducts();
        }

        private void LoadSales()
        {
            if (_currentBusiness == null)
            {
                return;
            }

            var sales = _saleService.GetSalesByBusinessId(_currentBusiness.Id)
                .ToList();

            _sales.Clear();

            foreach (var sale in sales)
                _sales[sale.Id] = sale;

            _view.SetSales(sales);
        }

        private void LoadTopProducts()
        {
            if (_currentBusiness == null)
            {
                _view.SetTopProducts([]);
                return;
            }

            var topProducts = _saleService.GetTopProducts(_currentBusiness.Id, _selectedPeriod, DateTime.Now);
            _view.SetTopProducts(topProducts);
        }
    }
}
