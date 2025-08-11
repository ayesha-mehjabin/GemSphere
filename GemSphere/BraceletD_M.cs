using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class BraceletD_M : Form

    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public BraceletD_M()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void BraceletD_M_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query89 = "SELECT item_price FROM items WHERE  item_id = 42";
            string query90 = "SELECT item_name FROM items WHERE  item_id = 42";
            string query91 = "SELECT item_price FROM items WHERE  item_id = 43";
            string query92 = "SELECT item_name FROM items WHERE  item_id = 43";
            string query93 = "SELECT item_price FROM items WHERE  item_id = 44";
            string query94 = "SELECT item_name FROM items WHERE  item_id = 44";
            string query95 = "SELECT item_price FROM items WHERE  item_id = 45";
            string query96 = "SELECT item_name FROM items WHERE  item_id = 45";

            SqlCommand cmd89 = new SqlCommand(query89, con);
            SqlCommand cmd90 = new SqlCommand(query90, con);
            SqlCommand cmd91 = new SqlCommand(query91, con);
            SqlCommand cmd92 = new SqlCommand(query92, con);
            SqlCommand cmd93 = new SqlCommand(query93, con);
            SqlCommand cmd94 = new SqlCommand(query94, con);
            SqlCommand cmd95 = new SqlCommand(query95, con);
            SqlCommand cmd96 = new SqlCommand(query96, con);

            SqlDataReader reader89 = cmd89.ExecuteReader();
            reader89.Read();
            bdmPrice1.Text = "৳ " + reader89["item_price"].ToString();
            reader89.Close();

            SqlDataReader reader90 = cmd90.ExecuteReader();
            reader90.Read();
            bdmName1.Text = reader90["item_Name"].ToString();
            reader90.Close();

            SqlDataReader reader91 = cmd91.ExecuteReader();
            reader91.Read();
            bdmPrice2.Text = "৳ " + reader91["item_price"].ToString();
            reader91.Close();

            SqlDataReader reader92 = cmd92.ExecuteReader();
            reader92.Read();
            bdmName2.Text = reader92["item_Name"].ToString();
            reader92.Close();

            SqlDataReader reader93 = cmd93.ExecuteReader();
            reader93.Read();
            bdmPrice3.Text = "৳ " + reader93["item_price"].ToString();
            reader93.Close();

            SqlDataReader reader94 = cmd94.ExecuteReader();
            reader94.Read();
            bdmName3.Text = reader94["item_Name"].ToString();
            reader94.Close();

            SqlDataReader reader95 = cmd95.ExecuteReader();
            reader95.Read();
            bdmPrice4.Text = "৳ " + reader95["item_price"].ToString();
            reader95.Close();

            SqlDataReader reader96 = cmd96.ExecuteReader();
            reader96.Read();
            bdmName4.Text = reader96["item_Name"].ToString();
            reader96.Close();

            con.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {

        }

        private void bdmNumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 42;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bdmNumericUpDown1.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bdmAdd1_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 42";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 42";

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
            int itemID = 42;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();

        }

        private void bdmNumericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 43;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bdmNumericUpDown2.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bdmAdd2_CheckedChanged(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 43";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 43";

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
            int itemID = 43;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();

        }

        private void bdmNumericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 44;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bdmNumericUpDown3.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bdmAdd3_CheckedChanged(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 44";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 44";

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
            int itemID = 44;

            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_name", itemName);
            cmd0.Parameters.AddWithValue("@item_quantity", itemQuantity);
            cmd0.Parameters.AddWithValue("@price", itemPrice);
            cmd0.Parameters.AddWithValue("@item_id", itemID);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bdmNumericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "UPDATE cart SET item_quantity = @item_quantity  WHERE item_id = 45;";

            SqlCommand cmd0 = new SqlCommand(query0, con);

            cmd0.Parameters.AddWithValue("@item_quantity", bdmNumericUpDown4.Value);

            cmd0.ExecuteNonQuery();

            con.Close();
        }

        private void bdmAdd4_CheckedChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "INSERT INTO cart VALUES(@phone,@item_name, @item_quantity, @price, @item_id);";
            string query1 = "SELECT phone FROM login";
            string query2 = "SELECT item_name FROM items WHERE  item_id = 45";
            string query3 = "SELECT item_price FROM items WHERE  item_id = 45";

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
            int itemID = 45;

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
            
        }

        private void button1_Click_1(object sender, EventArgs e)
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

        private void button43_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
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

            infoTextBox1.Text = "You have successfully signed up the website.";

            con.Close();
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
    }

 }

