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
    public partial class frmCMDM : MetroForm
    {
        public frmCMDM()
        {
            InitializeComponent();
        }

        private void metroButton17_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(metroTextBox2.Text))
            {
                if (panelEx3.Visible == false)
                {
                    panelEx2.Dock = DockStyle.Fill;
                }
                else
                {
                    panelEx2.Dock = DockStyle.Top;
                }

                panelEx2.Visible = true;

                metroGrid1.Rows.Add("001","Paul Vincent M. Tangonan","Programmer","Head Office");
            }
        }

        private void metroGrid1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (metroGrid1.SelectedRows.Count == 1)
            {
                metroTextBox2.Text = metroGrid1.SelectedRows[0].Cells[1].Value.ToString();

                panelEx2.Visible = false;
            }
        }

        private void metroButton5_Click(object sender, EventArgs e)
        {
            if (panelEx2.Visible == true)
            {
                panelEx2.Dock = DockStyle.Top;
            }

            metroTextBox1.Text = "SAMPLE01";

            panelEx3.Visible = true;
        }

        private void metroComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (metroComboBox3.SelectedItem.ToString() == "Credit Memo")
            {
                metroDateTime1.Enabled = true;
                metroTextBox2.Enabled = true;
                metroTextBox3.Enabled = true;
                metroTextBox4.Enabled = true;
                metroTextBox5.Enabled = true;
                metroTextBox6.Enabled = false;
                metroTextBox7.Enabled = true;
                metroComboBox4.Enabled = false;
                metroComboBox5.Enabled = true;
                metroComboBox6.Enabled = true;
            }
            else if (metroComboBox3.SelectedItem.ToString() == "Debit Memo")
            {
                metroDateTime1.Enabled = true;
                metroTextBox2.Enabled = true;
                metroTextBox3.Enabled = true;
                metroTextBox4.Enabled = true;
                metroTextBox5.Enabled = true;
                metroTextBox6.Enabled = false;
                metroTextBox7.Enabled = true;
                metroComboBox4.Enabled = false;
                metroComboBox5.Enabled = true;
                metroComboBox6.Enabled = true;
            }
            else if (metroComboBox3.SelectedItem.ToString() == "Increase Adjustments")
            {
                metroDateTime1.Enabled = true;
                metroTextBox2.Enabled = false;
                metroTextBox3.Enabled = true;
                metroTextBox4.Enabled = true;
                metroTextBox5.Enabled = true;
                metroTextBox6.Enabled = true;
                metroTextBox7.Enabled = true;
                metroComboBox4.Enabled = true;
                metroComboBox5.Enabled = false;
                metroComboBox6.Enabled = false;
            }
            else
            {
                metroDateTime1.Enabled = false;
                metroTextBox2.Enabled = false;
                metroTextBox3.Enabled = false;
                metroTextBox4.Enabled = false;
                metroTextBox5.Enabled = false;
                metroTextBox6.Enabled = false;
                metroTextBox7.Enabled = false;
                metroComboBox4.Enabled = false;
                metroComboBox5.Enabled = false;
                metroComboBox6.Enabled = false;
            }
        }
    }
}
