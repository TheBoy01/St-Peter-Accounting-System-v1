using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroFramework.Forms;

namespace SPASv1.Forms.AR
{
    public partial class frmCollection : MetroForm
    {
        public frmCollection()
        {
            InitializeComponent();
        }

        private void frmCollection_Load(object sender, EventArgs e)
        {
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Left = 163;
            Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width - 167;
            Height = this.Parent.Height - 5;
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
