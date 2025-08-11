using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class RingsP_W : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public RingsP_W()
        {
            InitializeComponent();
        }

        private void RingsP_W_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query41 = "SELECT item_price FROM items WHERE  item_id = 22";
            string query42 = "SELECT item_name FROM items WHERE  item_id = 22";
            string query43 = "SELECT item_price FROM items WHERE  item_id = 23";
            string query44 = "SELECT item_name FROM items WHERE  item_id = 23";
            string query45 = "SELECT item_price FROM items WHERE  item_id = 24";
            string query46 = "SELECT item_name FROM items WHERE  item_id = 24";
            string query47 = "SELECT item_price FROM items WHERE  item_id = 25";
            string query48 = "SELECT item_name FROM items WHERE  item_id = 25";

            SqlCommand cmd41 = new SqlCommand(query41, con);
            SqlCommand cmd42 = new SqlCommand(query42, con);
            SqlCommand cmd43 = new SqlCommand(query43, con);
            SqlCommand cmd44 = new SqlCommand(query44, con);
            SqlCommand cmd45 = new SqlCommand(query45, con);
            SqlCommand cmd46 = new SqlCommand(query46, con);
            SqlCommand cmd47 = new SqlCommand(query47, con);
            SqlCommand cmd48 = new SqlCommand(query48, con);

            SqlDataReader reader41 = cmd41.ExecuteReader();
            reader41.Read();
            rpwPrice1.Text = "৳ " + reader41["item_price"].ToString();
            reader41.Close();

            SqlDataReader reader42 = cmd42.ExecuteReader();
            reader42.Read();
            rpwName1.Text = reader42["item_Name"].ToString();
            reader42.Close();

            SqlDataReader reader43 = cmd43.ExecuteReader();
            reader43.Read();
            rpwPrice2.Text = "৳ " + reader43["item_price"].ToString();
            reader43.Close();

            SqlDataReader reader44 = cmd44.ExecuteReader();
            reader44.Read();
            rpwName2.Text = reader44["item_Name"].ToString();
            reader44.Close();

            SqlDataReader reader45 = cmd45.ExecuteReader();
            reader45.Read();
            rpwPrice3.Text = "৳ " + reader45["item_price"].ToString();
            reader45.Close();

            SqlDataReader reader46 = cmd46.ExecuteReader();
            reader46.Read();
            rpwName3.Text = reader46["item_Name"].ToString();
            reader46.Close();

            SqlDataReader reader47 = cmd47.ExecuteReader();
            reader47.Read();
            rpwPrice4.Text = "৳ " + reader47["item_price"].ToString();
            reader47.Close();

            SqlDataReader reader48 = cmd48.ExecuteReader();
            reader48.Read();
            rpwName4.Text = reader48["item_Name"].ToString();
            reader48.Close();

            con.Close();
        }

        private void rpwNumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 22;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rpwNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rpwAdd1_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 22";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 22";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlCommand cmd3 = new SqlCommand(query3, con);

            SqlDataReader reader1 = cmd1.ExecuteReader();
            reader1.Read();
            string phone = reader1["phone"].ToString();
            reader1.Close();

            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Read();
            string itemName = reader2["item_name"].ToString();
            reader2.Close();

            SqlDataReader reader3 = cmd3.ExecuteReader();
            reader3.Read();
            string itemPrice = reader3["item_price"].ToString();
            reader3.Close();

            int itemQuantity = 1;
            int itemID = 22;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rpwNumericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 23;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rpwNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rpwAdd2_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 23";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 23";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlCommand cmd3 = new SqlCommand(query3, con);

            SqlDataReader reader1 = cmd1.ExecuteReader();
            reader1.Read();
            string phone = reader1["phone"].ToString();
            reader1.Close();

            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Read();
            string itemName = reader2["item_name"].ToString();
            reader2.Close();

            SqlDataReader reader3 = cmd3.ExecuteReader();
            reader3.Read();
            string itemPrice = reader3["item_price"].ToString();
            reader3.Close();

            int itemQuantity = 1;
            int itemID = 23;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rpwNumericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 24;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rpwNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rpwAdd3_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 24";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 24";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlCommand cmd3 = new SqlCommand(query3, con);

            SqlDataReader reader1 = cmd1.ExecuteReader();
            reader1.Read();
            string phone = reader1["phone"].ToString();
            reader1.Close();

            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Read();
            string itemName = reader2["item_name"].ToString();
            reader2.Close();

            SqlDataReader reader3 = cmd3.ExecuteReader();
            reader3.Read();
            string itemPrice = reader3["item_price"].ToString();
            reader3.Close();

            int itemQuantity = 1;
            int itemID = 24;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rpwNumericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 25;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rpwNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rpwAdd4_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 25";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 25";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlCommand cmd3 = new SqlCommand(query3, con);

            SqlDataReader reader1 = cmd1.ExecuteReader();
            reader1.Read();
            string phone = reader1["phone"].ToString();
            reader1.Close();

            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Read();
            string itemName = reader2["item_name"].ToString();
            reader2.Close();

            SqlDataReader reader3 = cmd3.ExecuteReader();
            reader3.Read();
            string itemPrice = reader3["item_price"].ToString();
            reader3.Close();

            int itemQuantity = 1;
            int itemID = 25;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Woman woman = new Woman();
            woman.ShowDialog();

        }

        private void button43_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }

        private void button44_Click(object sender, EventArgs e)
        {
            this.Hide();
            Woman woman = new Woman();
            woman.ShowDialog();
        }

        private void button42_Click(object sender, EventArgs e)
        {
            this.Hide();
            Man man = new Man();
            man.ShowDialog();
        }

        private void button45_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();

        }

        private void button41_Click(object sender, EventArgs e)
        {
            this.Hide();
            ShoppingCart cart = new ShoppingCart();
            cart.ShowDialog();

        }

        private void button40_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "DELETE FROM cart; DBCC CHECKIDENT ('cart', RESEED, 0);";
            string query1 = "DELETE FROM login;";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);

            cmd0.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();

            infoTextBox21.Text = "You have successfully signed up the website.";

            con.Close();
        }
    }
}
