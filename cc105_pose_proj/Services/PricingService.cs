using cc105_pose_proj.Models;

namespace cc105_pose_proj.Services
{
    public class PricingService
    {
        public record LineItem(
            Product Product,
            int Quantity,
            decimal Price,
            Discount? AppliedDiscount,
            decimal DiscountAmount,
            decimal LineTotal,
            string? DisplayName = null
        )
        {
            public string Name => DisplayName ?? Product.Name;
        }

        public record SaleSummary(
            List<LineItem> LineItems,
            decimal Subtotal,
            decimal TotalSaved,
            decimal GrandTotal
        );

        public record CartItem(Product Product, int Quantity);

        public int CalculateTotalQuantityNeeded(Product product, int paidQuantity, List<Discount> discounts)
        {
            Discount? applied = FindBestDiscount(product, discounts);

            if (applied != null && applied.Type == DiscountType.BUY_X_GET_Y && applied.BuyAmount > 0)
            {
                int discountStack = paidQuantity / applied.BuyAmount;
                int freeItems = discountStack * applied.GetAmount;
                return paidQuantity + freeItems;
            }

            return paidQuantity;
        }

        public decimal CalculateSubtotal(Product product, List<Discount> discounts)
        {
            Discount? best = FindBestDiscount(product, discounts);

            if (best == null)
                return product.Price;

            return ApplyDiscount(product.Price, best);
        }

        public SaleSummary CalculateSale(List<CartItem> cart, List<Discount> discounts)
        {
            var lineItems = new List<LineItem>();

            foreach (var cartItem in cart)
            {
                decimal price = cartItem.Product.Price;
                int quantity = cartItem.Quantity;
                Discount? applied = FindBestDiscount(cartItem.Product, discounts);
                decimal discountAmount = 0;

                if (applied != null && applied.Type == DiscountType.BUY_X_GET_Y
                    && applied.BuyAmount > 0 && applied.GetAmount > 0)
                {
                    // Preserve existing semantics: free items per Buy threshold reached by paid qty
                    int freeItems = quantity / applied.BuyAmount * applied.GetAmount;

                    if (freeItems > 0)
                    {
                        lineItems.Add(new LineItem(
                            Product: cartItem.Product,
                            Quantity: freeItems,
                            Price: price,
                            AppliedDiscount: applied,
                            DiscountAmount: freeItems * price,
                            LineTotal: 0m,
                            DisplayName: $"{cartItem.Product.Name} (Free)"
                        ));
                    }

                    lineItems.Add(new LineItem(
                        Product: cartItem.Product,
                        Quantity: quantity,
                        Price: price,
                        AppliedDiscount: null,
                        DiscountAmount: 0m,
                        LineTotal: quantity * price
                    ));

                    continue;
                }

                if (applied != null)
                {
                    switch (applied.Type)
                    {
                        case DiscountType.PERCENTAGE:
                            // Clamp legacy rows already in the DB; round money to centavos
                            decimal pct = Math.Clamp(applied.Value, 0m, 100m);
                            discountAmount = Math.Round(price * (pct / 100m) * quantity, 2, MidpointRounding.AwayFromZero);
                            break;
                        case DiscountType.FIXED:
                            discountAmount = Math.Round(Math.Min(applied.Value, price) * quantity, 2, MidpointRounding.AwayFromZero);
                            break;
                    }
                }

                decimal lineTotal = price * quantity - discountAmount;

                lineItems.Add(new LineItem(
                    Product: cartItem.Product,
                    Quantity: quantity,
                    Price: price,
                    AppliedDiscount: applied,
                    DiscountAmount: discountAmount,
                    LineTotal: lineTotal
                ));
            }
            decimal subTotal = lineItems.Sum(l => l.Price * l.Quantity);
            decimal totalSaved = lineItems.Sum(l => l.DiscountAmount);
            decimal grandTotal = Math.Round(subTotal - totalSaved, 2, MidpointRounding.AwayFromZero);

            return new SaleSummary(
                LineItems: lineItems,
                Subtotal: subTotal,
                TotalSaved: totalSaved,
                GrandTotal: grandTotal
            );
        }

        private static Discount? FindBestDiscount(Product product, List<Discount> activeDiscounts)
        {
            var applicable = activeDiscounts
                .Where(d => d.Active && IsDiscountApplicable(product, d))
                .ToList();

            if (!applicable.Any())
                return null;

            return applicable
                .OrderByDescending(d => CalculateSaving(product.Price, d))
                .First();
        }

        private static decimal CalculateSaving(decimal price, Discount discount)
        {
            return discount.Type switch
            {
                DiscountType.PERCENTAGE => price * (discount.Value / 100m),
                DiscountType.FIXED => Math.Min(discount.Value, price),
                DiscountType.BUY_X_GET_Y => 0m,
                _ => 0m
            };
        }

        private static bool IsDiscountApplicable(Product product, Discount discount)
        {
            if (!discount.EligibleItems.Any())
                return true;

            return discount.EligibleItems.Any(p => p.Id == product.Id);
        }

        private static decimal ApplyDiscount(decimal price, Discount discount)
        {
            return discount.Type switch
            {
                DiscountType.PERCENTAGE
                    => Math.Max(price - price * (discount.Value / 100m), 0),
                DiscountType.FIXED
                    => Math.Max(price - discount.Value, 0),
                _ => price
            };
        }
    }
}
