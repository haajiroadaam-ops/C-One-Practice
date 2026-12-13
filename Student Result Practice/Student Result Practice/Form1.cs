using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Result_Practice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDatabaseMarks_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            //Create Vriables
            string names;
            double Programming, Database, Networking;

            //Reading Names
            names =txtStudentName.Text.Trim();

            //Checking Validation Names Is Empty
            if (names == ""  )
            {
                MessageBox.Show("Please Insert The Full Name");
                return;
            }
                }
    }
}
