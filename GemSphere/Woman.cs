using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class Woman : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public Woman()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (panel1.Height == 166)
            {
                panel1.Height = 28;
            }
            else

            {
                panel1.Height = 166;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (panel2.Height == 166)
            {
                panel2.Height = 28;
            }
            else

            {
                panel2.Height = 166;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (panel3.Height == 166)
            {
                panel3.Height = 28;
            }
            else

            {
                panel3.Height = 166;
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (panel4.Height == 166)
            {
                panel4.Height = 28;
            }
            else

            {
                panel4.Height = 166;
            }
        }

        private void button24_Click(object sender, EventArgs e)
        {
            if (panel5.Height == 166)
            {
                panel5.Height = 28;
            }
            else

            {
                panel5.Height = 166;
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            if (panel6.Height == 166)
            {
                panel6.Height = 28;
            }
            else

            {
                panel6.Height = 166;
            }
        }

        private void Woman_Load(object sender, EventArgs e)
        {
            panel1.Height = 28;
            panel2.Height = 28;
            panel3.Height = 28;
            panel4.Height = 28;
            panel5.Height = 28;
            panel6.Height = 28;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            BraceletG_W braceletG_W = new BraceletG_W();
            braceletG_W.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
                
        }

        private void button7_Click(object sender, EventArgs e)
        {
            RingsG_W bingsG_W = new RingsG_W();
            bingsG_W.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            RingsP_W bingsP_w = new RingsP_W();
            bingsP_w.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            
        }

        private void button13_Click(object sender, EventArgs e)
        {
            
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Chain_NecklaceP_W bchain_NecklaceP_w = new Chain_NecklaceP_W();
            bchain_NecklaceP_w.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form1 back = new Form1();
            back.ShowDialog();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            BraceletG_W braceletG_W = new BraceletG_W();
            braceletG_W.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            BraceletD_W braceletD_w = new BraceletD_W();
            braceletD_w.Show();
            this.Hide();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            BraceletP_W braceletP_w = new BraceletP_W();
            braceletP_w.Show();
            this.Hide();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            RingsG_W ringsG_W = new RingsG_W();
            ringsG_W.Show();
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            RingsD_W ringsD_W = new RingsD_W();
            ringsD_W.Show();
            this.Hide();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            RingsP_W ringsP_w = new RingsP_W();
            ringsP_w.Show();
            this.Hide();
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            Chain_NecklaceG_W bchain_NecklaceG_w = new Chain_NecklaceG_W();
            bchain_NecklaceG_w.Show();
            this.Hide();

        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            chain_NecklaceD_W bchain_NecklaceD_w = new chain_NecklaceD_W();
            bchain_NecklaceD_w.Show();
            this.Hide();

        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            Chain_NecklaceP_W bchain_NecklaceP_w = new Chain_NecklaceP_W();
            bchain_NecklaceP_w.Show();
            this.Hide();
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button35_Click(object sender, EventArgs e)
        {

        }

        private void button31_Click(object sender, EventArgs e)
        {

        }

        private void button44_Click(object sender, EventArgs e)
        {
            this.Hide();
            Woman woman = new Woman();
            woman.ShowDialog();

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

            infoTextBox24.Text = "You have successfully signed up the website.";

            con.Close();
        }
    }
}
