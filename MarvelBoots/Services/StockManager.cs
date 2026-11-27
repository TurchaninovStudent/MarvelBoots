using System.Data;
using System.Linq;
using MarvelBoots.Constants;
using MarvelBoots.Exceptions;
using MarvelBoots.Models;

namespace MarvelBoots.Services
{
    /// <summary>
    /// Менеджер состояния на складе
    /// </summary>
    public class StockManager
    {
        public static void ValidateStockAndCartNonNegative(int productId, decimal size, int amount)
        {
            var productSize = Program.Context.ProductSize.Where(x => x.ProductId == productId && x.Size == size).First();

            var cart = CartService.GetCart();

            var cartAmount = cart.OrderProduct
                .Where(x => x.ProductId == productId && x.Size == size)
                .Sum(y => y.Amount);

            var toBeOrdered = cartAmount + amount;

            if (productSize.Stock < toBeOrdered)
            {
                throw new ValidationException($"По товару {productSize.Product.Name}, Вы пытаетесь заказать {toBeOrdered}, что больше чем на складе: {productSize.Stock}");
            }
        }

        public static void ValidateStockAndCartNonNegative(Order order)
        {
            foreach (var orderProduct in order.OrderProduct)
            {
                ValidateStockAndCartNonNegative(orderProduct.ProductId, orderProduct.Size, orderProduct.Amount);
            }
        }

        /// <summary>
        /// Пересчитать склад после удаления
        /// </summary>
        public static void RecalculateStock()
        {
            var allProductSizes = Program.Context.ProductSize.ToList();
            foreach (var ps in allProductSizes)
            {
                ps.Stock = ps.InitialStock;
            }

            var confirmedOrders = Program.Context.Order.Where(o =>
                o.Status == OrderConstants.Confirmed
                && OrderConstants.OpenPeriodId < o.IdOrder).ToList();

            foreach (var order in confirmedOrders)
            {
                foreach (var op in order.OrderProduct)
                {
                    var ps = Program.Context.ProductSize.Where(prs =>
                        prs.ProductId == op.ProductId
                        && prs.Size == op.Size).FirstOrDefault();

                    ps.Stock -= op.Amount;
                }
            }

            Program.Context.SaveChanges();
        }
    }
}
