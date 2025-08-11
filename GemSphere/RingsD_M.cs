using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class RingsD_M : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public RingsD_M()
        {
            InitializeComponent();
        }

        private void RingsD_M_Load(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query113 = "SELECT item_price FROM items WHERE  item_id = 54";
            string query114 = "SELECT item_name FROM items WHERE  item_id = 54";
            string query115 = "SELECT item_price FROM items WHERE  item_id = 55";
            string query116 = "SELECT item_name FROM items WHERE  item_id = 55";
            string query117 = "SELECT item_price FROM items WHERE  item_id = 56";
            string query118 = "SELECT item_name FROM items WHERE  item_id = 56";
            string query119 = "SELECT item_price FROM items WHERE  item_id = 57";
            string query120 = "SELECT item_name FROM items WHERE  item_id = 57";

            SqlCommand cmd113 = new SqlCommand(query113, con);
            SqlCommand cmd114 = new SqlCommand(query114, con);
            SqlCommand cmd115 = new SqlCommand(query115, con);
            SqlCommand cmd116 = new SqlCommand(query116, con);
            SqlCommand cmd117 = new SqlCommand(query117, con);
            SqlCommand cmd118 = new SqlCommand(query118, con);
            SqlCommand cmd119 = new SqlCommand(query119, con);
            SqlCommand cmd120 = new SqlCommand(query120, con);

            SqlDataReader reader113 = cmd113.ExecuteReader();
            reader113.Read();
            rdmPrice1.Text = "৳ " + reader113["item_price"].ToString();
            reader113.Close();

            SqlDataReader reader114 = cmd114.ExecuteReader();
            reader114.Read();
            rdmName1.Text = reader114["item_Name"].ToString();
            reader114.Close();

            SqlDataReader reader115 = cmd115.ExecuteReader();
            reader115.Read();
            rdmPrice2.Text = "৳ " + reader115["item_price"].ToString();
            reader115.Close();

            SqlDataReader reader116 = cmd116.ExecuteReader();
            reader116.Read();
            rdmName2.Text = reader116["item_Name"].ToString();
            reader116.Close();

            SqlDataReader reader117 = cmd117.ExecuteReader();
            reader117.Read();
            rdmPrice3.Text = "৳ " + reader117["item_price"].ToString();
            reader117.Close();

            SqlDataReader reader118 = cmd118.ExecuteReader();
            reader118.Read();
            rdmName3.Text = reader118["item_Name"].ToString();
            reader118.Close();

            SqlDataReader reader119 = cmd119.ExecuteReader();
            reader119.Read();
            rdmPrice4.Text = "৳ " + reader119["item_price"].ToString();
            reader119.Close();

            SqlDataReader reader120 = cmd120.ExecuteReader();
            reader120.Read();
            rdmName4.Text = reader120["item_Name"].ToString();
            reader120.Close();

            con.Close();
        }

        private void rdmNumericUpDown1_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 54;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdmNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdmAdd1_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 54";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 54";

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
            int itemID = 54;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdmNumericUpDown2_ValueChanged(object sender, System.EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 55;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdmNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdmAdd2_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 55";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 55";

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
            int itemID = 55;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdmNumericUpDown3_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 56;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdmNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdmAdd3_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 56";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 56";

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
            int itemID = 56;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdmNumericUpDown4_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 57;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdmNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();

        }

        private void rdmAdd4_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 57";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 57";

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
            int itemID = 57;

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
            Man man = new Man();
            man.ShowDialog();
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

            infoTextBox17.Text = "You have successfully signed up the website.";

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
