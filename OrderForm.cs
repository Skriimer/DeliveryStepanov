using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DeliveryStepanov
{
    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            try
            {
                dishBox.DataSource = Db.Menu();
            }
            catch (SqlException)
            {
                errorLabel.Text = "Не удалось загрузить меню.";
            }
        }

        private void ValueChanged(object sender, EventArgs e)
        {
            DataRowView dish = dishBox.SelectedItem as DataRowView;
            saveButton.Enabled = dish != null;
            if (dish == null)
            {
                totalLabel.Text = "";
                return;
            }

            decimal price = (decimal)dish["Price"];
            decimal fee = (decimal)dish["Fee"];
            totalLabel.Text = string.Format("{0:N2} × {1} + доставка {2:N2} = {3:N2} ₽",
                price, qtyBox.Value, fee, price * qtyBox.Value + fee);
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView dish = dishBox.SelectedItem as DataRowView;
                Order order = new Order();
                order.Client = clientText.Text.Trim();
                order.Phone = phoneText.Text.Trim();
                order.Address = addressText.Text.Trim();
                if (dish == null || order.Client == "" || order.Phone == "" || order.Address == "")
                    throw new ArgumentException("Заполните имя, телефон, адрес и выберите блюдо.");

                order.Dish = (int)dish["Id"];
                order.Qty = (int)qtyBox.Value;
                order.Price = (decimal)dish["Price"];
                order.Fee = (decimal)dish["Fee"];

                Db.Save(order);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException error)
            {
                errorLabel.Text = error.Message;
            }
            catch (SqlException)
            {
                errorLabel.Text = "Не удалось сохранить заказ.";
            }
        }
    }
}
