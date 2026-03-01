using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Registerbtn_Click(object sender, EventArgs e)
        {
            string ln = lastnamebox.Text;
            string fn = firstnamebox.Text;
            string mn = middlenamebox.Text;
            String gender = "";
            if (malebtn.Checked)
            {
                gender = malebtn.Text;
            }
            else
            {
                gender = femalebtn.Text;
            }
            String birthday = daybox.Text + "/" + monthbox.Text + "/" + yearbox.Text;

            MessageBox.Show("Name: " + ln + ", " + fn + " " + mn + "\nGender: " + gender + "\nBirthday: " + birthday);


        }
    }
}
