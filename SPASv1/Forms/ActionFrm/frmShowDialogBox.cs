using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Utilities;
using System.Collections;
using SPASv1.Domain.Views;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmShowDialogBox : Form
    {

        Utility objUtil = new Utility();
        DataTable _datatable;
        ArrayList datarow;
        int dgvCurrRow;

        Control[,] Ctrls;

        public frmShowDialogBox(string Title,ref Control[,] _controls,bool hasOkBtn)
        {
            InitializeComponent();
            lblDialogTitle.Text = Title;
            Ctrls = _controls;
            //this.Text = windowname;
            if (hasOkBtn)
            {
                btnOk.Visible = true;
            }
        }

        private void frmLookUp_Load(object sender, EventArgs e)
        {
            this.ReadControls();
        }

        public void CenterForm()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            this.Location = new System.Drawing.Point(1, 1);

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;

            this.Left = (ScreenWidth / 2) - (this.Width / 2);
            this.Top = (ScreenHeight / 2) - (this.Height / 2);

        }

        private void ReadControls()
        {
            try
            {
                foreach (Control _ctrl in Ctrls)
                {
                    pnlBody.AutoSize = true;

                    //if (_ctrl is Panel)
                    //{
                    //    foreach (Control item in ((Panel)_ctrl).Controls)
                    //    {
                    //        if (item is Label)
                    //        {
                    //            ((Label)item).BackColor = Color.Black;
                    //            ((Label)item).Width = 400;
                    //            ((Label)item).Height = 300;
                    //        }
                    //    }
                    //}

                    if (_ctrl is DataGridView)
                    {
                        int x = 5;
                        int ctr = 1;
                        //DataGridView dgv = ((DataGridView)_ctrl);
                        //objUtil.FormatDataGridView(ref dgv, false, true, true);
                        //dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                        //((DataGridView)_ctrl).AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        foreach (DataGridViewColumn dc in ((DataGridView)_ctrl).Columns)
                        {
                            dc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                            int size = dc.Width;
                            //dc.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                            dc.Width = size;

                            if (!dc.Visible)
                            {
                                continue;
                            }
                        }

                        //int w = this.Width;
                        //int dgvw = dgvLookUp.Width;
                        //int dgvh = dgvLookUp.Height;
                        //this.MaximumSize = new Size(w + 50, 450);
                        //dgvLookUp.Size = new Size(dgvLookUp.Width + 25, dgvLookUp.Height);

                        ((DataGridView)_ctrl).Width = ((DataGridView)_ctrl).Width + 10;
                        //this.AutoSize = false;      
                        //this.Height = 450;
                        //this.Width = w + 30;   
                        //pnlBody.Width = this.Width - 10;
                        pnlBody.Width =  ((DataGridView)_ctrl).Width;
                        //DataTable dt = objUtil.ToDataTable<qryInvoiceList>(((DataGridView)_ctrl).);
                        //if (dt.Rows.Count <= 0)
                        //{
                        //    statusStrip1.Visible = false;
                        //}
                        //statusStrip1.Visible = true;
                        //TsslCountRecords.Text = dt.Rows.Count + " Record/s";
                    }
                    SetMaximumSize();
                    CenterForm();
                    pnlBody.Controls.Add(_ctrl);
                }

                //TsslCountRecords.Text = _datatable.Rows.Count.ToString() + " Record(s)";
                //dgv_LookUp.DataSource = _datatable;
                //objUtil.FormatDataGridView(ref dgv_LookUp, false, true, true);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void SetMaximumSize()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;

            //this.Size = new Size(ScreenWidth - (ScreenWidth / 3), this.Height);// = ScreenWidth - 100;
            this.Size = new Size(ScreenWidth - (ScreenWidth / 5), ScreenHeight - 150);
        }

        private void SelectRecord()
        {
            //if (dgv_LookUp.Rows.Count == 0)
            //{
            //    this.Close();
            //    return;
            //}

            //datarow = new ArrayList();

            //for (int i = 0; i <= dgv_LookUp.Columns.Count - 1; i++)
            //{
            //    datarow.Add(dgv_LookUp.CurrentRow.Cells[i].Value);
            //}

            //this.Close();

        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_LookUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        public ArrayList Records
        {
            get { return datarow; }
        }

        private void dgv_LookUp_DoubleClick(object sender, EventArgs e)
        {
            this.SelectRecord();
        }

        private void btnbk1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }





    }
}
