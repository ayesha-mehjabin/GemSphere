using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class BraceletP_W : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public BraceletP_W()
        {
            InitializeComponent();
        }

        private void BraceletP_W_Load(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query17 = "SELECT item_price FROM items WHERE  item_id = 10";
            string query18 = "SELECT item_name FROM items WHERE  item_id = 10";
            string query19 = "SELECT item_price FROM items WHERE  item_id = 11";
            string query20 = "SELECT item_name FROM items WHERE  item_id = 11";
            string query21 = "SELECT item_price FROM items WHERE  item_id = 12";
            string query22 = "SELECT item_name FROM items WHERE  item_id = 12";
            string query23 = "SELECT item_price FROM items WHERE  item_id = 13";
            string query24 = "SELECT item_name FROM items WHERE  item_id = 13";

            SqlCommand cmd17 = new SqlCommand(query17, con);
            SqlCommand cmd18 = new SqlCommand(query18, con);
            SqlCommand cmd19 = new SqlCommand(query19, con);
            SqlCommand cmd20 = new SqlCommand(query20, con);
            SqlCommand cmd21 = new SqlCommand(query21, con);
            SqlCommand cmd22 = new SqlCommand(query22, con);
            SqlCommand cmd23 = new SqlCommand(query23, con);
            SqlCommand cmd24 = new SqlCommand(query24, con);

            SqlDataReader reader17 = cmd17.ExecuteReader();
            reader17.Read();
            bpwPrice1.Text = "৳ " + reader17["item_price"].ToString();
            reader17.Close();

            SqlDataReader reader18 = cmd18.ExecuteReader();
            reader18.Read();
            bpwName1.Text = reader18["item_Name"].ToString();
            reader18.Close();

            SqlDataReader reader19 = cmd19.ExecuteReader();
            reader19.Read();
            bpwPrice2.Text = "৳ " + reader19["item_price"].ToString();
            reader19.Close();

            SqlDataReader reader20 = cmd20.ExecuteReader();
            reader20.Read();
            bpwName2.Text = reader20["item_Name"].ToString();
            reader20.Close();

            SqlDataReader reader21 = cmd21.ExecuteReader();
            reader21.Read();
            bpwPrice3.Text = "৳ " + reader21["item_price"].ToString();
            reader21.Close();

            SqlDataReader reader22 = cmd22.ExecuteReader();
            reader22.Read();
            bpwName3.Text = reader22["item_Name"].ToString();
            reader22.Close();

            SqlDataReader reader23 = cmd23.ExecuteReader();
            reader23.Read();
            bpwPrice4.Text = "৳ " + reader23["item_price"].ToString();
            reader23.Close();

            SqlDataReader reader24 = cmd24.ExecuteReader();
            reader24.Read();
            bpwName4.Text = reader24["item_Name"].ToString();
            reader24.Close();

            con.Close();
        }

        private void label5_Click(object sender, System.EventArgs e)
        {

        }

        private void bpwNumericUpDown1_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 10;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bpwNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bpwAdd1_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 10";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 10";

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
            int itemID = 10;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bpwNumericUpDown2_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 11;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bpwNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bpwAdd2_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 11";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 11";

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
            int itemID = 11;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bpwNumericUpDown3_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 12;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bpwNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bpwAdd3_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 12";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 12";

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
            int itemID = 12;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bpwNumericUpDown4_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 13;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bpwNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bpwAdd4_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 13";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 13";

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
            int itemID = 13;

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

            infoTextBox5.Text = "You have successfully signed up the website.";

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
