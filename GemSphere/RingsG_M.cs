using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class RingsG_M : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public RingsG_M()
        {
            InitializeComponent();
        }

        private void RingsG_M_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query105 = "SELECT item_price FROM items WHERE  item_id = 50";
            string query106 = "SELECT item_name FROM items WHERE  item_id = 50";
            string query107 = "SELECT item_price FROM items WHERE  item_id = 51";
            string query108 = "SELECT item_name FROM items WHERE  item_id = 51";
            string query109 = "SELECT item_price FROM items WHERE  item_id = 52";
            string query110 = "SELECT item_name FROM items WHERE  item_id = 52";
            string query111 = "SELECT item_price FROM items WHERE  item_id = 53";
            string query112 = "SELECT item_name FROM items WHERE  item_id = 53";

            SqlCommand cmd105 = new SqlCommand(query105, con);
            SqlCommand cmd106 = new SqlCommand(query106, con);
            SqlCommand cmd107 = new SqlCommand(query107, con);
            SqlCommand cmd108 = new SqlCommand(query108, con);
            SqlCommand cmd109 = new SqlCommand(query109, con);
            SqlCommand cmd110 = new SqlCommand(query110, con);
            SqlCommand cmd111 = new SqlCommand(query111, con);
            SqlCommand cmd112 = new SqlCommand(query112, con);

            SqlDataReader reader105 = cmd105.ExecuteReader();
            reader105.Read();
            rgmPrice1.Text = "৳ " + reader105["item_price"].ToString();
            reader105.Close();

            SqlDataReader reader106 = cmd106.ExecuteReader();
            reader106.Read();
            rgmName1.Text = reader106["item_Name"].ToString();
            reader106.Close();

            SqlDataReader reader107 = cmd107.ExecuteReader();
            reader107.Read();
            rgmPrice2.Text = "৳ " + reader107["item_price"].ToString();
            reader107.Close();

            SqlDataReader reader108 = cmd108.ExecuteReader();
            reader108.Read();
            rgmName2.Text = reader108["item_Name"].ToString();
            reader108.Close();

            SqlDataReader reader109 = cmd109.ExecuteReader();
            reader109.Read();
            rgmPrice3.Text = "৳ " + reader109["item_price"].ToString();
            reader109.Close();

            SqlDataReader reader110 = cmd110.ExecuteReader();
            reader110.Read();
            rgmName3.Text = reader110["item_Name"].ToString();
            reader110.Close();

            SqlDataReader reader111 = cmd111.ExecuteReader();
            reader111.Read();
            rgmPrice4.Text = "৳ " + reader111["item_price"].ToString();
            reader111.Close();

            SqlDataReader reader112 = cmd112.ExecuteReader();
            reader112.Read();
            rgmName4.Text = reader112["item_Name"].ToString();
            reader112.Close();

            con.Close();
        }

        private void rgmNumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 50;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgmNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgmAdd1_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 50";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 50";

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
            int itemID = 50;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgmNumericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 51;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgmNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgmAdd2_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 51";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 51";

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
            int itemID = 51;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgmNumericUpDown3_ValueChanged(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 52;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgmNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgmAdd3_CheckedChanged(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 52";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 52";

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
            int itemID = 52;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgmNumericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 53;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rgmNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rgmAdd4_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 53";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 53";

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
            int itemID = 53;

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
            Man man = new Man();
            man.ShowDialog();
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

            infoTextBox19.Text = "You have successfully signed up the website.";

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
