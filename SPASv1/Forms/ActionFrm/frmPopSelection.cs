using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Utilities;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmPopSelection : Form, IfrmPopSelection
    {
        private SelectionType _SelectionType;
        private pnlGLPresenter _presenter;
        private DataTable _DtGLOutput;
        private DataTable _DtCOA;
        private DataTable _DtJournalType;
        private DataTable _DtSelected;
        private DataTable _DtFormSelected;
        private Utility _utility;
        private DataTable _DtTerritoryCode;
        private DataTable _DtDivisionCode;
        private DataTable _DtDepartmentCode;
        private IList<string> _TerritoryFilter;
        private IList<string> _DivisionFilter;

        public frmPopSelection(SelectionType SelectionType, DataTable DtFormSelected)
        {
            InitializeComponent();
            _utility = new Utility();
            _presenter = new pnlGLPresenter(this);
            _SelectionType = SelectionType;
            _DtFormSelected = DtFormSelected;

            dgvLeft_Details.AutoGenerateColumns = false;
            dgvRight_Details.AutoGenerateColumns = false;
        }

        public frmPopSelection(SelectionType SelectionType, DataTable DtFormSelected, List<String> Territory, List<String> Division)
        {
            InitializeComponent();
            _utility = new Utility();
            _presenter = new pnlGLPresenter(this);
            _SelectionType = SelectionType;
            _DtFormSelected = DtFormSelected;

            _TerritoryFilter = Territory;
            _DivisionFilter = Division;

            dgvLeft_Details.AutoGenerateColumns = false;
            dgvRight_Details.AutoGenerateColumns = false;
        }

        public enum SelectionType
        {
            JournalType,
            ChartOfAccount,
            GeneralLedgerOutput,
            Territory,
            Division,
            Department,
        }

        #region Function

        public DataTable getSelected()
        {
            return _DtSelected;
        }

        private void DgvVisibleColumn(DataGridView _dgv)
        {
            switch (_SelectionType)
            {
                case SelectionType.JournalType: foreach (DataGridViewColumn _col in _dgv.Columns)
                                                {
                                                    switch (_col.Name)
                                                    {
                                                        case "colL_JournalDesc":
                                                        case "colR_JournalDesc": _col.Visible = true; break;

                                                        default: _col.Visible = false; break;
                                                    }
                                                }
                                                break;

                case SelectionType.ChartOfAccount: foreach (DataGridViewColumn _col in _dgv.Columns)
                                                   {
                                                       switch (_col.Name)
                                                       {
                                                           case "colL_AccountCode":
                                                           case "colL_AccountDesc":
                                                           case "colR_AccountCode":
                                                           case "colR_AccountDesc": _col.Visible = true; break;

                                                           default: _col.Visible = false; break;
                                                       }
                                                   }
                                                   break;

                case SelectionType.GeneralLedgerOutput: foreach (DataGridViewColumn _col in _dgv.Columns)
                                                        {
                                                            switch (_col.Name)
                                                            {
                                                                case "colL_GLColumn":
                                                                case "colR_GLColumn": _col.Visible = true; break;

                                                                default: _col.Visible = false; break;
                                                            }
                                                        }
                                                        break;

                case SelectionType.Territory: foreach (DataGridViewColumn _col in _dgv.Columns)
                                              {
                                                  switch (_col.Name)
                                                  {
                                                      //case "colL_TerritoryAcc":
                                                      case "colL_TerritoryCode":
                                                      case "colL_TerritoryDesc":
                                                      //case "colR_TerritoryAcc":
                                                      case "colR_TerritoryCode":
                                                      case "colR_TerritoryDesc": _col.Visible = true; break;

                                                      default: _col.Visible = false; break;
                                                  }
                                              }
                                              break;

                case SelectionType.Division: foreach (DataGridViewColumn _col in _dgv.Columns)
                                              {
                                                  switch (_col.Name)
                                                  {
                                                      //case "colL_DivisionTerritory":
                                                      //case "colL_DivisionAcc":
                                                      case "colL_DivisionCode":
                                                      case "colL_DivisionDesc":
                                                      //case "colR_DivisionTerritory":
                                                      //case "colR_DivisionAcc":
                                                      case "colR_DivisionCode":
                                                      case "colR_DivisionDesc": _col.Visible = true; break;

                                                      default: _col.Visible = false; break;
                                                  }
                                              }
                                              break;

                case SelectionType.Department: foreach (DataGridViewColumn _col in _dgv.Columns)
                                              {
                                                  switch (_col.Name)
                                                  {
                                                      //case "colL_DeptTerritory":
                                                      //case "colL_DeptDivision":
                                                      //case "colL_DeptAcc":
                                                      case "colL_DeptCode":
                                                      case "colL_DeptDesc":
                                                      //case "colR_DeptTerritory":
                                                      //case "colR_DeptDivision":
                                                      //case "colR_DeptAcc":
                                                      case "colR_DeptCode":
                                                      case "colR_DeptDesc": _col.Visible = true; break;

                                                      default: _col.Visible = false; break;
                                                  }
                                              }
                                              break;
            }
        }

        private void DgvSort()
        {
            switch (_SelectionType)
            {
                case SelectionType.JournalType: _DtJournalType.DefaultView.Sort = "Description";
                                                _DtSelected.DefaultView.Sort = "Description";
                                                break;

                case SelectionType.ChartOfAccount: _DtCOA.DefaultView.Sort = "AccountCode"; 
                                                   _DtSelected.DefaultView.Sort = "AccountCode"; 
                                                   break;

                case SelectionType.GeneralLedgerOutput: _DtGLOutput.DefaultView.Sort = "GLColumn";
                                                        _DtSelected.DefaultView.Sort = "GLColumn";
                                                        break;
            }
        }

        private void LoadDisplay()
        {
            switch (_SelectionType)
            {
                case SelectionType.JournalType: _presenter.LoadPopJournalType();

                                                if (_DtFormSelected == null)
                                                {
                                                    _DtSelected = new DataTable();
                                                    _DtSelected.Columns.Add(new DataColumn("SourceType"));
                                                    _DtSelected.Columns.Add(new DataColumn("Description"));
                                                }
                                                else
                                                {
                                                    _DtSelected = _DtFormSelected;

                                                    foreach (DataRow _row in _DtSelected.Rows)
                                                    {
                                                        _DtJournalType.Rows.Remove(_DtJournalType.AsEnumerable().Where(a => a["SourceType"].ToString() == _row["SourceType"].ToString()).FirstOrDefault());
                                                    }
                                                }

                                                this.Text = "Select Journal Type";
                                                lbl_FormTitle.Text = this.Text;
                                                this.DgvVisibleColumn(dgvLeft_Details);
                                                this.DgvVisibleColumn(dgvRight_Details);
                                                dgvLeft_Details.DataSource = _DtJournalType;
                                                dgvRight_Details.DataSource = _DtSelected;
                                                break;

                case SelectionType.ChartOfAccount: _presenter.LoadPopChartOfAccount();

                                                   if (_DtFormSelected == null)
                                                   {
                                                       _DtSelected = new DataTable();
                                                       _DtSelected.Columns.Add(new DataColumn("AccountCode"));
                                                       _DtSelected.Columns.Add(new DataColumn("AccountDesc"));
                                                   }
                                                   else
                                                   {
                                                       _DtSelected = new DataTable();
                                                       _DtSelected = _DtFormSelected;

                                                       foreach (DataRow _row in _DtSelected.Rows)
                                                       {
                                                           if (_DtCOA.AsEnumerable().Where(a => a["AccountCode"].ToString() == _row["AccountCode"].ToString()).Count() > 0)
                                                           {
                                                               _DtCOA.Rows.Remove(_DtCOA.AsEnumerable().Where(a => a["AccountCode"].ToString() == _row["AccountCode"].ToString()).FirstOrDefault());
                                                           }
                                                       }
                                                   }

                                                   this.Text = "Select Chart of Account";
                                                   this.Size = new Size(703, 420);
                                                   lbl_FormTitle.Text = this.Text;
                                                   txtLeft_Filter.Size = new Size(302, 29);
                                                   txtRight_Filter.Size = new Size(302, 29);
                                                   dgvLeft_Details.Size = new Size(302, 260);
                                                   dgvRight_Details.Size = new Size(302, 260);
                                                   checkLeft_All.Size = new Size(302, 30);
                                                   checkRight_All.Size = new Size(302, 30);
                                                   btn_Ok.Location = new Point(((pnl_Footer.Width / 2) - (btn_Ok.Width + 5)), 12);
                                                   btn_Cancel.Location = new Point(btn_Ok.Location.X + btn_Ok.Width + 5, 12);
                                                   this.DgvVisibleColumn(dgvLeft_Details);
                                                   this.DgvVisibleColumn(dgvRight_Details);
                                                   dgvLeft_Details.DataSource = _DtCOA;
                                                   dgvRight_Details.DataSource = _DtSelected;
                                                   break;

                case SelectionType.GeneralLedgerOutput: _presenter.LoadPopOutputReference();

                                                        if (_DtFormSelected == null)
                                                        {
                                                            _DtSelected = new DataTable();
                                                            _DtSelected.Columns.Add(new DataColumn("GLColumn"));
                                                        }
                                                        else
                                                        {
                                                            _DtSelected = _DtFormSelected;
                                                            
                                                            foreach (DataRow _row in _DtSelected.Rows)
                                                            {
                                                                _DtGLOutput.Rows.Remove(_DtGLOutput.AsEnumerable().Where(a => a["GLColumn"].ToString() == _row["GLColumn"].ToString()).FirstOrDefault());
                                                            }
                                                        }

                                                        this.Text = "Select Output";
                                                        lbl_FormTitle.Text = this.Text;
                                                        this.DgvVisibleColumn(dgvLeft_Details);
                                                        this.DgvVisibleColumn(dgvRight_Details);
                                                        dgvLeft_Details.DataSource = _DtGLOutput;
                                                        dgvRight_Details.DataSource = _DtSelected;
                                                        break;

                case SelectionType.Territory: _presenter.LoadPopTerritory();

                                              if (_DtFormSelected == null)
                                              {
                                                  _DtSelected = new DataTable();
                                                  _DtSelected.Columns.Add(new DataColumn("AccountCode"));
                                                  _DtSelected.Columns.Add(new DataColumn("TerritoryCode"));
                                                  _DtSelected.Columns.Add(new DataColumn("TerritoryDesc"));
                                              }
                                              else
                                              {
                                                  _DtSelected = _DtFormSelected;

                                                  foreach (DataRow _row in _DtSelected.Rows)
                                                  {
                                                      _DtTerritoryCode.Rows.Remove(_DtTerritoryCode.AsEnumerable().Where(a => a["TerritoryCode"].ToString() == _row["TerritoryCode"].ToString()).FirstOrDefault());
                                                  }
                                              }

                                              this.Text = "Select Territory";
                                              lbl_FormTitle.Text = this.Text;
                                              this.DgvVisibleColumn(dgvLeft_Details);
                                              this.DgvVisibleColumn(dgvRight_Details);
                                              dgvLeft_Details.DataSource = _DtTerritoryCode;
                                              dgvRight_Details.DataSource = _DtSelected;
                                              break;

                case SelectionType.Division: _presenter.LoadPopRegion();

                                             if (_DtFormSelected == null)
                                             {
                                                 _DtSelected = new DataTable();
                                                 _DtSelected.Columns.Add(new DataColumn("AccountCode"));
                                                 _DtSelected.Columns.Add(new DataColumn("TerritoryCode"));
                                                 _DtSelected.Columns.Add(new DataColumn("DivisionCode"));
                                                 _DtSelected.Columns.Add(new DataColumn("DivisionDesc"));
                                             }
                                             else
                                             {
                                                 _DtSelected = _DtFormSelected;

                                                 foreach (DataRow _row in _DtSelected.Rows)
                                                 {
                                                     _DtDivisionCode.Rows.Remove(_DtDivisionCode.AsEnumerable().Where(a => a["DivisionCode"].ToString() == _row["DivisionCode"].ToString()).FirstOrDefault());
                                                 }
                                             }

                                             this.Text = "Select Division";
                                             lbl_FormTitle.Text = this.Text;
                                             this.DgvVisibleColumn(dgvLeft_Details);
                                             this.DgvVisibleColumn(dgvRight_Details);
                                             dgvLeft_Details.DataSource = _DtDivisionCode;
                                             dgvRight_Details.DataSource = _DtSelected;
                                             break;

                case SelectionType.Department: _presenter.LoadPopDepartment();

                                               if (_DtFormSelected == null)
                                               {
                                                   _DtSelected = new DataTable();
                                                   _DtSelected.Columns.Add(new DataColumn("DeptAcc"));
                                                   _DtSelected.Columns.Add(new DataColumn("DeptCode"));
                                                   _DtSelected.Columns.Add(new DataColumn("DeptDesc"));
                                                   _DtSelected.Columns.Add(new DataColumn("DivisionCode"));
                                                   _DtSelected.Columns.Add(new DataColumn("TerritoryCode"));
                                               }
                                               else
                                               {
                                                   _DtSelected = _DtFormSelected;

                                                   foreach (DataRow _row in _DtSelected.Rows)
                                                   {
                                                       _DtDepartmentCode.Rows.Remove(_DtDepartmentCode.AsEnumerable().Where(a => a["DeptCode"].ToString() == _row["DeptCode"].ToString()).FirstOrDefault());
                                                   }
                                               }

                                               this.Text = "Select Department";
                                               lbl_FormTitle.Text = this.Text;
                                               this.DgvVisibleColumn(dgvLeft_Details);
                                               this.DgvVisibleColumn(dgvRight_Details);
                                               dgvLeft_Details.DataSource = _DtDepartmentCode;
                                               dgvRight_Details.DataSource = _DtSelected;
                                               break;
            }
        }

        #endregion

        #region events

        private void frmPopSelection_Load(object sender, EventArgs e)
        {
            this.LoadDisplay();
        }

        private void btn_Ok_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void checkLeft_All_CheckedChanged(object sender, EventArgs e)
        {
            switch (checkLeft_All.Checked)
            {
                case true: dgvLeft_Details.SelectAll(); break;

                case false: dgvLeft_Details.ClearSelection(); break;
            }
        }

        private void checkRight_All_CheckedChanged(object sender, EventArgs e)
        {
            switch (checkRight_All.Checked)
            {
                case true: dgvRight_Details.SelectAll(); break;

                case false: dgvRight_Details.ClearSelection(); break;
            }
        }

        private void txtLeft_Filter_ButtonClick(object sender, EventArgs e)
        {
            _utility.DynamicFilterDgv(dgvLeft_Details, txtLeft_Filter.Text);
        }

        private void txtLeft_Filter_TextChanged(object sender, EventArgs e)
        {
            _utility.DynamicFilterDgv(dgvLeft_Details, txtLeft_Filter.Text);
        }

        private void txtRight_Filter_ButtonClick(object sender, EventArgs e)
        {
            _utility.DynamicFilterDgv(dgvRight_Details, txtRight_Filter.Text);
        }

        private void txtRight_Filter_TextChanged(object sender, EventArgs e)
        {
            _utility.DynamicFilterDgv(dgvRight_Details, txtRight_Filter.Text);
        }

        private void btn_MoveRightAll_Click(object sender, EventArgs e)
        {
            switch (_SelectionType)
            {
                case SelectionType.JournalType: for (int i = 0; i < _DtJournalType.Rows.Count; i++)
                    {
                        _DtSelected.Rows.Add(_DtJournalType.Rows[i]["SourceType"].ToString(), _DtJournalType.Rows[i]["Description"].ToString());
                        _DtJournalType.Rows.Remove(_DtJournalType.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.ChartOfAccount: for (int i = 0; i < _DtCOA.Rows.Count; i++)
                    {
                        _DtSelected.Rows.Add(_DtCOA.Rows[i]["AccountCode"].ToString(), _DtCOA.Rows[i]["AccountDesc"].ToString());
                        _DtCOA.Rows.Remove(_DtCOA.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.GeneralLedgerOutput: for (int i = 0; i < _DtGLOutput.Rows.Count; i++)
                    {
                        _DtSelected.Rows.Add(_DtGLOutput.Rows[i]["GLColumn"].ToString());
                        _DtGLOutput.Rows.Remove(_DtGLOutput.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.Territory: for (int i = 0; i < _DtTerritoryCode.Rows.Count; i++)
                    {
                        _DtSelected.Rows.Add(_DtTerritoryCode.Rows[i]["AccountCode"].ToString(), _DtTerritoryCode.Rows[i]["TerritoryCode"].ToString(), _DtTerritoryCode.Rows[i]["TerritoryDesc"].ToString());
                        _DtTerritoryCode.Rows.Remove(_DtTerritoryCode.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.Division: for (int i = 0; i < _DtDivisionCode.Rows.Count; i++)
                    {
                        _DtSelected.Rows.Add(_DtDivisionCode.Rows[i]["AccountCode"].ToString(), _DtDivisionCode.Rows[i]["TerritoryCode"].ToString(), _DtDivisionCode.Rows[i]["DivisionCode"].ToString(), _DtDivisionCode.Rows[i]["DivisionDesc"].ToString());
                        _DtDivisionCode.Rows.Remove(_DtDivisionCode.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.Department: for (int i = 0; i < _DtDepartmentCode.Rows.Count; i++)
                    {
                        _DtSelected.Rows.Add(_DtDepartmentCode.Rows[i]["DeptAcc"].ToString(), _DtDepartmentCode.Rows[i]["DeptCode"].ToString(), _DtDepartmentCode.Rows[i]["DeptDesc"].ToString(), _DtDepartmentCode.Rows[i]["DivisionCode"].ToString(), _DtDepartmentCode.Rows[i]["TerritoryCode"].ToString());
                        _DtDepartmentCode.Rows.Remove(_DtDepartmentCode.Rows[i]);
                        i--;
                    }
                    break;
            }

            this.DgvSort();
            checkLeft_All.Checked = false;
        }

        private void btn_MoveRight_Click(object sender, EventArgs e)
        {
            int _SelectedCount = dgvLeft_Details.SelectedRows.Count;

            switch (_SelectionType)
            {
                case SelectionType.JournalType: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtSelected.Rows.Add(dgvLeft_Details.SelectedRows[0].Cells["colL_JournalType"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_JournalDesc"].Value.ToString());
                        dgvLeft_Details.Rows.Remove(dgvLeft_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.ChartOfAccount: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtSelected.Rows.Add(dgvLeft_Details.SelectedRows[0].Cells["colL_AccountCode"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_AccountDesc"].Value.ToString());
                        dgvLeft_Details.Rows.Remove(dgvLeft_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.GeneralLedgerOutput: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtSelected.Rows.Add(dgvLeft_Details.SelectedRows[0].Cells["colL_GLColumn"].Value.ToString());
                        dgvLeft_Details.Rows.Remove(dgvLeft_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.Territory: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtSelected.Rows.Add(dgvLeft_Details.SelectedRows[0].Cells["colL_TerritoryAcc"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_TerritoryCode"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_TerritoryDesc"].Value.ToString());
                        dgvLeft_Details.Rows.Remove(dgvLeft_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.Division: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtSelected.Rows.Add(dgvLeft_Details.SelectedRows[0].Cells["colL_DivisionAcc"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_DivisionTerritory"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_DivisionCode"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_DivisionDesc"].Value.ToString());
                        dgvLeft_Details.Rows.Remove(dgvLeft_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.Department: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtSelected.Rows.Add(dgvLeft_Details.SelectedRows[0].Cells["colL_DeptAcc"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_DeptCode"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_DeptDesc"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_DeptDivision"].Value.ToString(), dgvLeft_Details.SelectedRows[0].Cells["colL_DeptTerritory"].Value.ToString());
                        dgvLeft_Details.Rows.Remove(dgvLeft_Details.SelectedRows[0]);
                    }
                    break;
            }

            this.DgvSort();
            checkLeft_All.Checked = false;
        }

        private void btn_MoveLeftAll_Click(object sender, EventArgs e)
        {
            switch (_SelectionType)
            {
                case SelectionType.JournalType: for (int i = 0; i < _DtSelected.Rows.Count; i++)
                    {
                        _DtJournalType.Rows.Add(_DtSelected.Rows[i]["SourceType"].ToString(), _DtSelected.Rows[i]["Description"].ToString());
                        _DtSelected.Rows.Remove(_DtSelected.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.ChartOfAccount: for (int i = 0; i < _DtSelected.Rows.Count; i++)
                    {
                        _DtCOA.Rows.Add(_DtSelected.Rows[i]["AccountCode"].ToString(), _DtSelected.Rows[i]["AccountDesc"].ToString());
                        _DtSelected.Rows.Remove(_DtSelected.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.GeneralLedgerOutput: for (int i = 0; i < _DtSelected.Rows.Count; i++)
                    {
                        _DtGLOutput.Rows.Add(_DtSelected.Rows[i]["GLColumn"].ToString());
                        _DtSelected.Rows.Remove(_DtSelected.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.Territory: for (int i = 0; i < _DtSelected.Rows.Count; i++)
                    {
                        _DtTerritoryCode.Rows.Add(_DtSelected.Rows[i]["AccountCode"].ToString(), _DtSelected.Rows[i]["TerritoryCode"].ToString(), _DtSelected.Rows[i]["TerritoryDesc"].ToString());
                        _DtSelected.Rows.Remove(_DtSelected.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.Division: for (int i = 0; i < _DtSelected.Rows.Count; i++)
                    {
                        _DtDivisionCode.Rows.Add(_DtSelected.Rows[i]["AccountCode"].ToString(), _DtSelected.Rows[i]["TerritoryCode"].ToString(), _DtSelected.Rows[i]["DivisionCode"].ToString(), _DtSelected.Rows[i]["DivisionDesc"].ToString());
                        _DtSelected.Rows.Remove(_DtSelected.Rows[i]);
                        i--;
                    }
                    break;

                case SelectionType.Department: for (int i = 0; i < _DtSelected.Rows.Count; i++)
                    {
                        _DtDepartmentCode.Rows.Add(_DtSelected.Rows[i]["DeptAcc"].ToString(), _DtSelected.Rows[i]["DeptCode"].ToString(), _DtSelected.Rows[i]["DeptDesc"].ToString(), _DtSelected.Rows[i]["DivisionCode"].ToString(), _DtSelected.Rows[i]["TerritoryCode"].ToString());
                        _DtSelected.Rows.Remove(_DtSelected.Rows[i]);
                        i--;
                    }
                    break;
            }

            this.DgvSort();
            checkRight_All.Checked = false;
        }

        private void btn_MoveLeft_Click(object sender, EventArgs e)
        {
            int _SelectedCount = dgvRight_Details.SelectedRows.Count;

            switch (_SelectionType)
            {
                case SelectionType.JournalType: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtJournalType.Rows.Add(dgvRight_Details.SelectedRows[0].Cells["colR_JournalType"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_JournalDesc"].Value.ToString());
                        dgvRight_Details.Rows.Remove(dgvRight_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.ChartOfAccount: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtCOA.Rows.Add(dgvRight_Details.SelectedRows[0].Cells["colR_AccountCode"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_AccountDesc"].Value.ToString());
                        dgvRight_Details.Rows.Remove(dgvRight_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.GeneralLedgerOutput: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtGLOutput.Rows.Add(dgvRight_Details.SelectedRows[0].Cells["colR_GLColumn"].Value.ToString());
                        dgvRight_Details.Rows.Remove(dgvRight_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.Territory: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtTerritoryCode.Rows.Add(dgvRight_Details.SelectedRows[0].Cells["colR_TerritoryAcc"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_TerritoryCode"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_TerritoryDesc"].Value.ToString());
                        dgvRight_Details.Rows.Remove(dgvRight_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.Division: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtDivisionCode.Rows.Add(dgvRight_Details.SelectedRows[0].Cells["colR_DivisionAcc"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_DivisionTerritory"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_DivisionCode"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_DivisionDesc"].Value.ToString());
                        dgvRight_Details.Rows.Remove(dgvRight_Details.SelectedRows[0]);
                    }
                    break;

                case SelectionType.Department: for (int i = 0; i < _SelectedCount; i++)
                    {
                        _DtDepartmentCode.Rows.Add(dgvRight_Details.SelectedRows[0].Cells["colR_DeptAcc"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_DeptCode"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_DeptDesc"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_DeptDivision"].Value.ToString(), dgvRight_Details.SelectedRows[0].Cells["colR_DeptTerritory"].Value.ToString());
                        dgvRight_Details.Rows.Remove(dgvRight_Details.SelectedRows[0]);
                    }
                    break;
            }

            this.DgvSort();
            checkRight_All.Checked = false;
        }

        #endregion

        #region Interface

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            throw new NotImplementedException();
        }

        public DataTable DtGLOutput
        {
            get { return _DtGLOutput; }

            set { _DtGLOutput = value; }
        }

        public DataTable DtCOA
        {
            set { _DtCOA = value; }
        }

        public DataTable DtJournalType
        {
            set { _DtJournalType = value; }
        }

        #endregion


        public DataTable DtTerritoryCode
        {
            set { _DtTerritoryCode = value; }
        }

        public DataTable DtDivisionCode
        {
            set { _DtDivisionCode = value; }
        }

        public DataTable DtDepartmentCode
        {
            set { _DtDepartmentCode = value; }
        }

        public IList<string> TerritoryFilter
        {
            get { return _TerritoryFilter; }
        }

        public IList<string> DivisionFilter
        {
            get { return _DivisionFilter; }
        }
    }
}
