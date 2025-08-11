using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class OrderSuccess : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public OrderSuccess()
        {
            InitializeComponent();
        }

        private void OrderSuccess_Load(object sender, EventArgs e)
        {

        }

        private void OrderSuccess_Load_1(object sender, EventArgs e)
        {
            orderSuccessTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            orderSuccessTextBox1.Text = "You have placed an order successfully.";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Woman woman = new Woman();
            woman.ShowDialog();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            this.Hide();
            Login login = new Login();
            login.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "DELETE FROM cart; DBCC CHECKIDENT ('cart', RESEED, 0);";
            string query1 = "DELETE FROM login;";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);

            cmd0.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();

            infoTextBox15.Text = "You have successfully signed up the website.";

            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Man man = new Man();
            man.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            ShoppingCart cart = new ShoppingCart();
            cart.ShowDialog();

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void orderSuccessTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
