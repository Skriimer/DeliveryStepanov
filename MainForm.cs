using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DeliveryStepanov
{
    public partial class MainForm : Form
    {
        private readonly User user;

        public MainForm()
        {
            InitializeComponent();
        }

        internal MainForm(User user) : this()
        {
            this.user = user;
        }

        private bool IsCourier
        {
            get { return user.Role == "Курьер"; }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (user == null)
                return;

            userLabel.Text = user.Role;
            if (user.Name != user.Role)
                userLabel.Text = user.Name + " · " + user.Role;
            menuButton.Visible = user.Role == "Администратор";
            orderButton.Visible = !IsCourier;
            assignButton.Visible = !IsCourier;
            cancelButton.Visible = !IsCourier;
            courierBox.Visible = !IsCourier;

            try
            {
                if (!IsCourier)
                    courierBox.DataSource = Db.Read("SELECT Id, Name FROM Users WHERE Role = N'Курьер' ORDER BY Name");
            }
            catch (SqlException)
            {
                infoLabel.Text = "Не удалось загрузить список курьеров.";
            }

            LoadOrders();
        }

        private void LoadOrders(int id = 0)
        {
            try
            {
                grid.DataSource = Db.Orders(IsCourier ? user.Id : 0);
                if (id > 0)
                {
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if ((int)row.Cells[0].Value == id)
                        {
                            grid.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                }

                ShowOrder();
            }
            catch (SqlException)
            {
                infoLabel.Text = "Не удалось загрузить заказы.";
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void orderButton_Click(object sender, EventArgs e)
        {
            using (OrderForm form = new OrderForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadOrders();
            }
        }

        private void menuButton_Click(object sender, EventArgs e)
        {
            using (MenuForm form = new MenuForm())
                form.ShowDialog(this);
        }

        private DataRowView SelectedOrder()
        {
            if (grid.CurrentRow == null)
                return null;

            return grid.CurrentRow.DataBoundItem as DataRowView;
        }

        private void grid_CurrentCellChanged(object sender, EventArgs e)
        {
            if (user != null)
                ShowOrder();
        }

        private void ShowOrder()
        {
            DataRowView order = SelectedOrder();
            nextButton.Enabled = false;
            assignButton.Enabled = false;
            cancelButton.Enabled = false;
            if (order == null)
            {
                infoLabel.Text = "Выберите заказ в таблице.";
                return;
            }

            string status = (string)order["Status"];
            string next = Next(status);
            nextButton.Enabled = next != "";
            nextButton.Text = next == "" ? "Следующий статус" : next;
            assignButton.Enabled = !IsCourier && (status == "Новый" || status == "Готовится" || status == "Готов к выдаче");
            cancelButton.Enabled = assignButton.Enabled;
            infoLabel.Text = "Заказ №" + order["Id"] + "   " + order["Address"] + "   " + order["Phone"];

            if (courierBox.DataSource != null)
            {
                courierBox.SelectedIndex = -1;
                if (order["CourierId"] != DBNull.Value)
                    courierBox.SelectedValue = order["CourierId"];
            }
        }

        private string Next(string status)
        {
            if (IsCourier && status == "Готов к выдаче")
                return "В пути";
            if (IsCourier && status == "В пути")
                return "Доставлен";
            if (!IsCourier && status == "Новый")
                return "Готовится";
            if (!IsCourier && status == "Готовится")
                return "Готов к выдаче";

            return "";
        }

        private void assignButton_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView order = SelectedOrder();
                if (order == null || courierBox.SelectedValue == null)
                    throw new ArgumentException("Выберите заказ и курьера.");

                int id = (int)order["Id"];
                int courier = (int)courierBox.SelectedValue;
                int oldCourier = order["CourierId"] == DBNull.Value ? 0 : (int)order["CourierId"];
                bool saved = Db.Assign(id, courier, oldCourier);
                LoadOrders(id);
                if (!saved)
                    infoLabel.Text = "Назначение или статус уже изменились.";
            }
            catch (ArgumentException error)
            {
                infoLabel.Text = error.Message;
            }
            catch (SqlException)
            {
                infoLabel.Text = "Не удалось назначить курьера.";
            }
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            DataRowView order = SelectedOrder();
            if (order != null)
                SetStatus(order, Next((string)order["Status"]));
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DataRowView order = SelectedOrder();
            if (order != null && cancelButton.Enabled &&
                MessageBox.Show(this, "Отменить заказ?", Text, MessageBoxButtons.YesNo) == DialogResult.Yes)
                SetStatus(order, "Отменён");
        }

        private void SetStatus(DataRowView order, string next)
        {
            if (next == "")
                return;

            try
            {
                int id = (int)order["Id"];
                string old = (string)order["Status"];
                int courier = IsCourier ? user.Id : 0;
                bool saved = Db.Move(id, old, next, courier);
                LoadOrders(id);
                if (!saved)
                    infoLabel.Text = "Статус заказа уже изменился.";
            }
            catch (SqlException)
            {
                infoLabel.Text = "Не удалось сменить статус заказа.";
            }
        }
    }
}
