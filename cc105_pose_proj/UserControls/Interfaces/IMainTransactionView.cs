using cc105_pose_proj.Models;
using cc105_pose_proj.Util;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.UserControls.Interfaces
{
    public interface IMainTransactionView
    {
        string Subtotal { set; }
        string TotalSaved { set; }
        string GrandTotal { get; set; }
        string? SelectedProductName { get; }

        void SetProductButtons(List<Product> products);
        void FocusFirstRow();
        void SetCartItems(List<LineItem> lineItems);
        void SetProductAvailability(string productName, bool isAvailable);
        void OpenPaymentDialog(decimal total);

        event EventHandler<Product>? ProductSelected;
        event EventHandler? RemoveOneRequest;
        event EventHandler? RemoveAllRequest;
        event EventHandler? ClearCartRequest;
        event EventHandler? BackRequest;
        event EventHandler? CheckoutRequest;
        event EventHandler<PaymentEventArgs> ProcessSaleRequest;
    }
}
