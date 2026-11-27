using System;
using System.Drawing;
using System.Windows.Forms;
using MarvelBoots.Constants;
using MarvelBoots.Services;

namespace MarvelBoots.AppForms
{
    public partial class BaseForm : Form
    {
        public BaseForm()
        {
            InitializeComponent();
            splitContainer.Panel1.BackColor = ColorTranslator.FromHtml(AppColors.Extra);

            labelFullName.Text = IdentityService.IsAuthorized
                ? IdentityService.User.FullName + Environment.NewLine + IdentityService.User.UserRole.Name
                : "Гость";

            InvalidateCartVisiblity();
        }

        private void buttonCartAccent_Click(object sender, EventArgs e)
        {
            IdentityService.UserCart = null;
            var orderForm = new OrderForm(CartService.GetCart());
            orderForm.FormClosed += (_, asd) => InvalidateCartVisiblity();
            orderForm.ShowDialog();
        }

        protected void InvalidateCartVisiblity()
        {
            buttonCartAccent.Visible = CartService.CartExists() && GetType() != typeof(OrderForm);
        }

        private void logo_Click(object sender, EventArgs e)
        {
            if (!(GetType() == typeof(LoginForm) || GetType() == typeof(ProductForm)))
            {
                Close();
            }
        }
    }
}
