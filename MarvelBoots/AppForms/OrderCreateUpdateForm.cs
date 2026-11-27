using System;
using System.Linq;
using System.Windows.Forms;
using MarvelBoots.Models;
using MarvelBoots.Models.Enums;
using MarvelBoots.Services;

namespace MarvelBoots.AppForms
{
    /// <summary>
    /// Форма авторизации
    /// </summary>
    public partial class OrderCreateUpdateForm : BaseForm
    {
        private readonly Order order;

        public OrderCreateUpdateForm()
        {
            InitializeComponent();
            UserExperienceService.SetTitle($"Новый заказ", this);
        }

        public OrderCreateUpdateForm(Order order)
        {
            InitializeComponent();
            this.order = order;
            UserExperienceService.SetTitle($"Редактирование заказа {order.Date} от {order.User.FullName}", this);
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonAddCartAccent_Click(object sender, EventArgs e)
        {
            var isNew = order == null;

            if (isNew)
            {
                var user = (User)comboBoxUser.SelectedItem;

                if (CartService.CartExistsFor(user))
                {
                    if (IdentityService.Is(Role.Admin))
                    {
                        IdentityService.UserCart = user;
                    }
                    MessageBox.Show($"Корзина для этого пользователя уже существует, наполняйте её", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    IdentityService.UserCart = user;
                    CartService.CreateCartFor(user);

                    MessageBox.Show($"Корзина для этого пользователя создана", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Close();
                return;
            }


            if (MessageBox.Show("Сохранить изменения?", "Изменение заказа",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            CartService.UpdateOrder(order, dateTimePickerDate.Value, comboBoxStatus.Text);
            Close();
        }


        private void OrderCreateUpdateForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "turchaninov_ae_marvelbootsDataSet.User". При необходимости она может быть перемещена или удалена.
            this.userTableAdapter.Fill(this.turchaninov_ae_marvelbootsDataSet.User);
            UserExperienceService.CustomizeControls(splitContainer.Panel1.Controls);
            UserExperienceService.CustomizeControls(splitContainer.Panel2.Controls);
            UserExperienceService.CustomizeControls(tableLayoutPanel1.Controls);
            SelectAuthorizedUsers();

            var isNew = order == null;

            label3.Visible = !isNew;
            comboBoxStatus.Visible = !isNew;
            label2.Visible = !isNew;
            dateTimePickerDate.Visible = !isNew;
            comboBoxUser.Visible = isNew;
            label1.Visible = isNew;

            if (isNew)
            {

                return;
            }

            LoadData();
        }

        private void LoadData()
        {
            dateTimePickerDate.Value = order.Date;
            comboBoxStatus.SelectedItem = order.Status;
        }

        private void SelectAuthorizedUsers()
        {
            comboBoxUser.DataSource = Program.Context.User
                .Where(x => x.UserRole.Name == "Авторизованный пользователь")
                .OrderBy(y => y.FullName).ToList();
        }
    }
}
