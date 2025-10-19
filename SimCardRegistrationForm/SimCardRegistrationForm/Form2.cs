using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimCardRegistrationForm
{
    public partial class Form2 : Form
    {
        public Form2(
        MaskedTextBox mobile,
            TextBox firstname,
            TextBox lastname,
            CheckBox male,
            CheckBox female,
            TextBox status,
            DateTimePicker birthday,
            TextBox location,
            PictureBox picture)
        {
            InitializeComponent();

            maskedTextBox1.Text = mobile.Text;
            textBox1.Text = firstname.Text;
            textBox2.Text = lastname.Text;
            textBox3.Text = status.Text;
            dateTimePicker1.Value = birthday.Value;
            textBox4.Text = location.Text;

            if (male.Checked)
                checkBox1.Checked = true;
            else if (female.Checked)
                checkBox2.Checked = true;

            pictureBox1.Image = picture.Image;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
