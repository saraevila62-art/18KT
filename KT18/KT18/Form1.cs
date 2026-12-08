
using System;
using System.Drawing;
using System.Windows.Forms;

namespace KT18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            checkBox1.CheckedChanged += CheckBox_CheckedChanged;
            checkBox2.CheckedChanged += CheckBox_CheckedChanged;
            checkBox3.CheckedChanged += CheckBox_CheckedChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox selected = (CheckBox)sender;

            if (selected.Checked)
            {
                if (selected != checkBox1)
                    checkBox1.Checked = false;

                if (selected != checkBox2)
                    checkBox2.Checked = false;

                if (selected != checkBox3)
                    checkBox3.Checked = false;
            }

            if (checkBox1.Checked)
            {
                pictureBox1.Image = Properties.Resources.Capture001;
            }
            else if (checkBox2.Checked)
            {
                pictureBox1.Image = Properties.Resources.VRChat_2026_09_20_20_08_18_720_1920x1080;
            }
            else if (checkBox3.Checked)
            {
                pictureBox1.Image = Properties.Resources.Capture002;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }
    }
}
