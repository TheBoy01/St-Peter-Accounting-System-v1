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

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmLookUp : Form
    {
        string column = string.Empty;
        public string LookUpValue { get; set; }
        private DataGridViewRow _dgvLookUpSelected;

        ArrayList datarow;
        private string[,] _filter;

        Utility objUtil = new Utility();


        public frmLookUp(DataTable dt, string column, string lookuptitle, string[,] filter, params int[] hiddencolumns)
        {
            InitializeComponent();
            this.column = column;
            this.LookUpValue = string.Empty;
            fillGrid(dt);
            lblTitle.Text = lookuptitle;
            dgv_LookUp.Width = dgv_LookUp.Width - 25;
            //SetMaximumSize();
            objUtil.FormatDataGridView(ref dgv_LookUp, false, false, true, hiddencolumns);
            dgv_LookUp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            this._filter = filter;

            foreach (DataGridViewColumn col in dgv_LookUp.Columns)
            {
                col.HeaderText = dt.Columns[col.HeaderText].Caption;
            }
        }

        public frmLookUp(DataTable dt, string column, string lookuptitle, params int[] hiddencolumns)
        {
            InitializeComponent();
            this.column = column;
            this.LookUpValue = string.Empty;
            fillGrid(dt);
            lblTitle.Text = lookuptitle;
            dgv_LookUp.Width = dgv_LookUp.Width - 25;
            //SetMaximumSize();
            objUtil.FormatDataGridView(ref dgv_LookUp, false, false, true, hiddencolumns);
            dgv_LookUp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            this._filter = new string[0, 0];

            foreach (DataGridViewColumn col in dgv_LookUp.Columns)
            {
                col.HeaderText = dt.Columns[col.HeaderText].Caption;
            }
        }

        public frmLookUp(DataTable dt, string lookuptitle)
        {
            InitializeComponent();
            this.column = string.Empty;
            this.LookUpValue = string.Empty;
            fillGrid(dt);
            lblTitle.Text = lookuptitle;
            dgv_LookUp.Width = dgv_LookUp.Width - 25;
            //SetMaximumSize();
            objUtil.FormatDataGridView(ref dgv_LookUp, false, false, true);
            this._filter = new string[0, 0];

            foreach (DataGridViewColumn col in dgv_LookUp.Columns)
            {
                col.HeaderText = dt.Columns[col.HeaderText].Caption;
            }
        }

        public void fillGrid(DataTable dt)
        {
            if (column != string.Empty)
            {
                if (dt.Columns[column].GetType() == System.Type.GetType("System.DateTime"))
                {
                    dt.DefaultView.Sort = "[" + column + "] Desc";
                }
                else
                {
                    dt.DefaultView.Sort = "[" + column + "] Asc";
                }
            }

            dgv_LookUp.DataSource = dt.DefaultView;

           

            TsslCountRecords.Text = dgv_LookUp.Rows.Count + " Record/s";
        }

        private void SetMaximumSize()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;

            this.Size = new Size(ScreenWidth - (ScreenWidth / 3), this.Height);// = ScreenWidth - 100;
        }

        //private void panBody_MouseDown(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == MouseButtons.Left)
        //    {
        //        GlobalVar.ReleaseCapture();
        //        GlobalVar.SendMessage(this.Handle, 0xa1, 0x2, 2);
        //    }
        //}

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectRecord();
        }

        public void SelectRecord()
        {
            try
            {
                if (this.column != string.Empty)
                {
                    LookUpValue = dgv_LookUp.CurrentRow.Cells[this.column].Value.ToString();
                }


                if (dgv_LookUp.Rows.Count == 0)
                {
                    this.Close();
                    return;
                }

                datarow = new ArrayList();

                for (int i = 0; i <= dgv_LookUp.Columns.Count - 1; i++)
                {
                    datarow.Add(dgv_LookUp.CurrentRow.Cells[i].Value);
                }

                this.Close();
            }
            catch (Exception) { }

            this.Close();
        }

        private void txt_TextChanged(object sender, EventArgs e)
        {
            DataView dv = (DataView)(dgv_LookUp.DataSource);
            dv.RowFilter = GenerateFilter();
            dgv_LookUp.DataSource = dv;
            
            TsslCountRecords.Text = dgv_LookUp.Rows.Count + " Record/s";
        }

        private string GenerateFilter()
        {
            string filter = string.Empty;
            string and = string.Empty;
            foreach (MetroFramework.Controls.MetroTextBox txt in lsttxt)
            {
                if (filter.Trim().Length > 0)
                {
                    and = " AND ";
                }

                filter = filter + and + "''+ [" + txt.Name + "] like '%" + txt.Text.Trim() + "%'";
            }

            return filter;
        }

        List<MetroFramework.Controls.MetroTextBox> lsttxt;

        private void frmLook_Load(object sender, EventArgs e)
        {
            int colvisiblectr = 0;
            
            foreach (DataGridViewColumn dc in dgv_LookUp.Columns)
            {
                if (dc.Visible)
                {
                    colvisiblectr++;
                }
            }

            lsttxt = new List<MetroFramework.Controls.MetroTextBox>();
            int x = 5;
            int ctr = 1;
            foreach (DataGridViewColumn dc in dgv_LookUp.Columns)
            {
                //if (dc.Name == "TripDate")
                //{
                //    dc.DefaultCellStyle.Format = "yyyy-MM-dd";
                //}

                //dc.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                int size = dc.Width; 
                dc.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dc.Width = size;

                if (!dc.Visible)
                {
                    continue;
                }

                MetroFramework.Controls.MetroTextBox txtColumns = new MetroFramework.Controls.MetroTextBox();
                txtColumns.BackColor = System.Drawing.Color.LemonChiffon;
                txtColumns.Location = new System.Drawing.Point(x, 6);
                txtColumns.Name = dc.Name;
                if (colvisiblectr - ctr == 0)
                {
                    //txtColumns.Size = new System.Drawing.Size(dc.Width + 25, 20);
                    txtColumns.Size = new System.Drawing.Size(dc.Width, 20);
                }
                else
                {
                    txtColumns.Size = new System.Drawing.Size(dc.Width, 20);
                }
                txtColumns.CharacterCasing = CharacterCasing.Upper;
                txtColumns.TabIndex = 98;
                //txtColumns.AcceptsReturn = true;
                txtColumns.TextChanged += new System.EventHandler(this.txt_TextChanged);
                txtColumns.KeyDown += new KeyEventHandler(this.txt1_KeyDown);

                if (this._filter != null)
                {
                    for (int i = 0; i < this._filter.GetLength(0); i++)
                    {
                        for (int j = 0; j < _filter.GetLength(1); j++)
                        {
                            if (_filter[i, j].ToUpper() == dc.Name.ToUpper())
                            {
                                txtColumns.Text = _filter[i, j + 1];
                                break;
                            }

                        }
                    }
                }


                lsttxt.Add(txtColumns);
                panBody.Controls.Add(txtColumns);
                x = x + txtColumns.Width;
                ctr++;

            }

            //int w = this.Width;
            //int dgvw = dgvLookUp.Width;
            //int dgvh = dgvLookUp.Height;
            //this.MaximumSize = new Size(w + 50, 450);
            //dgvLookUp.Size = new Size(dgvLookUp.Width + 25, dgvLookUp.Height);

            dgv_LookUp.Width = dgv_LookUp.Width ;
            //this.AutoSize = false;      
            //this.Height = 450;
            //this.Width = w + 30;    

            foreach (var scroll in dgv_LookUp.Controls.OfType<VScrollBar>())
            {
                //your checking here
                //specifically... if(scroll.Visible)
                if (scroll.Visible)
                {
                    this.Width += 10;
                    break;
                }
            } 

            //panBody.Width = this.Width; 
            CenterForm();
            FilterLookUp();

            dgv_LookUp.Select();

            dgv_LookUp.ClearSelection();
        }

        private void FilterLookUp()
        {
            DataView dv = (DataView)(dgv_LookUp.DataSource);
            dv.RowFilter = GenerateFilter();
            dgv_LookUp.DataSource = dv;

            TsslCountRecords.Text = dgv_LookUp.Rows.Count + " Record/s";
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

        public ArrayList Records
        {
            get { return datarow; }
        }

        private void dgv_LookUp_KeyDown(object sender, KeyEventArgs e)
        {
            //int a = dgvLookUp.CurrentCell.RowIndex;

            if (e.KeyCode == Keys.Enter)
            {
                this.SelectRecord();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            //if (this.Dock == DockStyle.Fill)
            //{
            //    this.Dock = DockStyle.None;
            //}
            //else
            //{
            //    this.Dock = DockStyle.Fill;
            //}
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void dgv_LookUp_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.SetSelectedRow();
            this.SelectRecord();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.SelectRecord();
        }

        private void txtColumn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                this.SelectRecord();
            }

        }

        private void txt1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.SelectRecord();
            }
        }

        private void frmLook_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            } 
        }

        private void SetSelectedRow()
        {
            if (dgv_LookUp.SelectedRows.Count > 0)
            {
                _dgvLookUpSelected = dgv_LookUp.SelectedRows[0];
            }
            else
            {
                _dgvLookUpSelected = null;
            }
        }


        public DataGridViewRow getSelectedRow()
        {
            return _dgvLookUpSelected;
        }

        public List<DataGridViewRow> getSelectedRows()
        {
            List<DataGridViewRow> _selected = new List<DataGridViewRow>();

            foreach (DataGridViewRow _row in dgv_LookUp.SelectedRows)
            {
                _selected.Add(_row);
            }

            return _selected;
        }

    }
}
