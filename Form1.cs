namespace Desktop_App_Manish
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtnum3.ReadOnly = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void sumbtn_Click(object sender, EventArgs e)
        {
            int num1, num2, result;

            num1 = int.Parse(txtnum1.Text);
            num2 = int.Parse(txtnum2.Text);

            result = num1 + num2;

            txtnum3.Text = result.ToString();
            selectedOperation("+");


        }

        private void txtnum1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsub_Click(object sender, EventArgs e)
        {
            int num1, num2, result;

            num1 = int.Parse(txtnum1.Text);
            num2 = int.Parse(txtnum2.Text);

            result = num1 - num2;

            txtnum3.Text = result.ToString();
            selectedOperation("-");

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            int num1, num2, result;

            num1 = int.Parse(txtnum1.Text);
            num2 = int.Parse(txtnum2.Text);

            result = num1 * num2;

            txtnum3.Text = result.ToString();
            selectedOperation("*");

        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            int num1, num2, result;

            num1 = int.Parse(txtnum1.Text);
            num2 = int.Parse(txtnum2.Text);

            result = num1 / num2;

            txtnum3.Text = result.ToString();

            selectedOperation("/");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtnum1.Clear();
            txtnum2.Clear();
            txtnum3.Clear();
        }

        private void txtnum3_TextChanged(object sender, EventArgs e)
        {

        }

        private void selectedOperation(string operation)
        {

        }
    }
}
