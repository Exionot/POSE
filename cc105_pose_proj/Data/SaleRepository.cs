using cc105_pose_proj.Data.Interfaces;
using cc105_pose_proj.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using static cc105_pose_proj.Services.PricingService;

namespace cc105_pose_proj.Data
{
    public class SaleRepository : ISaleRepository
    {
        private readonly ProductRepository _productRepo = new();
        private readonly InventoryMovementRepository _movementRepo = new();

        private const string BaseSelectQuery = @"
            select 
                s.id,
                s.cashier_id,
                b.name as cashier_name,
                s.sale_date,
                s.subtotal,
                s.discount,
                s.total,
                s.amount_paid,
                s.`change`,
                s.status,
                s.created_at,
                s.updated_at
            from sales as s
            inner join business as b on s.cashier_id = b.id";

        public List<Sale> GetAll()
        {
            var list = new List<Sale>();
            using var conn = DbConnector.GetConnection();
            conn.Open();

            string query = $"{BaseSelectQuery} order by s.sale_date desc";
            using var cmd = new MySqlCommand(query, conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(CreateSale(reader));
            }

            return list;
        }

        public List<(string Name, decimal Price, int TotalSold)> GetTopProducts(int businessId, DateTime startDate, DateTime endDate)
        {
            var list = new List<(string Name, decimal Price, int TotalSold)>();
            using var conn = DbConnector.GetConnection();
            conn.Open();

            const string query = @"
                select
                    si.name,
                    max(si.price) as price,
                    sum(si.quantity) as total_sold
                from sale_items si
                inner join sales s on si.sale_id = s.id
                where s.cashier_id = @cashier_id
                  and s.status = 'COMPLETED'
                  and s.sale_date >= @start_date
                  and s.sale_date < @end_date
                group by si.product_id, si.name
                order by total_sold desc";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@cashier_id", businessId);
            cmd.Parameters.AddWithValue("@start_date", startDate);
            cmd.Parameters.AddWithValue("@end_date", endDate);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((
                    reader.GetString("name"),
                    reader.GetDecimal("price"),
                    Convert.ToInt32(reader["total_sold"])
                ));
            }

            return list;
        }

        public Sale? GetById(long id)
        {
            using var conn = DbConnector.GetConnection();
            conn.Open();

            string query = $"{BaseSelectQuery} where s.id = @id limit 1";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return CreateSale(reader);
        }

        public List<Sale> GetByBusinessId(int businessId)
        {
            var list = new List<Sale>();
            using var conn = DbConnector.GetConnection();
            conn.Open();

            string query = $"{BaseSelectQuery} where s.cashier_id = @cashier_id order by s.sale_date desc";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@cashier_id", businessId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(CreateSale(reader));
            }

            return list;
        }

        public List<(String ItemName, int Quantity, decimal Price, decimal Subtotal)> GetSaleItems(long id)
        {
            var list = new List<(String ItemName, int Quantity, decimal Price, decimal Subtotal)>();
            using var conn = DbConnector.GetConnection();
            conn.Open();
            string query = @"select
                                name, quantity, price, subtotal
                            from sale_items
                            where sale_id = @id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((
                    reader.GetString("name"),
                    reader.GetInt32("quantity"),
                    reader.GetDecimal("price"),
                    reader.GetDecimal("subtotal")
                    ));
            }
            return list;
        }

        public bool CreateSaleTransaction(Sale sale, List<LineItem> items, User cashier)
        {
            using var conn = DbConnector.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                string query = @"
                    insert into sales 
                        (cashier_id, sale_date, subtotal, discount, total, amount_paid, `change`, status)
                    values 
                        (@cashier_id, @sale_date, @subtotal, @discount, @total, @amount_paid, @change, @status)";

                using var cmd = new MySqlCommand(query, conn, transaction);
                cmd.Parameters.AddWithValue("@cashier_id", sale.Cashier.Id);
                cmd.Parameters.AddWithValue("@sale_date", sale.SaleDate);
                cmd.Parameters.AddWithValue("@subtotal", sale.Subtotal);
                cmd.Parameters.AddWithValue("@discount", sale.Discount);
                cmd.Parameters.AddWithValue("@total", sale.Total);
                cmd.Parameters.AddWithValue("@amount_paid", sale.AmountPaid);
                cmd.Parameters.AddWithValue("@change", sale.Change);
                cmd.Parameters.AddWithValue("@status", sale.Status.ToString());

                cmd.ExecuteNonQuery();
                long saleId = cmd.LastInsertedId;

                if (saleId <= 0)
                {
                    transaction.Rollback();
                    return false;
                }

                string itemQuery = @"
                    insert into sale_items
                        (sale_id, product_id, name, quantity, price, discount, subtotal)
                    values
                        (@sale_id, @product_id, @name, @quantity, @price, @discount, @subtotal)";

                using var itemCmd = new MySqlCommand(itemQuery, conn, transaction);
                var saleIdParam = itemCmd.Parameters.Add("@sale_id", MySqlDbType.Int64);
                var productIdParam = itemCmd.Parameters.Add("@product_id", MySqlDbType.Int32);
                var nameParam = itemCmd.Parameters.Add("@name", MySqlDbType.VarChar);
                var quantityParam = itemCmd.Parameters.Add("@quantity", MySqlDbType.Int32);
                var priceParam = itemCmd.Parameters.Add("@price", MySqlDbType.Decimal);
                var discountParam = itemCmd.Parameters.Add("@discount", MySqlDbType.Decimal);
                var subtotalParam = itemCmd.Parameters.Add("@subtotal", MySqlDbType.Decimal);

                foreach (var line in items)
                {
                    saleIdParam.Value = saleId;
                    productIdParam.Value = line.Product.Id;
                    nameParam.Value = line.Name;
                    quantityParam.Value = line.Quantity;
                    priceParam.Value = line.Price;
                    discountParam.Value = line.DiscountAmount;
                    subtotalParam.Value = line.LineTotal;

                    if (itemCmd.ExecuteNonQuery() <= 0 
                        || !_movementRepo.Add(
                            new InventoryMovement
                            {
                                Product = line.Product,
                                Type = MovementType.SALE_OUT,
                                Quantity = line.Quantity,
                                CreatedBy = cashier
                            }, 
                            conn, transaction) 
                        || !_productRepo.DeductStock(
                            line.Product.Id, line.Quantity, conn, transaction))
                    {
                        transaction.Rollback();
                        return false;
                    }
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static Sale CreateSale(MySqlDataReader reader)
        {
            string statusStr = reader.GetString("status");
            Enum.TryParse<SaleStatus>(statusStr, true, out var status);

            return new Sale
            {
                Id = reader.GetInt64("id"),
                Cashier = new Business
                {
                    Id = reader.GetInt32("cashier_id"),
                    Name = reader.GetString("cashier_name")
                },
                SaleDate = reader.GetDateTime("sale_date"),
                Subtotal = reader.GetDecimal("subtotal"),
                Discount = reader.GetDecimal("discount"),
                Total = reader.GetDecimal("total"),
                AmountPaid = reader.GetDecimal("amount_paid"),
                Change = reader.GetDecimal("change"),
                Status = status,
                CreatedAt = reader.GetDateTime("created_at"),
                UpdatedAt = reader.GetDateTime("updated_at")
            };
        }
    }
}
