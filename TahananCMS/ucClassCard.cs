using System;
using System.Drawing;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucClassCard : UserControl
    {
        public ucClassCard()
        {
            InitializeComponent();
            this.Margin = new Padding(0, 0, 14, 14);
        }

        public void SetData(string code, string name, string desc, string dim, string cap, decimal price, string status)
        {
            lblClassCode.Text = code;

            lblClassName.AutoSize = false;
            lblClassName.Size = new Size(guna2Panel1.Width - 36, 48);
            lblClassName.Text = name;

            lblDescription.AutoSize = false;
            lblDescription.Size = new Size(guna2Panel1.Width - 36, 65);
            lblDescription.Text = desc;

            AlignRowValue(lblDimensions, label1, dim);
            AlignRowValue(lblCapacity, label2, cap);
            AlignRowValue(lblPrice, label3, "₱" + price.ToString("N2"));

            lblStatusBadge.Text = status;
            lblStatusBadge.Left = guna2Panel1.Width - lblStatusBadge.Width - 18;
        }

        private void AlignRowValue(Label valueLbl, Label titleLbl, string text)
        {
            valueLbl.AutoSize = false;
            valueLbl.Size = new Size(185, 24);
            valueLbl.Left = guna2Panel1.Width - valueLbl.Width - 18;
            valueLbl.Top = titleLbl.Top - 2;
            valueLbl.TextAlign = ContentAlignment.MiddleRight;
            valueLbl.Text = text;
        }
    }
}
