namespace choserTEST
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string mess ="None";
        string kk = "OK";
        string gg="";
        string dd = "";
        private DialogResult lastResult = DialogResult.None;
        private void guna2CheckBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (lastResult==DialogResult.None)
            {
                MessageBox.Show("its empty fild");
            }
            else
            {
                MessageBox.Show($"the last button clicked:{lastResult.ToString()}");
            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            gg = guna2TextBox1.Text;
            dd = guna2TextBox2.Text;
           lastResult= MessageBox.Show(gg, dd, (MessageBoxButtons)Enum.Parse(typeof(MessageBoxButtons), kk), (MessageBoxIcon)Enum.Parse(typeof(MessageBoxIcon), mess));
        }

        private void guna2RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            mess = "Information";
        }

        private void guna2RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            mess = "Error";
        }

        private void guna2RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            mess = "Warning";
        }

        private void guna2RadioButton4_CheckedChanged(object sender, EventArgs e)
        {
            mess = "Exclamation";
        }

        private void guna2RadioButton5_CheckedChanged(object sender, EventArgs e)
        {
            kk= "OK";
        }

        private void guna2RadioButton6_CheckedChanged(object sender, EventArgs e)
        {
            kk = "OKCancel";
        }

        private void guna2RadioButton7_CheckedChanged(object sender, EventArgs e)
        {
            kk = "YesNo";
        }

        private void guna2RadioButton8_CheckedChanged(object sender, EventArgs e)
        {
            kk = "YesNoCancel";
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
