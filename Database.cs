using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DeliveryStepanov
{
    internal class User
    {
        public int Id;
        public string Name;
        public string Role;
    }

    internal class Order
    {
        public string Client;
        public string Phone;
        public string Address;
        public int Dish;
        public int Qty;
        public decimal Price;
        public decimal Fee;
    }

    internal static class Db
    {
        private static string Connection
        {
            get { return ConfigurationManager.ConnectionStrings["Delivery"].ConnectionString; }
        }

        public static DataTable Read(string sql, params SqlParameter[] values)
        {
            using (SqlConnection connection = new SqlConnection(Connection))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(values);
                connection.Open();

                DataTable table = new DataTable();
                using (SqlDataReader reader = command.ExecuteReader())
                    table.Load(reader);

                return table;
            }
        }

        public static int Run(string sql, params SqlParameter[] values)
        {
            using (SqlConnection connection = new SqlConnection(Connection))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(values);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static User Login(string login, string password)
        {
            DataTable users = Read("SELECT Id, Name, Role, [Password] FROM Users WHERE Login = @login",
                new SqlParameter("@login", login));
            if (users.Rows.Count == 0)
                return null;

            DataRow row = users.Rows[0];
            if ((string)row["Password"] != password)
                return null;

            User user = new User();
            user.Id = (int)row["Id"];
            user.Name = (string)row["Name"];
            user.Role = (string)row["Role"];
            return user;
        }

        public static void Save(Order order)
        {
            string sql = @"INSERT INTO Orders (Client, Phone, Address, DishId, Qty, Price, Fee)
                VALUES (@client, @phone, @address, @dish, @qty, @price, @fee)";

            using (SqlConnection connection = new SqlConnection(Connection))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@client", order.Client);
                command.Parameters.AddWithValue("@phone", order.Phone);
                command.Parameters.AddWithValue("@address", order.Address);
                command.Parameters.AddWithValue("@dish", order.Dish);
                command.Parameters.AddWithValue("@qty", order.Qty);
                command.Parameters.AddWithValue("@price", order.Price);
                command.Parameters.AddWithValue("@fee", order.Fee);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static DataTable Orders(int courier)
        {
            return Read(@"SELECT o.Id, o.Client, o.Phone, o.Address, m.Name AS Dish, r.Name AS Restaurant,
                o.Qty, o.Price * o.Qty + o.Fee AS Total, o.Status, u.Name AS Courier, o.CourierId
                FROM Orders o
                JOIN Menu m ON m.Id = o.DishId
                JOIN Restaurants r ON r.Id = m.RestaurantId
                LEFT JOIN Users u ON u.Id = o.CourierId
                WHERE @courier = 0 OR o.CourierId = @courier
                ORDER BY o.Id DESC", new SqlParameter("@courier", courier));
        }

        public static DataTable Menu()
        {
            return Read(@"SELECT m.Id, r.Name + N' · ' + m.Name AS Dish, m.Price, r.Fee
                FROM Menu m JOIN Restaurants r ON r.Id = m.RestaurantId ORDER BY r.Name, m.Name");
        }

        public static bool Assign(int id, int courier, int oldCourier)
        {
            string sql = @"UPDATE Orders SET CourierId = @courier
                WHERE Id = @id AND ISNULL(CourierId, 0) = @old
                AND Status IN (N'Новый', N'Готовится', N'Готов к выдаче')";
            return Run(sql, new SqlParameter("@id", id), new SqlParameter("@courier", courier),
                new SqlParameter("@old", oldCourier)) == 1;
        }

        public static bool Move(int id, string old, string next, int courier)
        {
            string sql = @"UPDATE Orders SET Status = @next
                WHERE Id = @id AND Status = @old AND (@courier = 0 OR CourierId = @courier)";
            return Run(sql, new SqlParameter("@id", id), new SqlParameter("@old", old),
                new SqlParameter("@next", next), new SqlParameter("@courier", courier)) == 1;
        }
    }
}
