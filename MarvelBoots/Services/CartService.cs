using System;
using System.Linq;
using System.Windows.Forms;
using MarvelBoots.Constants;
using MarvelBoots.Exceptions;
using MarvelBoots.Models;
using MarvelBoots.Models.Enums;

namespace MarvelBoots.Services
{
    /// <summary>
    /// Сервис для корзины товаров
    /// </summary>
    public static class CartService
    {
        /// <summary>
        /// Пользователь может редактировать заказ
        /// </summary>
        public static bool CanEditAndConfirm(Order order)
            => (IdentityService.Is(Role.Admin) || GetCart().IdOrder == order.IdOrder)
            && order.IdOrder > OrderConstants.OpenPeriodId;

        /// <summary>
        /// Пользователь может удалять заказ
        /// </summary>
        public static bool CanDelete(Order order)
            => order.IdOrder > OrderConstants.OpenPeriodId;

        /// <summary>
        /// Получить владельца корзины
        /// </summary>
        public static User GetCartOwner()
            => IdentityService.UserCart ?? IdentityService.User;

        /// <summary>
        /// Создать новую корзину для пользователя
        /// </summary>
        public static Order CreateCartFor(User user)
        {
            var order = new Order
            {
                User = user,
                Status = OrderConstants.Cart,
                Date = DateTime.Now
            };
            Program.Context.Order.Add(order);
            Program.Context.SaveChanges();
            return order;
        }

        /// <summary>
        /// Получить корзину
        /// </summary>
        public static Order GetCart()
        {
            var cartOwner = GetCartOwner();
            if (cartOwner == null)
            {
                return null;
            }

            return Program.Context.Order
                .Where(x => x.UserId == cartOwner.IdUser &&
                    x.Status == OrderConstants.Cart)
                .FirstOrDefault();
        }

        /// <summary>
        /// Корзина существует
        /// </summary>
        public static bool CartExists()
            => GetCart() != null;

        /// <summary>
        /// Корзина существует для пользователя
        /// </summary>
        public static bool CartExistsFor(User user)
            => Program.Context.Order
                .Where(x => x.UserId == user.IdUser &&
                    x.Status == OrderConstants.Cart)
                .FirstOrDefault() != null;

        /// <summary>
        /// Получить существующую корзину или создать новую
        /// </summary>
        public static Order GetOrCreateCart()
        {
            var existing = GetCart();
            if (existing == null)
            {
                return CreateCartFor(GetCartOwner());
            }

            return existing;
        }

        /// <summary>
        /// Добавить продукт в корзину
        /// </summary>
        public static void AddOrUpdateOrderProduct(Product product, decimal size, int amount)
        {
            var cart = GetCart();

            var existing = cart.OrderProduct.FirstOrDefault(x => x.ProductId == product.IdProduct);
            if (existing != null)
            {
                existing.Amount++;
                Program.Context.SaveChanges();
                return;
            }

            var orderProduct = new OrderProduct
            {
                OrderId = cart.IdOrder,
                ProductId = product.IdProduct,
                Size = size,
                Amount = amount,
                CategoryId = product.CategoryId,
                ManufacturerId = product.ManufacturerId,
                PricePerUnit = product.Price,
            };

            Program.Context.OrderProduct.Add(orderProduct);
            Program.Context.SaveChanges();
        }

        /// <summary>
        /// Удалить продукт из корзины
        /// </summary>
        public static bool RemoveOrderProduct(OrderProduct product)
        {
            if (MessageBox.Show("Удалить товар?", "Удаление товара",
                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return false;
            }

            try
            {
                StockManager.RecalculateStock();
                Program.Context.OrderProduct.Remove(product);
                Program.Context.SaveChanges();
                MessageBox.Show("Товар успешно удалён из корзины!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить товар: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        public static bool DeleteOrder(Order order)
        {
            if (MessageBox.Show("Удалить заказ?", "Удаление заказа",
                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return false;
            }

            try
            {
                if (order.UserId == IdentityService.UserCart.IdUser)
                {
                    IdentityService.UserCart = null;
                }

                Program.Context.Order.Remove(order);
                Program.Context.SaveChanges();
                MessageBox.Show("Заказ успешно удалён!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить заказ: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        public static void NonEmpty(Order order)
        {
            if (order.OrderProduct.Count() == 0)
            {
                throw new ValidationException("Нельзя подтвердить заказ без товарных позиций.");
            }
        }

        public static void UpdateOrder(Order order, DateTime date, string status)
        {
            try
            {
                if (order.Status == OrderConstants.Cart && status == OrderConstants.Confirmed)
                {
                    NonEmpty(order);
                    StockManager.ValidateStockAndCartNonNegative(order);

                    if (!IdentityService.Is(Role.Admin))
                    {
                        if (MessageBox.Show("Оформить заказ? Операция необратима", "Оформление заказа",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        {
                            return;
                        }
                    }
                }
                else
                {
                    IdentityService.UserCart = order.User;
                }


                order.Date = date;
                order.Status = status;
                Program.Context.SaveChanges();

                StockManager.RecalculateStock();
                MessageBox.Show("Заказ успешно оформлен!", "Успех",
                      MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось оформить заказ: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
