using System;
using System.Collections.Generic;
using System.Linq;
using MarvelBoots.CustomControls;
using MarvelBoots.Models;
using MarvelBoots.Models.Enums;
using MarvelBoots.Services;

namespace MarvelBoots.AppForms
{
    /// <summary>
    /// Форма авторизации
    /// </summary>
    public partial class OrdersForm : BaseForm
    {
        private List<Order> cache;

        public OrdersForm()
        {
            InitializeComponent();
            UserExperienceService.SetTitle("Список заказов", this);
            UserExperienceService.CustomizeControls(splitContainer.Panel1.Controls);
            UserExperienceService.CustomizeControls(splitContainer.Panel2.Controls);

            LoadOrders();
        }

        private void LoadOrders()
        {
            flowLayoutPanel1.Controls.Clear();
            if (cache == null)
            {
                cache = Program.Context.Order.OrderByDescending(x => x.Date).ToList();
            }

            Render(cache);
        }

        private void buttonUnauthorize_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InvalidateCacheAndLoad()
        {
            cache = null;
            LoadOrders();
        }

        private void Render(List<Order> orders)
        {
            foreach (var order in orders)
            {
                var card = new OrderCard(order);
                card.OnDetails += () =>
                {
                    if (IdentityService.Is(Role.Admin))
                    {
                        IdentityService.UserCart = order.User;
                    }

                    var orderForm = new OrderForm(order);
                    orderForm.FormClosed += (_, e) =>
                    {
                        InvalidateCacheAndLoad();
                    };
                    orderForm.ShowDialog();
                };

                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void buttonNewOrderAccent_Click(object sender, EventArgs e)
        {
            var orderCreateForm = new OrderCreateUpdateForm();
            orderCreateForm.FormClosed += (_, ads) =>
            {
                InvalidateCacheAndLoad();
            };
            orderCreateForm.ShowDialog();
        }
    }
}
