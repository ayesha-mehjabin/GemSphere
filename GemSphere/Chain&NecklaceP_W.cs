using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class Chain_NecklaceP_W : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public Chain_NecklaceP_W()
        {
            InitializeComponent();
        }

        private void Chain_NecklaceP_W_Load(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query65 = "SELECT item_price FROM items WHERE  item_id = 34";
            string query66 = "SELECT item_name FROM items WHERE  item_id = 34";
            string query67 = "SELECT item_price FROM items WHERE  item_id = 35";
            string query68 = "SELECT item_name FROM items WHERE  item_id = 35";
            string query69 = "SELECT item_price FROM items WHERE  item_id = 36";
            string query70 = "SELECT item_name FROM items WHERE  item_id = 36";
            string query71 = "SELECT item_price FROM items WHERE  item_id = 37";
            string query72 = "SELECT item_name FROM items WHERE  item_id = 37";

            SqlCommand cmd65 = new SqlCommand(query65, con);
            SqlCommand cmd66 = new SqlCommand(query66, con);
            SqlCommand cmd67 = new SqlCommand(query67, con);
            SqlCommand cmd68 = new SqlCommand(query68, con);
            SqlCommand cmd69 = new SqlCommand(query69, con);
            SqlCommand cmd70 = new SqlCommand(query70, con);
            SqlCommand cmd71 = new SqlCommand(query71, con);
            SqlCommand cmd72 = new SqlCommand(query72, con);

            SqlDataReader reader65 = cmd65.ExecuteReader();
            reader65.Read();
            cpwPrice1.Text = "৳ " + reader65["item_price"].ToString();
            reader65.Close();

            SqlDataReader reader66 = cmd66.ExecuteReader();
            reader66.Read();
            cpwName1.Text = reader66["item_Name"].ToString();
            reader66.Close();

            SqlDataReader reader67 = cmd67.ExecuteReader();
            reader67.Read();
            cpwPrice2.Text = "৳ " + reader67["item_price"].ToString();
            reader67.Close();

            SqlDataReader reader68 = cmd68.ExecuteReader();
            reader68.Read();
            cpwName2.Text = reader68["item_Name"].ToString();
            reader68.Close();

            SqlDataReader reader69 = cmd69.ExecuteReader();
            reader69.Read();
            cpwPrice3.Text = "৳ " + reader69["item_price"].ToString();
            reader69.Close();

            SqlDataReader reader70 = cmd70.ExecuteReader();
            reader70.Read();
            cpwName3.Text = reader70["item_Name"].ToString();
            reader70.Close();

            SqlDataReader reader71 = cmd71.ExecuteReader();
            reader71.Read();
            cpwPrice4.Text = "৳ " + reader71["item_price"].ToString();
            reader71.Close();

            SqlDataReader reader72 = cmd72.ExecuteReader();
            reader72.Read();
            cpwName4.Text = reader72["item_Name"].ToString();
            reader72.Close();

            con.Close();
        }

        private void cpwNumericUpDown1_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 34;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cpwNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cpwAdd1_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 34";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 34";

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
            int itemID = 34;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cpwNumericUpDown2_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 35;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cpwNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cpwAdd2_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 35";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 35";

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
            int itemID = 35;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cpwNumericUpDown3_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 36;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cpwNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cpwAdd3_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 36";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 36";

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
            int itemID = 36;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cpwNumericUpDown4_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 37;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", cpwNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void cpwAdd4_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 37";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 37";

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
            int itemID = 37;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void button41_Click(object sender, System.EventArgs e)
        {
            this.Hide();
            ShoppingCart cart = new ShoppingCart();
            cart.ShowDialog();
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

            infoTextBox11.Text = "You have successfully signed up the website.";

            con.Close();
        }
    }
}
