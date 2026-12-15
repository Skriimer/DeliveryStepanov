using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DeliveryStepanov
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            LoadMenu();
        }

        private void LoadMenu()
        {
            try
            {
                restaurantBox.DataSource = Db.Read("SELECT Id, Name FROM Restaurants ORDER BY Name");
                menuGrid.DataSource = Db.Menu();
            }
            catch (SqlException)
            {
                resultLabel.Text = "Не удалось загрузить каталог.";
            }
        }

        private void addRestaurantButton_Click(object sender, EventArgs e)
        {
            try
            {
                string name = restaurantText.Text.Trim();
                if (name == "")
                    throw new ArgumentException("Введите название ресторана.");

                Db.Run("INSERT INTO Restaurants (Name, Fee) VALUES (@name, @fee)",
                    new SqlParameter("@name", name), new SqlParameter("@fee", feeBox.Value));
                restaurantText.Clear();
                resultLabel.Text = "Ресторан добавлен.";
                LoadMenu();
            }
            catch (ArgumentException error)
            {
                resultLabel.Text = error.Message;
            }
            catch (SqlException)
            {
                resultLabel.Text = "Не удалось добавить ресторан. Проверьте название.";
            }
        }

        private void addDishButton_Click(object sender, EventArgs e)
        {
            try
            {
                string name = dishText.Text.Trim();
                if (name == "" || restaurantBox.SelectedValue == null || priceBox.Value == 0)
                    throw new ArgumentException("Выберите ресторан, введите название блюда и цену.");

                int restaurant = (int)restaurantBox.SelectedValue;
                Db.Run("INSERT INTO Menu (RestaurantId, Name, Price) VALUES (@restaurant, @name, @price)",
                    new SqlParameter("@restaurant", restaurant), new SqlParameter("@name", name),
                    new SqlParameter("@price", priceBox.Value));
                dishText.Clear();
                resultLabel.Text = "Блюдо добавлено.";
                menuGrid.DataSource = Db.Menu();
            }
            catch (ArgumentException error)
            {
                resultLabel.Text = error.Message;
            }
            catch (SqlException)
            {
                resultLabel.Text = "Не удалось добавить блюдо. Проверьте название.";
            }
        }
    }
}
