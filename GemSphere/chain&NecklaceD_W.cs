using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class chain_NecklaceD_W : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public chain_NecklaceD_W()
        {
            InitializeComponent();
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chain_NecklaceD_W_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query57 = "SELECT item_price FROM items WHERE  item_id = 30";
            string query58 = "SELECT item_name FROM items WHERE  item_id = 30";
            string query59 = "SELECT item_price FROM items WHERE  item_id = 31";
            string query60 = "SELECT item_name FROM items WHERE  item_id = 31";
            string query61 = "SELECT item_price FROM items WHERE  item_id = 32";
            string query62 = "SELECT item_name FROM items WHERE  item_id = 32";
            string query63 = "SELECT item_price FROM items WHERE  item_id = 33";
            string query64 = "SELECT item_name FROM items WHERE  item_id = 33";

            SqlCommand cmd57 = new SqlCommand(query57, con);
            SqlCommand cmd58 = new SqlCommand(query58, con);
            SqlCommand cmd59 = new SqlCommand(query59, con);
            SqlCommand cmd60 = new SqlCommand(query60, con);
            SqlCommand cmd61 = new SqlCommand(query61, con);
            SqlCommand cmd62 = new SqlCommand(query62, con);
            SqlCommand cmd63 = new SqlCommand(query63, con);
            SqlCommand cmd64 = new SqlCommand(query64, con);

            SqlDataReader reader57 = cmd57.ExecuteReader();
            reader57.Read();
            cdwPrice1.Text = "৳ " + reader57["item_price"].ToString();
            reader57.Close();

            SqlDataReader reader58 = cmd58.ExecuteReader();
            reader58.Read();
            cdwName1.Text = reader58["item_Name"].ToString();
            reader58.Close();

            SqlDataReader reader59 = cmd59.ExecuteReader();
            reader59.Read();
            cdwPrice2.Text = "৳ " + reader59["item_price"].ToString();
            reader59.Close();

            SqlDataReader reader60 = cmd60.ExecuteReader();
            reader60.Read();
            cdwName2.Text = reader60["item_Name"].ToString();
            reader60.Close();

            SqlDataReader reader61 = cmd61.ExecuteReader();
            reader61.Read();
            cdwPrice3.Text = "৳ " + reader61["item_price"].ToString();
            reader61.Close();

            SqlDataReader reader62 = cmd62.ExecuteReader();
            reader62.Read();
            cdwName3.Text = reader62["item_Name"].ToString();
            reader62.Close();

            SqlDataReader reader63 = cmd63.ExecuteReader();
            reader63.Read();
            cdwPrice4.Text = "৳ " + reader63["item_price"].ToString();
            reader63.Close();

            SqlDataReader reader64 = cmd64.ExecuteReader();
            reader64.Read();
            cdwName4.Text = reader64["item_Name"].ToString();
            reader64.Close();

            con.Close();
        }

        private void cdwNumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 30;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cdwNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cdwAdd1_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 30";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 30";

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
            int itemID = 30;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cdwNumericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 31;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cdwNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cdwAdd2_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 31";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 31";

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
            int itemID = 31;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cdwNumericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 32;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cdwNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cdwAdd3_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 32";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 32";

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
            int itemID = 32;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cdwNumericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 33;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cdwNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cdwAdd4_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 33";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 33";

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
            int itemID = 33;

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

            infoTextBox8.Text = "You have successfully signed up the website.";

            con.Close();
        }

        private void button41_Click(object sender, EventArgs e)
        {
            this.Hide();
            ShoppingCart cart = new ShoppingCart();
            cart.ShowDialog();
        }
    }
}
