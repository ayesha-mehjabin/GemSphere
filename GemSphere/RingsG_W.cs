using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class RingsG_W : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public RingsG_W()
        {
            InitializeComponent();
        }

        private void RingsG_W_Load(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query25 = "SELECT item_price FROM items WHERE  item_id = 14";
            string query26 = "SELECT item_name FROM items WHERE  item_id = 14";
            string query27 = "SELECT item_price FROM items WHERE  item_id = 15";
            string query28 = "SELECT item_name FROM items WHERE  item_id = 15";
            string query29 = "SELECT item_price FROM items WHERE  item_id = 16";
            string query30 = "SELECT item_name FROM items WHERE  item_id = 16";
            string query31 = "SELECT item_price FROM items WHERE  item_id = 17";
            string query32 = "SELECT item_name FROM items WHERE  item_id = 17";

            SqlCommand cmd25 = new SqlCommand(query25, con);
            SqlCommand cmd26 = new SqlCommand(query26, con);
            SqlCommand cmd27 = new SqlCommand(query27, con);
            SqlCommand cmd28 = new SqlCommand(query28, con);
            SqlCommand cmd29 = new SqlCommand(query29, con);
            SqlCommand cmd30 = new SqlCommand(query30, con);
            SqlCommand cmd31 = new SqlCommand(query31, con);
            SqlCommand cmd32 = new SqlCommand(query32, con);

            SqlDataReader reader25 = cmd25.ExecuteReader();
            reader25.Read();
            rgwPrice1.Text = "৳ " + reader25["item_price"].ToString();
            reader25.Close();

            SqlDataReader reader26 = cmd26.ExecuteReader();
            reader26.Read();
            rgwName1.Text = reader26["item_Name"].ToString();
            reader26.Close();

            SqlDataReader reader27 = cmd27.ExecuteReader();
            reader27.Read();
            rgwPrice2.Text = "৳ " + reader27["item_price"].ToString();
            reader27.Close();

            SqlDataReader reader28 = cmd28.ExecuteReader();
            reader28.Read();
            rgwName2.Text = reader28["item_Name"].ToString();
            reader28.Close();

            SqlDataReader reader29 = cmd29.ExecuteReader();
            reader29.Read();
            rgwPrice3.Text = "৳ " + reader29["item_price"].ToString();
            reader29.Close();

            SqlDataReader reader30 = cmd30.ExecuteReader();
            reader30.Read();
            rgwName3.Text = reader30["item_Name"].ToString();
            reader30.Close();

            SqlDataReader reader31 = cmd31.ExecuteReader();
            reader31.Read();
            rgwPrice4.Text = "৳ " + reader31["item_price"].ToString();
            reader31.Close();

            SqlDataReader reader32 = cmd32.ExecuteReader();
            reader32.Read();
            rgwName4.Text = reader32["item_Name"].ToString();
            reader32.Close();

            con.Close();
        }

        private void rgwNumericUpDown1_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 14;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgwNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgwAdd1_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 14";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 14";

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
            int itemID = 14;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgwNumericUpDown2_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 15;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgwNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgwAdd2_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 15";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 15";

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
            int itemID = 15;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgwNumericUpDown3_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 16;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgwNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgwAdd3_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 16";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 16";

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
            int itemID = 16;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgwNumericUpDown4_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 17;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgwNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgwAdd4_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 17";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 17";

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
            int itemID = 17;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            this.Hide();
            Woman woman = new Woman();
            woman.ShowDialog();

        }

        private void button43_Click(object sender, System.EventArgs e)
        {

            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();

        }

        private void button44_Click(object sender, System.EventArgs e)
        {

            this.Hide();
            Woman woman = new Woman();
            woman.ShowDialog();


        }

        private void button42_Click(object sender, System.EventArgs e)
        {

            this.Hide();
            Man man = new Man();
            man.ShowDialog();
        }

        private void button45_Click(object sender, System.EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
        }

        private void button40_Click(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "DELETE FROM cart; DBCC CHECKIDENT ('cart', RESEED, 0);";
            string query1 = "DELETE FROM login;";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);

            cmd0.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();

            infoTextBox20.Text = "You have successfully signed up the website.";

            con.Close();
        }

        private void button41_Click(object sender, System.EventArgs e)
        {
            this.Hide();
            ShoppingCart cart = new ShoppingCart();
            cart.ShowDialog();

        }
    }
}
