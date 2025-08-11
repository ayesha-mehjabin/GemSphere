using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class RingsD_W : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public RingsD_W()
        {
            InitializeComponent();
        }

        private void RingsD_W_Load(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query33 = "SELECT item_price FROM items WHERE  item_id = 18";
            string query34 = "SELECT item_name FROM items WHERE  item_id = 18";
            string query35 = "SELECT item_price FROM items WHERE  item_id = 19";
            string query36 = "SELECT item_name FROM items WHERE  item_id = 19";
            string query37 = "SELECT item_price FROM items WHERE  item_id = 20";
            string query38 = "SELECT item_name FROM items WHERE  item_id = 20";
            string query39 = "SELECT item_price FROM items WHERE  item_id = 21";
            string query40 = "SELECT item_name FROM items WHERE  item_id = 21";

            SqlCommand cmd33 = new SqlCommand(query33, con);
            SqlCommand cmd34 = new SqlCommand(query34, con);
            SqlCommand cmd35 = new SqlCommand(query35, con);
            SqlCommand cmd36 = new SqlCommand(query36, con);
            SqlCommand cmd37 = new SqlCommand(query37, con);
            SqlCommand cmd38 = new SqlCommand(query38, con);
            SqlCommand cmd39 = new SqlCommand(query39, con);
            SqlCommand cmd40 = new SqlCommand(query40, con);

            SqlDataReader reader33 = cmd33.ExecuteReader();
            reader33.Read();
            rdwPrice1.Text = "৳ " + reader33["item_price"].ToString();
            reader33.Close();

            SqlDataReader reader34 = cmd34.ExecuteReader();
            reader34.Read();
            rdwName1.Text = reader34["item_Name"].ToString();
            reader34.Close();

            SqlDataReader reader35 = cmd35.ExecuteReader();
            reader35.Read();
            rdwPrice2.Text = "৳ " + reader35["item_price"].ToString();
            reader35.Close();

            SqlDataReader reader36 = cmd36.ExecuteReader();
            reader36.Read();
            rdwName2.Text = reader36["item_Name"].ToString();
            reader36.Close();

            SqlDataReader reader37 = cmd37.ExecuteReader();
            reader37.Read();
            rdwPrice3.Text = "৳ " + reader37["item_price"].ToString();
            reader37.Close();

            SqlDataReader reader38 = cmd38.ExecuteReader();
            reader38.Read();
            rdwName3.Text = reader38["item_Name"].ToString();
            reader38.Close();

            SqlDataReader reader39 = cmd39.ExecuteReader();
            reader39.Read();
            rdwPrice4.Text = "৳ " + reader39["item_price"].ToString();
            reader39.Close();

            SqlDataReader reader40 = cmd40.ExecuteReader();
            reader40.Read();
            rdwName4.Text = reader40["item_Name"].ToString();
            reader40.Close();

            con.Close();
        }

        private void rdwNumericUpDown1_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 18;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdwNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdwAdd1_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 18";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 18";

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
            int itemID = 18;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdwNumericUpDown2_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 19;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdwNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdwAdd2_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 19";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 19";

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
            int itemID = 19;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void numericUpDown2_ValueChanged(object sender, System.EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 20";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdwNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdwAdd3_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 20";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 20";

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
            int itemID = 20;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdwNumericUpDown4_ValueChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 21";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", rdwNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void rdwAdd4_CheckedChanged(object sender, System.EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 21";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 21";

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
            int itemID = 21;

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

            infoTextBox18.Text = "You have successfully signed up the website.";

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
