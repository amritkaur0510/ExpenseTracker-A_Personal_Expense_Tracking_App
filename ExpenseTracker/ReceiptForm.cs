using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ExpenseTracker
{
    public partial class ReceiptForm : Form
    {
        public ReceiptForm(string imagePath)
        {
            InitializeComponent();

            using(Image temp = Image.FromFile(imagePath))
            {
                pictureBox1.Image = new Bitmap(temp);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
