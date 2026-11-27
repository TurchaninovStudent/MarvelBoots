using System;
using System.Linq;
using MarvelBoots.Constants;
using MarvelBoots.CustomControls;
using MarvelBoots.Models;
using MarvelBoots.Services;

namespace MarvelBoots.AppForms
{
    /// <summary>
    /// Форма заказов
    /// </summary>
    public partial class OrderForm : BaseForm
    {
        private readonly Order order;

        public OrderForm(Order order)
        {
            InitializeComponent();

            this.order = order;

            buttonConfirmAccent.Visible = CartService.CanEditAndConfirm(order);
            buttonEditAccent.Visible = CartService.CanEditAndConfirm(order);
            buttonDeleteAccent.Visible = CartService.CanDelete(order);

            UserExperienceService.SetTitle(order.Status == OrderConstants.Cart
                && order.User.IdUser == IdentityService.User.IdUser
                ? "Ваша корзина" : $"Детали заказа от {order.User.FullName}", this);
            UserExperienceService.CustomizeControls(splitContainer.Panel1.Controls);
            UserExperienceService.CustomizeControls(splitContainer.Panel2.Controls);

            Render();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Render()
        {
            flowLayoutPanel1.Controls.Clear();
            buttonConfirmAccent.Enabled = order.OrderProduct.Count > 0
                && order.Status == OrderConstants.Cart;

            foreach (var product in order.OrderProduct)
            {
                var card = new OrderProductCard(product);
                card.OnRemove += () =>
                {
                    if (CartService.RemoveOrderProduct(product))
                    {
                        Render();
                    }
                };
                flowLayoutPanel1.Controls.Add(card);
            }

            labelTotal.Text = $"Итого по заказу: {order.OrderProduct.Sum(x => x.Amount * x.PricePerUnit)} руб.";
            labelDate.Text = $"Дата: {order.Date.ToLongDateString()}";
        }

        private void buttonConfirmAccent_Click(object sender, EventArgs e)
        {
            CartService.UpdateOrder(order, DateTime.Now, OrderConstants.Confirmed);
            Close();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (CartService.DeleteOrder(order))
            {
                StockManager.RecalculateStock();
                Close();
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            var orderCreateForm = new OrderCreateUpdateForm(order);
            orderCreateForm.FormClosed += (_, ads) =>
            {
                Render();
            };
            orderCreateForm.ShowDialog();
        }
    }
}
