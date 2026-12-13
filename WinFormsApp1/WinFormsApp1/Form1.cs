namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void zahra()
        {
            label3.Text = "name :" + textBox1.Text + "\n" + textBox2.Text + "\n" + comboBox1.Text;

        }
        private void wellcome1() {

           MessageBox.Show("soo dhawoow");
           
        }
        private void welcome2(string name)
        {
            MessageBox.Show("soo dhawoow"+name);
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            zahra();
            
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
