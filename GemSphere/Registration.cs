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
    public partial class Registration : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public Registration()
        {
            InitializeComponent();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || comboBox1.SelectedItem.ToString() == "")
            {
                MessageBox.Show("Please fulfill the requirements!", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();
                string query = "INSERT INTO signup2 VALUES(@firstName,@lastName,@phone,@email,@address, @pass, @gender);";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@firstName", textBox1.Text);
                cmd.Parameters.AddWithValue("@lastName", textBox2.Text);
                cmd.Parameters.AddWithValue("@phone", textBox3.Text);
                cmd.Parameters.AddWithValue("@email", textBox4.Text);
                cmd.Parameters.AddWithValue("@address", textBox5.Text);
                cmd.Parameters.AddWithValue("@pass", textBox6.Text);
                cmd.Parameters.AddWithValue("@gender", comboBox1.SelectedItem.ToString());
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Register Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login back = new Login();
            back.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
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

            infoTextBox16.Text = "You have successfully signed up the website.";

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
