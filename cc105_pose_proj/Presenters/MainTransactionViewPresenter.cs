using cc105_pose_proj.Forms;
using cc105_pose_proj.Models;
using cc105_pose_proj.Navigation;
using cc105_pose_proj.Services;
using cc105_pose_proj.Services.Interfaces;
using cc105_pose_proj.UserControls;
using cc105_pose_proj.UserControls.Interfaces;
using cc105_pose_proj.Util;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Presenters
{
    public class MainTransactionViewPresenter
    {
        private readonly IMainTransactionView _view;
        private readonly INavigator _nav;
        private readonly IProductService _productService;
        private readonly IDiscountService _discountService;
        private readonly IDialogService _dialogService;
        private readonly PricingService _pricingService;
        private readonly ISaleService _saleService;
        private readonly ITransactionStateService _transactionState;

        private Business? _currentBusiness;
        private List<Discount> _activeDiscounts = [];
        private List<Product> _products = [];
        private readonly List<CartItem> _cart = [];

        public MainTransactionViewPresenter(
                IMainTransactionView view,
                INavigator nav,
                IProductService productService,
                IDiscountService discountService,
                IDialogService dialogService,
                ISaleService saleService,
                ITransactionStateService transactionStateService,
                PricingService? pricingService = null)
        {
            _view = view;
            _nav = nav;
            _productService = productService;
            _discountService = discountService;
            _dialogService = dialogService;
            _saleService = saleService;
            _transactionState = transactionStateService;
            _pricingService = pricingService ?? new PricingService();

            _view.CheckoutRequest += CheckoutRequest;
            _view.ProcessSaleRequest += ProcessSaleRequest;
            _view.ProductSelected += ProductSelected;
            _view.RemoveOneRequest += RemoveOneRequest;
            _view.RemoveAllRequest += RemoveAllRequest;
            _view.ClearCartRequest += ClearCartRequest;
            _view.BackRequest += BackRequest;

            _transactionState.StartTransaction();
        }

        public void LoadData(Business business)
        {
            _currentBusiness = business;

            _activeDiscounts = _discountService.GetDiscounts()
                .Where(d => d.Active && d.CreatedBy.Id == _currentBusiness.Id)
                .ToList();

            _products = _productService.GetProducts()
                .Where(p => p.Business.Id == _currentBusiness.Id)
                .ToList();

            _view.SetProductButtons(_products);
            UpdateSaleSummary();
        }

        private void CheckoutRequest(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                _dialogService.ShowWarning("Add at least one product before checkout.", "Empty Cart");
                return;
            }

            var summary = _transactionState.CurrentSale
                ?? _pricingService.CalculateSale(_cart, _activeDiscounts);
            _view.OpenPaymentDialog(summary.GrandTotal);
        }

        private void ProcessSaleRequest(object? sender, PaymentEventArgs e)
        {
            var cashier = Session.CurrentUser;
            if (cashier == null || _currentBusiness == null)
            {
                _dialogService.ShowError("No active cashier or business session found.", "Session Error");
                return;
            }

            if (_cart.Count == 0)
            {
                _dialogService.ShowWarning("Cannot complete a sale with an empty cart.", "Empty Cart");
                return;
            }

            var summary = _transactionState.CurrentSale ?? _pricingService.CalculateSale(_cart, _activeDiscounts);

            try
            {
                bool success = _saleService.ProcessSale(summary, e.AmountPaid, _currentBusiness.Id, cashier);

                if (success)
                {
                    decimal change = e.AmountPaid - summary.GrandTotal;
                    _transactionState.UpdateChange(change);

                    _dialogService.ShowInfo($"Sale completed successfully!\nChange: {change:C2}", "Transaction Complete");
    
                    _cart.Clear();
                    _transactionState.EndTransaction();
                    LoadData(_currentBusiness);
                    _transactionState.StartTransaction();

                }
                else
                {
                    _dialogService.ShowError("Failed to record the sale transaction. Please try again.", "Transaction Failed");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"An error occurred while processing the sale: {ex.Message}", "Transaction Error");
            }
        }

        private void ProductSelected(object? sender, Product p)
        {
            var existing = _cart.FirstOrDefault(c => c.Product.Id == p.Id);
            int currentPaidQty = existing?.Quantity ?? 0;
            int newPaidQty = currentPaidQty + 1;

            int totalUnitsNeeded = _pricingService.CalculateTotalQuantityNeeded(p, newPaidQty, _activeDiscounts);

            if (totalUnitsNeeded > p.Quantity)
            {
                _dialogService.ShowWarning(
                    $"Cannot add '{p.Name}'. Total items needed ({totalUnitsNeeded} units, including free promotional items) exceeds available stock({ p.Quantity}).",
                    "Insufficient Stock");
                return;
            }

            var candidate = _cart.Select(c => c.Product.Id == p.Id
                ? c with { Quantity = newPaidQty } : c).ToList();
            if (existing == null)
                candidate.Insert(0, new CartItem(p, 1));

            try
            {
                _ = _pricingService.CalculateSale(candidate, _activeDiscounts);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Could not add '{p.Name}': {ex.Message}", "Add Failed");
                return;
            }

            _cart.Clear();
            _cart.AddRange(candidate);

            UpdateSaleSummary();
            _view.FocusFirstRow();
        }

        private void RemoveOneRequest(object? sender, EventArgs e)
        {
            string? name = _view.SelectedProductName;
            if (name == null) return;

            var existing = _cart.FirstOrDefault(c => c.Product.Name == name);
            if (existing == null) return;

            int index = _cart.IndexOf(existing);
            if (existing.Quantity > 1)
            {
                _cart[index] = existing with { Quantity = existing.Quantity - 1 };
            }
            else
            {
                _cart.RemoveAt(index);
            }

            UpdateSaleSummary();
        }

        private void RemoveAllRequest(object? sender, EventArgs e)
        {
            string? name = _view.SelectedProductName;
            if (name == null) return;

            _cart.RemoveAll(c => c.Product.Name == name);
            UpdateSaleSummary();
        }

        private void ClearCartRequest(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) return;

            if (_dialogService.Confirm("Are you sure you want to clear all items?", "Confirm Clear"))
            {
                _cart.Clear();
                UpdateSaleSummary();
            }
        }

        private void BackRequest(object? sender, EventArgs e)
        {
            if (_cart.Count > 0)
            {
                if (!_dialogService.Confirm("Cancel this transaction and go back to home?", "Confirm Exit"))
                    return;
            }

            _transactionState.EndTransaction();
            _nav.NavigateTo<Home>();
        }

        private void UpdateSaleSummary()
        {
            SaleSummary summary = _pricingService.CalculateSale(_cart, _activeDiscounts);

            _view.SetCartItems(summary.LineItems);
            _view.Subtotal = summary.Subtotal.ToString("C2");
            _view.TotalSaved = summary.TotalSaved > 0 ? $"-{summary.TotalSaved:C2}" : "₱0.00";
            _view.GrandTotal = summary.GrandTotal.ToString("C2");

            _transactionState.UpdateSale(summary);

            foreach (var product in _products)
            {
                int inCartPaid = _cart.FirstOrDefault(c => c.Product.Id == product.Id)?.Quantity ?? 0;

                int nextUnitsNeeded = _pricingService.CalculateTotalQuantityNeeded(product, inCartPaid + 1,
                _activeDiscounts);

                _view.SetProductAvailability(product.Name, nextUnitsNeeded <= product.Quantity);
            }
        }
    }
}
