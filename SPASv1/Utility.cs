using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using System.Xml;
using System.Configuration;
using System.Data;
using System.ComponentModel;
using DevComponents.DotNetBar.Controls;
using System.Drawing;
using System.Data.Entity.Validation;
using System.ComponentModel.DataAnnotations;
using DevComponents.Editors.DateTimeAdv;
using Microsoft.VisualBasic;
using SPASv1.Domain.Models;
using MaterialSkin.Controls;
using System.IO;
using SPASv1.Forms.ActionFrm;
using System.Runtime.InteropServices;
using System.Globalization;
//using SPASv1.Components;

namespace SPASv1.Utilities
{
    public class Utility
    {
        private MaterialCheckBox _dgvSelectAll;
        private frmMessageBox _MsgBox = new frmMessageBox();

        //private string CheckVoucher_ReportPath = ConfigurationManager.AppSettings.Get("CheckVoucher_ReportPath");
        private string Transmittal_ReportPath = ConfigurationManager.AppSettings.Get("Transmittal_ReportPath");
        private string CWS_TextPath = ConfigurationManager.AppSettings.Get("CWS_TextPath");
        private string Daily_Issued_Checks_SavePath = ConfigurationManager.AppSettings.Get("Daily_Issued_Checks_SavePath");
        private string GL_Path = ConfigurationManager.AppSettings.Get("GL_Path");
        private string SPAS_Path = ConfigurationManager.AppSettings.Get("SPAS_Path");
        private string PR_Path = ConfigurationManager.AppSettings.Get("PR_Path");
        private string Invoice_Path = ConfigurationManager.AppSettings.Get("Invoice_Path");
        private string InvoicePath_ROPTransmittal_LocalPath = string.Empty;
        private string InvoicePath_CSVTransmittal_LocalPath = string.Empty;
        private string InvoicePath_CABProcessSheet_LocalPath = string.Empty;
        private string InvoicePath_USBProcessSheet_LocalPath = string.Empty;
        private string PR_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("PR_LoaderTemplate_Path");
        private string APV_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("APV_LoaderTemplate_Path");
        private string BankRecon_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("BankRecon_LoaderTemplate_Path");
        private string PR_BatchScannedDocs = ConfigurationManager.AppSettings.Get("PR_BatchScannedDocs");
        private string APV_BankRecon_localPath = ConfigurationManager.AppSettings.Get("APV_BankRecon_localPath");
        private string RptManager_LocalPath = ConfigurationManager.AppSettings.Get("RptManager_Path");
        private string Server_AttachmentPath = ConfigurationManager.AppSettings.Get("Server_AttachmentPath");
        private string AttachmentList = ConfigurationManager.AppSettings.Get("AttachmentList");
        private string LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("LoaderTemplate_Path");
        //private string BSIS_ExcelReport_Output = ConfigurationManager.AppSettings.Get("BSIS_Path");

        //AR Path
        private string CMDM_Attachment_output = ConfigurationManager.AppSettings.Get("CMDM_AttachmentLocal");
        private string CMDM_SOA_output = ConfigurationManager.AppSettings.Get("CMDM_SOAPath");
        private string JV_Attachment_output = ConfigurationManager.AppSettings.Get("JV_AttachmentLocal");
        private string Adv_Report_output = ConfigurationManager.AppSettings.Get("Adv_Path");

        private string _strNumbers = "0123456789";
        private string _strFloat = ",.0123456789";
        private string _strDate = "/0123456789";
        private string _strAlphabet = " ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyz\r\n";
        private string _strSpecialChar = " !@#$%^&*()_+,./-:;`~\r\n";
        private string _strAlphaNumeric = " ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyz.0123456789-\r\n";
        private string _strMixChar = " ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyz.0123456789!@#$%^&*()_+,./-:;`~\r\n";

        private string[] ServerFolders = 
        { "BankRecon Upload", "Invoice Batch Upload", "Invoice Docs", "Invoice Dtl Upload", 
          "Payment", "Payment Request Batch Upload", "Payment Request Dtl Upload", "PR Docs", "Transmittal" };

        //private enum ServerFolders
        //{
        //    BankRecon = "BankRecon Upload",
        //    InvBatchUpload = "Invoice Batch Upload",
        //    InvDocs = "Invoice Docs",
        //    InvDtlUpload = "Invoice Dtl Upload",
        //    Payment = "Payment",
        //    PRBatchUpload = "Payment Request Batch Upload",
        //    PRDtlBatchUpload = "Payment Request Dtl Upload",
        //    PRDocs = "PR Docs",
        //    Transmittal = "Transmittal"
        //}

        public void CreateSPASReportFolder()
        {
            PR_BatchScannedDocs = Path.Combine(ConfigurationManager.AppSettings.Get("PR_BatchScannedDocs"), GlobalVar.RefCompany.CompanyCode);
            PR_Path = Path.Combine(ConfigurationManager.AppSettings.Get("PR_Path"), GlobalVar.RefCompany.CompanyCode, "PR_Docs\\");//ConfigurationManager.AppSettings.Get("PR_Path");
            Invoice_Path = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\");//ConfigurationManager.AppSettings.Get("PR_Path");
            InvoicePath_ROPTransmittal_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\ROP Transmittal Docs");
            InvoicePath_CSVTransmittal_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\CSV Transmittal Docs");
            InvoicePath_CABProcessSheet_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\CAB Process Sheet");
            InvoicePath_USBProcessSheet_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\USB Process Sheet");
            LoaderTemplate_Path = Path.Combine(ConfigurationManager.AppSettings.Get("LoaderTemplate_Path"), GlobalVar.RefCompany.CompanyCode);

            if (!Directory.Exists(Path.Combine(ConfigurationManager.AppSettings.Get("Server_AttachmentPath"), GlobalVar.RefCompany.CompanyCode)))
            {
                Directory.CreateDirectory(Path.Combine(ConfigurationManager.AppSettings.Get("Server_AttachmentPath"), GlobalVar.RefCompany.CompanyCode));
                foreach (var item in ServerFolders)
                {
                    Directory.CreateDirectory(Path.Combine(ConfigurationManager.AppSettings.Get("Server_AttachmentPath"), GlobalVar.RefCompany.CompanyCode, item));
                }
            }

            if (!Directory.Exists(SPAS_Path))
            {
                Directory.CreateDirectory(SPAS_Path);
                Directory.CreateDirectory(GL_Path);
                Directory.CreateDirectory(Daily_Issued_Checks_SavePath);
                Directory.CreateDirectory(CWS_TextPath);
                Directory.CreateDirectory(Transmittal_ReportPath);
                Directory.CreateDirectory(PR_Path);
                Directory.CreateDirectory(PR_BatchScannedDocs);
                Directory.CreateDirectory(Invoice_Path);
                Directory.CreateDirectory(PR_LoaderTemplate_Path);
                Directory.CreateDirectory(APV_LoaderTemplate_Path);
                Directory.CreateDirectory(BankRecon_LoaderTemplate_Path);
                Directory.CreateDirectory(CMDM_Attachment_output);
                Directory.CreateDirectory(CMDM_SOA_output);
                Directory.CreateDirectory(JV_Attachment_output);
                Directory.CreateDirectory(Adv_Report_output);
                Directory.CreateDirectory(InvoicePath_ROPTransmittal_LocalPath);
                Directory.CreateDirectory(InvoicePath_CSVTransmittal_LocalPath);
                Directory.CreateDirectory(InvoicePath_CABProcessSheet_LocalPath);
                Directory.CreateDirectory(InvoicePath_USBProcessSheet_LocalPath);
                Directory.CreateDirectory(APV_BankRecon_localPath);
                Directory.CreateDirectory(RptManager_LocalPath);
                //Directory.CreateDirectory(BSIS_ExcelReport_Output);
            }
            else
            {
                if (!Directory.Exists(GL_Path))
                {
                    Directory.CreateDirectory(GL_Path);
                }
                if (!Directory.Exists(Daily_Issued_Checks_SavePath))
                {
                    Directory.CreateDirectory(Daily_Issued_Checks_SavePath);
                }
                if (!Directory.Exists(CWS_TextPath))
                {
                    Directory.CreateDirectory(CWS_TextPath);
                }
                if (!Directory.Exists(Transmittal_ReportPath))
                {
                    Directory.CreateDirectory(Transmittal_ReportPath);
                }
                if (!Directory.Exists(PR_Path))
                {
                    Directory.CreateDirectory(PR_Path);
                }
                if (!Directory.Exists(Invoice_Path))
                {
                    Directory.CreateDirectory(Invoice_Path);
                }
                if (!Directory.Exists(PR_LoaderTemplate_Path))
                {
                    Directory.CreateDirectory(PR_LoaderTemplate_Path);
                }
                if (!Directory.Exists(APV_LoaderTemplate_Path))
                {
                    Directory.CreateDirectory(APV_LoaderTemplate_Path);
                }
                if (!Directory.Exists(BankRecon_LoaderTemplate_Path))
                {
                    Directory.CreateDirectory(BankRecon_LoaderTemplate_Path);
                }
                if (!Directory.Exists(CMDM_Attachment_output))
                {
                    Directory.CreateDirectory(CMDM_Attachment_output);
                }
                if (!Directory.Exists(CMDM_SOA_output))
                {
                    Directory.CreateDirectory(CMDM_SOA_output);
                }
                if (!Directory.Exists(JV_Attachment_output))
                {
                    Directory.CreateDirectory(JV_Attachment_output);
                }
                if (!Directory.Exists(Adv_Report_output))
                {
                    Directory.CreateDirectory(Adv_Report_output);
                }

                if (!Directory.Exists(InvoicePath_ROPTransmittal_LocalPath))
                {
                    Directory.CreateDirectory(InvoicePath_ROPTransmittal_LocalPath);
                }
                if (!Directory.Exists(InvoicePath_CSVTransmittal_LocalPath))
                {
                    Directory.CreateDirectory(InvoicePath_CSVTransmittal_LocalPath);
                }
                if (!Directory.Exists(InvoicePath_CABProcessSheet_LocalPath))
                {
                    Directory.CreateDirectory(InvoicePath_CABProcessSheet_LocalPath);
                }
                if (!Directory.Exists(InvoicePath_USBProcessSheet_LocalPath))
                {
                    Directory.CreateDirectory(InvoicePath_USBProcessSheet_LocalPath);
                }

                if (!Directory.Exists(PR_BatchScannedDocs))
                {
                    Directory.CreateDirectory(PR_BatchScannedDocs);
                }
                if (!Directory.Exists(APV_BankRecon_localPath))
                {
                    Directory.CreateDirectory(APV_BankRecon_localPath);
                }
                if (!Directory.Exists(RptManager_LocalPath))
                {
                    Directory.CreateDirectory(RptManager_LocalPath);
                }
                if (!Directory.Exists(LoaderTemplate_Path))
                {
                    Directory.CreateDirectory(LoaderTemplate_Path);
                    foreach (var file in Directory.GetFiles(AttachmentList))
                        File.Copy(file, Path.Combine(LoaderTemplate_Path, Path.GetFileName(file)));
                }

            }
        }

        public int GetPaymentID(string PaymentDesc, ref IList<RefPaymentType> _RefPaymentType)
        {
            int paymentID = 0;
            foreach (RefPaymentType item in _RefPaymentType)
            {
                if (item.PaymentDesc == PaymentDesc)
                {
                    paymentID = item.PaymentID;
                    break;
                }
            }
            return paymentID;
        }

        #region Attachment

        public void CreateFolders(List<String> _Folders)
        {
            foreach (String _folder in _Folders)
            {
                this.CreateFolder(_folder);
            }
        }

        public void CreateFolder(String FolderPath)
        {
            if (!Directory.Exists(FolderPath))
            {
                Directory.CreateDirectory(FolderPath);
            }
        }

        public void Upload_AttachmentToServer(string ServerPath, string FileName)
        {
            int FileNameIndex = 0;
            string file = FileName;
            if (File.Exists(ServerPath + Path.GetFileName(file)))
            {
                return;
            }
            else
            {
                string CopyToServerFN = string.Empty;//Path.GetFileNameWithoutExtension(file);
                CopyToServerFN = Path.Combine(ServerPath, CopyToServerFN);

                string _FullPath = string.Empty;
                _FullPath = CopyToServerFN;

                while (File.Exists(_FullPath))
                {
                    _FullPath = CopyToServerFN;
                    FileNameIndex += 1;
                    string index = "(" + FileNameIndex + ")";
                    _FullPath = CopyToServerFN.Insert(CopyToServerFN.LastIndexOf('.'), index);
                    //CopyToServerFN = CopyToServerFN.Insert(CopyToServerFN.LastIndexOf('.'),index);
                }

                CopyToServerFN = _FullPath;

                File.Copy(file, CopyToServerFN);
            }
        }

        public void Update_UploadDocs(ref DataGridView dgv, string ReferenceNo, string ServerPath)
        {
            if (dgv.Rows.Count > 0)
            {
                // Read the files  
                int FileNameIndex = 0;
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    string file = dgv.Rows[i].Cells[0].Value.ToString();
                    if (dgv.Rows[i].Visible)
                    {
                        if (File.Exists(ServerPath + Path.GetFileName(file)))
                        {
                            continue;
                        }
                        else
                        {
                            string CopyToServerFN = Path.GetFileNameWithoutExtension(ReferenceNo.Replace(@"-", string.Empty)) + "_" + Path.GetFileName(file);
                            CopyToServerFN = Path.Combine(ServerPath, CopyToServerFN);

                            string _FullPath = string.Empty;
                            _FullPath = CopyToServerFN;

                            while (File.Exists(_FullPath))
                            {
                                _FullPath = CopyToServerFN;
                                FileNameIndex += 1;
                                string index = "(" + FileNameIndex + ")";
                                _FullPath = CopyToServerFN.Insert(CopyToServerFN.LastIndexOf('.'), index);
                            }

                            CopyToServerFN = _FullPath;

                            File.Copy(file, CopyToServerFN);

                            //string CopyToServerFN = Path.Combine(ServerPath, Path.GetFileNameWithoutExtension(ReferenceNo.Replace(@"-", string.Empty)));
                            //CopyToServerFN = CopyToServerFN + "." + file.Substring(file.LastIndexOf('.') + 1);
                            //while (File.Exists(CopyToServerFN))
                            //{
                            //    FileNameIndex += 1;
                            //    CopyToServerFN = Path.Combine(ServerPath, Path.GetFileNameWithoutExtension(ReferenceNo.Replace(@"-", string.Empty) + FileNameIndex));
                            //    CopyToServerFN = CopyToServerFN + "." + file.Substring(file.LastIndexOf('.') + 1);
                            //}
                            //File.Copy(file, CopyToServerFN);
                        }
                    }
                    else
                    {
                        if (!File.Exists(ServerPath + Path.GetFileName(file)))
                        {
                            continue;
                        }
                        else
                        {
                            File.Delete(file);
                        }
                    }
                }
            }
        }

        public void Create_UploadDocs(ref DataGridView dgv, string ReferenceNo, string ServerPath)
        {
            if (dgv.Rows.Count > 0 && !string.IsNullOrEmpty(ReferenceNo))
            {
                // Read the files
                foreach (DataGridViewRow _row in dgv.Rows.Cast<DataGridViewRow>().Where(a => a.Visible == true))
                {
                    string FileNameRef = _row.Cells[0].Value.ToString();
                    string CopyToServerFN = Path.GetFileNameWithoutExtension(ReferenceNo.Replace(@"-", string.Empty)) + "_" + Path.GetFileName(_row.Cells[0].Value.ToString());
                    CopyToServerFN = Path.Combine(ServerPath, CopyToServerFN);

                    int FileNameIndex = 0;
                    string _FullPath = string.Empty;
                    _FullPath = CopyToServerFN;

                    while (File.Exists(_FullPath))
                    {
                        _FullPath = CopyToServerFN;
                        FileNameIndex += 1;
                        string index = "(" + FileNameIndex + ")";
                        _FullPath = CopyToServerFN.Insert(CopyToServerFN.LastIndexOf('.'), index);
                    }

                    CopyToServerFN = _FullPath;

                    File.Copy(FileNameRef, CopyToServerFN);
                }

                //int FileNameIndex = 0;
                //for (int i = 0; i < dgv.Rows.Count; i++)
                //{
                //    if (dgv.Rows[i].Visible)
                //    {
                //        string file = dgv.Rows[i].Cells[0].Value.ToString();
                //        string CopyToServerFN = Path.Combine(ServerPath, Path.GetFileNameWithoutExtension(ReferenceNo.Replace(@"-", string.Empty)));
                //        CopyToServerFN = CopyToServerFN + "." + file.Substring(file.LastIndexOf('.') + 1);
                //        while (File.Exists(CopyToServerFN))
                //        {
                //            FileNameIndex += 1;
                //            CopyToServerFN = Path.Combine(ServerPath, Path.GetFileNameWithoutExtension(ReferenceNo.Replace(@"-", string.Empty) + FileNameIndex));
                //            CopyToServerFN = CopyToServerFN + "." + file.Substring(file.LastIndexOf('.') + 1);
                //        }
                //        File.Copy(file, CopyToServerFN);
                //    }
                //}
            }
        }

        public void CopyToGridDocs(ref OpenFileDialog openFileDialog1, ref DataGridView dgv)
        {
            //openFileDialog1.Reset();
            DialogResult dr = openFileDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                foreach (String file in openFileDialog1.FileNames)
                {
                    dgv.Rows.Add(file, Path.GetFileName(file));
                    //PR_btnUploadDocs.Text += file;
                }
            }
        }

        public string GetFileSizeUploadedDocs(List<string> _AttachmentList)
        {
            long length = 0;

            for (int i = 0; i < _AttachmentList.Count; i++)
            {
                length += new System.IO.FileInfo(_AttachmentList[i].ToString()).Length;

            }
            length = length / (1024 * 1024);

            return length.ToString();
        }

        public void LookUpDocs(ref DataGridView dgv, string ReferenceNo, string ServerPath)
        {
            if (!string.IsNullOrEmpty(ReferenceNo))
            {
                dgv.Rows.Clear();

                DirectoryInfo directory = new DirectoryInfo(ServerPath);
                List<FileInfo> FileList = new List<FileInfo>();
                FileList = directory.GetFiles("*" + ReferenceNo.Replace(@"-", string.Empty).TrimStart().TrimEnd().ToUpper() + "*.*",
                                                            SearchOption.AllDirectories).ToList();
                foreach (FileInfo FileInfo in FileList)
                {
                    dgv.Rows.Add(ServerPath + FileInfo.Name, Path.GetFileName(FileInfo.Name));
                }
                //FileInfo[] files = directory.GetFiles();
                //List<string> FilteredFiles = new List<string>();

                //var filtered = files.Where(f => !f.Attributes.HasFlag(FileAttributes.Hidden));

                //foreach (var f in filtered)
                //{
                //    FilteredFiles.Add(f.ToString());
                //}

                ////string[] fileEntries = Directory.GetFiles(ServerPath);

                //foreach (string fileName in FilteredFiles)
                //{
                //    if (fileName.Contains(ReferenceNo.Replace(@"-", string.Empty)))
                //    {
                //        dgv.Rows.Add(ServerPath + fileName, Path.GetFileName(fileName));
                //    }
                //}
            }
        }

        public void ViewAttachment(ref DataGridView dgv, int RowIndex, string LocalPath)
        {
            if (dgv.Rows.Count > 0)
            {
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (i == RowIndex)
                    {
                        string _File = LocalPath + @"\" + dgv.Rows[i].Cells[1].Value.ToString();
                        if (File.Exists(_File))
                        {
                            File.Delete(_File);
                        }
                        File.Copy(dgv.Rows[i].Cells[0].Value.ToString(), _File);
                        System.Diagnostics.Process.Start(_File);
                        //PR_dgvAttachment.Rows.Remove();
                    }
                }
            }
        }

        public void RemoveAttachment(ref DataGridView dgv, int RowIndex)
        {
            if (dgv.Rows.Count > 0)
            {
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (i == RowIndex)
                    {
                        dgv.Rows[i].Visible = false;
                    }
                }
            }
        }

        #endregion

        #region Radius

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr Radius
        (
            int nLeftRect,     // x-coordinate of upper-left corner
            int nTopRect,      // y-coordinate of upper-left corner
            int nRightRect,    // x-coordinate of lower-right corner
            int nBottomRect,   // y-coordinate of lower-right corner
            int nWidthEllipse, // height of ellipse
            int nHeightEllipse // width of ellipse
        );

        public void CreateRadius(Control _control, int RadiusSize)
        {
            _control.Region = Region.FromHrgn(Radius(0, 0, _control.Width, _control.Height, RadiusSize, RadiusSize));
        }

        #endregion

        #region DataGridView

        public void DgvChangeSortColor(object sender, DataGridViewCellPaintingEventArgs e)
        {
            var grid = (DataGridView)sender;
            var sortIconColor = Color.White;

            if (e.RowIndex == -1 && e.ColumnIndex > -1 && grid.SortedColumn != null)
            {
                using (var b = new SolidBrush(grid.BackgroundColor))
                {
                    //Draw Background
                    e.PaintBackground(e.CellBounds, false);

                    //Draw Text Default
                    e.Paint(e.CellBounds, DataGridViewPaintParts.ContentForeground);

                    //Draw Text Custom
                    //TextRenderer.DrawText(e.Graphics, string.Format("{0}", e.FormattedValue), e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

                    //Draw Sort Icon
                    if (grid.SortedColumn.Index == e.ColumnIndex)
                    {
                        var sortIcon = grid.SortOrder == SortOrder.Ascending ? "▲" : "▼";

                        //Or draw an icon here.
                        TextRenderer.DrawText(e.Graphics, sortIcon, e.CellStyle.Font, e.CellBounds, sortIconColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
                    }

                    //Prevent Default Paint
                    e.Handled = true;
                }
            }
        }

        public void DgvPaintOnDots(object sender, DataGridViewCellPaintingEventArgs e)
        {
            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Focus);
            e.Handled = true;
        }

        public void CheckDgvIfSelectedAll(DataGridView dgv, String CheckBoxCol, String CheckBoxName)
        {
            ((MaterialSkin.Controls.MaterialCheckBox)dgv.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == (CheckBoxName).ToUpper()).FirstOrDefault()).Checked =
                        dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[CheckBoxCol].Value) == true).Count() == dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count();
        }

        public void AddSelectAllToDgv(DataGridView dgv, String CheckBoxName)
        {
            if (dgv.Rows.Count <= 0)
            {
                return;
            }

            if (dgv.Controls.Cast<Control>().Where(a => a is MaterialCheckBox && a.Name.ToUpper() == CheckBoxName.ToUpper()).Count() == 1 &&
                dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count() <= 0)
            {
                dgv.Controls.Remove(dgv.Controls.Cast<Control>().Where(a => a is MaterialCheckBox && a.Name.ToUpper() == CheckBoxName.ToUpper()).FirstOrDefault());
            }
            else if (dgv.Controls.Cast<Control>().Where(a => a is MaterialCheckBox && a.Name.ToUpper() == CheckBoxName.ToUpper()).Count() == 0 &&
                dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false).Count() > 0)
            {
                _dgvSelectAll = new MaterialCheckBox();
                _dgvSelectAll.Name = CheckBoxName;
                _dgvSelectAll.Size = new Size(dgv.FirstDisplayedCell.ContentBounds.Width, dgv.FirstDisplayedCell.ContentBounds.Height);
                _dgvSelectAll.MouseClick += (sender, e) => DataGridViewSelectAll_CheckChanged(sender, e, dgv);
                dgv.Controls.Add(_dgvSelectAll);

                Rectangle oRectangle = dgv.GetCellDisplayRectangle(0, -1, true);
                Point oPoint = new Point();

                oPoint.X = oRectangle.Location.X + (oRectangle.Width - _dgvSelectAll.Width) / 2;
                oPoint.Y = oRectangle.Location.Y + (oRectangle.Height - _dgvSelectAll.Height) / 2;

                _dgvSelectAll.Location = oPoint;
            }
        }

        private void DataGridViewSelectAll_CheckChanged(object sender, MouseEventArgs e, DataGridView dgv)
        {
            Cursor.Current = Cursors.WaitCursor;
            //for (int i = 0; i < dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).Count(); i++)
            //{
            //    dgv.Rows[i].Cells[0].Value = ((MaterialCheckBox)sender).Checked;
            //    //_row.Cells[0].Value = ((MaterialCheckBox)sender).Checked;
            //}
            ////foreach (DataGridViewRow _row in dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true))
            ////{
            ////    _row.Cells[0].Value = ((MaterialCheckBox)sender).Checked;
            ////}

            //dgv.RefreshEdit();

            //dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).ToList().ForEach(a => { a.Cells[0].Value = ((MaterialCheckBox)sender).Checked; });
            dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).All(a => { a.Cells[0].Value = ((MaterialCheckBox)sender).Checked; return true; });
            dgv.RefreshEdit();
        }

        public void AddToGrid(string[] txts, DataGridView dgv)
        {
            dgv.Rows.Add(txts);
        }

        public void DeleteRowToGrid(DataGridView dgv, DataGridViewCellEventArgs e, int column)
        {
            if (e.RowIndex == dgv.NewRowIndex || e.RowIndex < 0)
                return;

            //Check if click is on specific column 
            if (e.ColumnIndex == dgv.Columns[column].Index)
            {
                //Put some logic here, for example to remove row from your binding list.
                dgv.Rows.RemoveAt(e.RowIndex);
            }
        }

        public static bool IsDateTime(string txtDate)
        {
            DateTime tempDate;
            return DateTime.TryParse(txtDate, out tempDate);
        }

        public static bool IsDecimal(string TxtString)
        {
            decimal tempDeci;
            return decimal.TryParse(TxtString, out tempDeci);
        }

        public static bool IsInt(string TxtString)
        {
            int tempInt;
            return int.TryParse(TxtString, out tempInt);
        }

        public void DynamicFilterDgv(DataGridView dgv, string FilterBy)
        {
            try
            {
                //DataTable dt = new DataTable();
                //dt = (dgv.DataSource as DataTable);

                //DataTable dt2 = new DataTable();
                //foreach (DataGridViewColumn col in dgv.Columns)
                //{
                //    if (col.ValueType == null)
                //    {
                //        col.ValueType = typeof(bool);
                //    }
                //    dt2.Columns.Add(col.Name, col.Value);

                //}

                //foreach (DataGridViewRow row in dgv.Rows)
                //{
                //    DataRow dRow = dt2.NewRow();
                //    foreach (DataGridViewCell cell in row.Cells)
                //    {
                //        dRow[cell.ColumnIndex] = cell.FormattedValue;
                //    }
                //    dt2.Rows.Add(dRow);
                //}

                //if (dgv.DataSource != null && dgv.Rows.Count > 0)
                //{
                if (String.IsNullOrWhiteSpace(FilterBy))
                {
                    (dgv.DataSource as DataTable).DefaultView.RowFilter = null;
                }
                else
                {
                    string _condition = "";

                    foreach (DataGridViewColumn _col in dgv.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText) && a.Visible == true))
                    {
                        switch (_col.ValueType.Name.ToUpper())
                        {
                            case "BOOLEAN":

                                break;
                            case "DATETIME":

                                if (IsDateTime(FilterBy))
                                {
                                    _condition = _condition + "[" + _col.DataPropertyName + "]" + " = #" + FilterBy + "# OR ";
                                }

                                break;

                            case "DECIMAL":

                                if (IsDecimal(FilterBy))
                                {
                                    _condition = _condition + "[" + _col.DataPropertyName + "]" + "= " + Convert.ToDecimal(FilterBy) + " OR ";
                                }

                                break;

                            case "INT":

                                if (IsInt(FilterBy))
                                {
                                    _condition = _condition + "[" + _col.DataPropertyName + "]" + "= " + Convert.ToInt32(FilterBy) + " OR ";
                                }

                                break;

                            case "STRING":
                                _condition = _condition + "[" + _col.DataPropertyName + "]" + "LIKE '%" + FilterBy + "%' OR ";
                                break;
                        }

                        //if (_col.ValueType == typeof(DateTime))
                        //{
                        //    if (IsDateTime(FilterBy))
                        //    {
                        //        _condition = _condition + "[" + _col.DataPropertyName + "]" + " = #" + FilterBy + "# OR ";
                        //    }
                        //}
                        //else if (_col.ValueType == typeof(decimal))
                        //{
                        //    if (IsDecimal(FilterBy))
                        //    {
                        //        _condition = _condition + "[" + _col.DataPropertyName + "]" + "= " + Convert.ToDecimal(FilterBy) + " OR ";
                        //    }
                        //}
                        //else if (_col.ValueType == typeof(int))
                        //{
                        //    if (IsInt(FilterBy))
                        //    {
                        //        _condition = _condition + "[" + _col.DataPropertyName + "]" + "= " + Convert.ToInt32(FilterBy) + " OR ";
                        //    }
                        //}
                        //else
                        //{
                        //    _condition = _condition + "[" + _col.DataPropertyName + "]" + "LIKE '%" + FilterBy + "%' OR ";
                        //}
                    }

                    //foreach(string _col in dgv.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText) && a.ValueType == typeof(string) && a.Visible == true).Select(a => a.DataPropertyName).ToList())
                    //{
                    //    //if (_col.ToUpper().Contains("DATE") || _col.ToUpper().Contains("AMOUNT") || _col.ToUpper().Contains("HANDLING"))
                    //    //{
                    //    //    //_condition = _condition + "[" + _col + "]" + " = " + FilterBy + "%' OR ";
                    //    //}
                    //    //else
                    //    //{

                    //    _condition = _condition + "[" + _col + "]" + "LIKE '%" + FilterBy + "%' OR ";
                    //    //}
                    //}

                    _condition = _condition.Remove(_condition.Length - 3);

                    //DataTable dt = new DataTable();
                    //dt = (dgv.DataSource as DataTable);

                    (dgv.DataSource as DataTable).DefaultView.RowFilter = _condition;
                }
                //}
            }
            catch (Exception e)
            {

            }
        }

        public void MultipleFilterDGV(DataGridView dgv, List<String> columns, List<String> condition)
        {
            if (dgv.DataSource != null)
            {
                if (columns == null || condition == null)
                {
                    (dgv.DataSource as DataTable).DefaultView.RowFilter = null;
                }
                else
                {
                    string _condition = string.Empty;
                    DataGridViewColumn _coltype;

                    foreach (string _col in columns)
                    {
                        _coltype = dgv.Columns.Cast<DataGridViewColumn>().Where(a => a.DataPropertyName == _col).FirstOrDefault();

                        if (_coltype != null)
                        {
                            if (_coltype.ValueType == typeof(DateTime))
                            {
                                if (IsDateTime(condition[columns.IndexOf(_col)]))
                                {
                                    _condition = _condition + "[" + _coltype.DataPropertyName + "]" + " = #" + condition[columns.IndexOf(_col)] + "# AND ";
                                }
                            }
                            else if (_coltype.ValueType == typeof(decimal))
                            {
                                if (IsDecimal(condition[columns.IndexOf(_col)]))
                                {
                                    _condition = _condition + "[" + _coltype.DataPropertyName + "]" + " = " + Convert.ToDecimal(condition[columns.IndexOf(_col)]) + " AND ";
                                }
                            }
                            else if (_coltype.ValueType == typeof(int))
                            {
                                if (IsInt(condition[columns.IndexOf(_col)]))
                                {
                                    _condition = _condition + "[" + _coltype.DataPropertyName + "]" + " = " + Convert.ToInt32(condition[columns.IndexOf(_col)]) + " AND ";
                                }
                            }
                            else
                            {
                                _condition = _condition + "[" + _coltype.DataPropertyName + "]" + "LIKE '%" + condition[columns.IndexOf(_col)] + "%' AND ";
                            }
                        }
                    }

                    _condition = _condition.Remove(_condition.Length - 4);
                    (dgv.DataSource as DataTable).DefaultView.RowFilter = String.Format(_condition);
                }
            }
        }

        public void FilterDataGridView(DataGridView dgv, String FilterBy, String ColumnToFilter)
        {
            if (dgv.DataSource != null)
            {
                if (String.IsNullOrWhiteSpace(FilterBy))
                {
                    (dgv.DataSource as DataTable).DefaultView.RowFilter = null;
                }
                else
                {
                    (dgv.DataSource as DataTable).DefaultView.RowFilter = String.Format("[{0}] LIKE '%{1}%'", ColumnToFilter, FilterBy);
                }
            }
        }

        public void DynamicFilterDgv_V2(ref DataGridView Dgv, string SearchString)
        {
            bool done = false;

            for (int row = 0; row < Dgv.Rows.Count; row++)
            {
                for (int col = 0; col < Dgv.Columns.Count; col++)
                {
                    if (Dgv.Rows[row].Cells[col].Value == null)
                    {
                        continue;
                    }
                    if (string.IsNullOrEmpty(Dgv.Rows[row].Cells[col].Value.ToString().ToUpper()))
                    {
                        continue;
                    }
                    if (Dgv.Rows[row].Cells[col].Value.ToString().ToUpper().Contains(SearchString.ToUpper()))
                    {
                        Dgv.CurrentCell = Dgv[col, row];
                        done = true;
                        break;
                    }
                }
                if (done)
                {
                    break;
                }
            }
        }

        //public void MultipleFilterDataGridView(DataGridView dgv, String FilterBy, String ColumnToFilter)
        //{
        //    if (dgv.DataSource != null)
        //    {
        //        if (String.IsNullOrWhiteSpace(FilterBy))
        //        {
        //            (dgv.DataSource as DataTable).DefaultView.RowFilter = null;
        //        }
        //        else
        //        {
        //            (dgv.DataSource as DataTable).DefaultView.RowFilter = String.Format("[{0}] LIKE '%{1}%'", ColumnToFilter, FilterBy);
        //        }

        //    }
        //}

        public void CheckItemOnDgv(ref DataGridView dgv, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == dgv.Columns[0].Index)
                {
                    DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];

                    switch (Convert.ToBoolean(rw.Cells[0].Value))
                    {
                        case true: rw.Cells[0].Value = false;
                            break;

                        case false: rw.Cells[0].Value = true;
                            break;
                    }
                }
            }

            dgv.RefreshEdit();
        }

        public void UnCheckItemOnDgv(ref DataGridView dgv, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == dgv.Columns[0].Index)
                {
                    DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];

                    //switch (Convert.ToBoolean(rw.Cells[0].Value))
                    //{
                    //    case true: rw.Cells[0].Value = false;
                    //        break;

                    //    case false: rw.Cells[0].Value = true;
                    //        break;
                    //}
                    rw.Cells[0].Value = false;
                }
            }

            dgv.RefreshEdit();
        }

        public void CheckDgv(MaterialCheckBox CheckBox, DataGridView dgv)
        {
            foreach (DataGridViewRow _row in dgv.Rows)
            {
                _row.Cells[0].Value = CheckBox.Checked;
            }
        }

        public void RemoveSelectedInDgv(ref DataGridView dgv)
        {
            for (int i = 0; i < dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true && a.IsNewRow == false).Count(); i++)
            {
                dgv.Rows.Remove(dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true && a.IsNewRow == false).FirstOrDefault());
                i--;
            }
        }

        public void AddNewRowOnDgv(ref DataGridView dgv, DataTable dtsource)
        {
            DataRow _newDtRow = dtsource.NewRow();
            dtsource.Rows.InsertAt(_newDtRow, dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Select(a => a.Index + 1).FirstOrDefault());
        }

        public int CountSelectedOnDgv(ref DataGridView dgv)
        {
            return dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count();
        }

        public Decimal DgvComputeTotal(ref DataGridView dgv, String ColumnToCompute)
        {
            return dgv.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false && a.Cells[ColumnToCompute].Value != null && !String.IsNullOrWhiteSpace(a.Cells[ColumnToCompute].Value.ToString())).Sum(a => Convert.ToDecimal(a.Cells[ColumnToCompute].Value.ToString()));
        }

        public void InvokeDgv(DataGridView dgv, DataTable dtSource)
        {
            switch (dgv.InvokeRequired)
            {
                case true: dgv.Invoke(new Action(() => dgv.DataSource = dtSource)); break;

                case false: dgv.DataSource = dtSource; break;
            }

            dgv.ClearSelection();
        }

        public void ConvertDGVToDatasource(ref DataGridView dgv)
        {
            DataTable dt = new DataTable();

            foreach (DataColumn item in dgv.Columns)
            {
                dt.Columns.Add(item);
            }

            foreach (DataRow item in dgv.Rows)
            {
                dt.Rows.Add(item);
            }

            dt = ((DataTable)(dgv.DataSource));

        }

        public void AddIndexOnDgv(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            //get the size of the string
            //Size textSize = TextRenderer.MeasureText(rowIdx, this.Font);
            //if header width lower then string width then resize
            //if (grid.RowHeadersWidth < textSize.Width + 40)
            //{
            //    grid.RowHeadersWidth = textSize.Width + 40;
            //}
            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, new Font("Century Gothic", 8, FontStyle.Regular), SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        public bool DgvHasChecked(DataGridView dgv)
        {
            bool HasChecked = false;

            int Checked = 0;

            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                if (Convert.ToBoolean(dgv.Rows[i].Cells[0].Value) == true)
                {
                    Checked++;
                    break;
                }
            }

            if (Checked > 0)
            {
                HasChecked = true;
            }

            return HasChecked;
        }

        public void FormatDataGridView(ref DataGridView dgView,
                                      bool HasCheckBox,
                                      bool HasHorizontalScrollBar,
                                      bool HasVerticalScrollBar,
                                      params int[] hiddenFields)
        {

            dgView.AutoGenerateColumns = true;
            dgView.RowHeadersVisible = false;

            //dgView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgView.AllowUserToResizeColumns = true;
            dgView.AllowUserToAddRows = false;
            dgView.AllowUserToDeleteRows = false;
            dgView.AllowUserToResizeRows = false;

            dgView.RowsDefaultCellStyle.BackColor = Color.White;
            dgView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
            dgView.CellBorderStyle = DataGridViewCellBorderStyle.None;
            //dgView.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            dgView.BackgroundColor = Color.White;
            dgView.GridColor = SystemColors.ControlDark;

            dgView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgView.MultiSelect = false;

            //dgView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;

            dgView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 192, 128);
            //dgView.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgView.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;

            if (HasHorizontalScrollBar == true && HasVerticalScrollBar == true)
            {
                dgView.ScrollBars = ScrollBars.Both;
            }
            else if (HasHorizontalScrollBar == true)
            {
                dgView.ScrollBars = ScrollBars.Horizontal;
            }
            else if (HasVerticalScrollBar == true)
            {
                dgView.ScrollBars = ScrollBars.Vertical;
            }

            //inserting checkbox
            if (HasCheckBox == true)
            {
                DataGridViewCheckBoxColumn ChkBox = new DataGridViewCheckBoxColumn();
                ChkBox.Name = "";
                ChkBox.FlatStyle = FlatStyle.Standard;
                ChkBox.Width = 14;
                ChkBox.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                if (dgView.Columns[0].HeaderText == ChkBox.Name)
                {
                    dgView.Columns.Remove(ChkBox.Name);
                }
                dgView.Columns.Insert(0, ChkBox);
            }
            int ctr;
            if (HasCheckBox == true)
            {
                ctr = 1;
            }
            else
            {
                ctr = 0;
            }

            //format fields
            for (int x = ctr; x <= dgView.Columns.Count - 1; x++)
            {
                string cellType = " ";
                if (dgView.Columns[x].ValueType != null)
                { cellType = dgView.Columns[x].ValueType.ToString(); }
                string name = string.Empty;

                if (dgView.Columns[x].HeaderText.ToUpper() == "ERROR")
                {
                    dgView.Columns[x].DefaultCellStyle.ForeColor = Color.Red;
                    dgView.Columns[x].DefaultCellStyle.SelectionForeColor = Color.Red;
                }

                if (cellType == "System.Decimal")
                {
                    dgView.Columns[x].DefaultCellStyle.Format = "n2";
                    dgView.Columns[x].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgView.Columns[x].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgView.Columns[x].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (cellType.Contains("System.Int"))
                {
                    dgView.Columns[x].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgView.Columns[x].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgView.Columns[x].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (cellType == "System.DateTime")
                {
                    //if (name == "DepositDateTime")
                    //{
                    // dgView.Columns[x].DefaultCellStyle.Format = "yyyy-MM-dd";
                    if (dgView.Columns[x].HeaderText.ToUpper() == "ENDORSEMENTDATE")
                    {
                        dgView.Columns[x].DefaultCellStyle.Format = "MM/dd/yyyy hh:mm tt";
                    }
                    else
                    {
                        dgView.Columns[x].DefaultCellStyle.Format = "MM/dd/yyyy";
                    }
                    //}
                    //dgView.Columns[x].DefaultCellStyle.Format = "d";
                }
            }

            //hide fields
            foreach (int idx in hiddenFields)
            {
                if (HasCheckBox != true)
                {
                    dgView.Columns[idx].Visible = false;
                }
                else
                {
                    dgView.Columns[idx + 1].Visible = false;
                }
            }

            //set read only fields
            if (HasCheckBox == true)
            {
                for (int x = 1; x <= dgView.Columns.Count - 1; x++)
                {
                    dgView.Columns[x].ReadOnly = true;

                }
            }
            else
            {
                for (int x = 0; x <= dgView.Columns.Count - 1; x++)
                {
                    dgView.Columns[x].ReadOnly = true;
                }
            }

            FormatColumnGrid(ref dgView);
        }

        public void FormatColumnGrid(ref DataGridViewX dgv)
        {
            DataTable dt;

            try
            {
                dt = ((DataTable)(dgv.DataSource));
            }
            catch (Exception)
            {

                dt = ((DataView)(dgv.DataSource)).ToTable();
            }

            foreach (DataGridViewColumn dgvc in dgv.Columns)
            {
                foreach (DataColumn dtc in dt.Columns)
                {
                    if (dgvc.Name == dtc.ColumnName)
                    {
                        dgvc.HeaderText = dtc.Caption;
                        break;
                    }
                }

            }

        }

        //public void FormatDataGridView(ref DataGridView dgView,
        //                               bool HasCheckBox,
        //                               bool HasHorizontalScrollBar,
        //                               bool HasVerticalScrollBar,
        //                               string[] hiddenFields)
        //{

        //    dgView.AutoGenerateColumns = true;
        //    dgView.RowHeadersVisible = false;

        //    dgView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        //    dgView.AllowUserToResizeColumns = false;
        //    dgView.AllowUserToAddRows = false;
        //    dgView.AllowUserToDeleteRows = false;
        //    dgView.AllowUserToResizeRows = false;

        //    dgView.RowsDefaultCellStyle.BackColor = Color.White;
        //    dgView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
        //    dgView.CellBorderStyle = DataGridViewCellBorderStyle.None;
        //    //dgView.CellBorderStyle = DataGridViewCellBorderStyle.Single;

        //    dgView.BackgroundColor = Color.White;
        //    dgView.GridColor = SystemColors.ControlDark;

        //    dgView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        //    dgView.MultiSelect = false;

        //    //dgView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;

        //    dgView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 192, 128);
        //    //dgView.EditMode = DataGridViewEditMode.EditProgrammatically;
        //    dgView.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

        //    if (HasHorizontalScrollBar == true && HasVerticalScrollBar == true)
        //    {
        //        dgView.ScrollBars = ScrollBars.Both;
        //    }
        //    else if (HasHorizontalScrollBar == true)
        //    {
        //        dgView.ScrollBars = ScrollBars.Horizontal;
        //    }
        //    else if (HasVerticalScrollBar == true)
        //    {
        //        dgView.ScrollBars = ScrollBars.Vertical;
        //    }

        //    //inserting checkbox
        //    if (HasCheckBox == true)
        //    {
        //        DataGridViewCheckBoxColumn ChkBox = new DataGridViewCheckBoxColumn();
        //        ChkBox.Name = "";
        //        ChkBox.FlatStyle = FlatStyle.Standard;

        //        if (dgView.Columns[0].HeaderText == ChkBox.Name)
        //        {
        //            dgView.Columns.Remove(ChkBox.Name);
        //        }
        //        dgView.Columns.Insert(0, ChkBox);
        //    }
        //    int ctr;
        //    if (HasCheckBox == true)
        //    {
        //        ctr = 1;
        //    }
        //    else
        //    {
        //        ctr = 0;
        //    }

        //    //format fields
        //    for (int x = ctr; x <= dgView.Columns.Count - 1; x++)
        //    {
        //        string name = dgView.Columns[x].HeaderText;
        //        string cellType = dgView.Columns[x].ValueType.ToString();
        //        if (cellType == "System.Decimal")
        //        {
        //            dgView.Columns[x].DefaultCellStyle.Format = "n2";
        //        }
        //        else if (cellType == "System.DateTime")
        //        {
        //            //if (name == "DepositDateTime")
        //            //{
        //            //dgView.Columns[x].DefaultCellStyle.Format = "yyyy-MM-dd";
        //            dgView.Columns[x].DefaultCellStyle.Format = "MM/dd/yyyy hh:mm:ss tt";
        //            //}
        //            //dgView.Columns[x].DefaultCellStyle.Format = "d";
        //        }
        //    }

        //    //hide fields
        //    foreach (string hide in hiddenFields)
        //    {
        //        foreach (DataGridViewColumn dc in dgView.Columns)
        //        {
        //            if (dc.Name.ToUpper() == hide.ToUpper())
        //            {
        //                dc.Visible = false;
        //            }
        //        }
        //    }

        //    //set read only fields
        //    if (HasCheckBox == true)
        //    {
        //        for (int x = 1; x <= dgView.Columns.Count - 1; x++)
        //        {
        //            dgView.Columns[x].ReadOnly = true;
        //        }
        //    }
        //    else
        //    {
        //        for (int x = 0; x <= dgView.Columns.Count - 1; x++)
        //        {
        //            dgView.Columns[x].ReadOnly = true;
        //        }
        //    }

        //    FormatColumnGrid(ref dgView);
        //}

        public void ReadDisplayNameByDgvDataSource(ref DataGridView dgv)
        {
            DataTable dt = new DataTable();
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                dt.Columns.Add(col.Name);
            }

            foreach (DataGridViewRow row in dgv.Rows)
            {
                DataRow dRow = dt.NewRow();
                foreach (DataGridViewCell cell in row.Cells)
                {
                    dRow[cell.ColumnIndex] = cell.Value;
                }
                dt.Rows.Add(dRow);
            }


        }

        public void FormatColumnGrid(ref DataGridView dgv)
        {
            DataTable dt = new DataTable();

            try
            {
                dt = ((DataTable)(dgv.DataSource));
            }
            catch (Exception)
            {

                //dt = ((DataView)(dgv.DataSource)).ToTable();
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    dt.Columns.Add(col.Name);
                }

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    DataRow dRow = dt.NewRow();
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        dRow[cell.ColumnIndex] = cell.Value;
                    }
                    dt.Rows.Add(dRow);
                }
            }

            foreach (DataGridViewColumn dgvc in dgv.Columns)
            {
                foreach (DataColumn dtc in dt.Columns)
                {
                    if (dgvc.Name == dtc.ColumnName)
                    {
                        dgvc.HeaderText = dtc.Caption;
                        break;
                    }
                    //else
                    //{
                    //    break;
                    //}
                }

            }

        }

        public void setDataGridColumnHidden(ref DataGridView dgv, string[] columnname)
        {
            //foreach (string col in columnname)
            //{
            //    dgv.Columns[col].Visible = false;
            //}

            foreach (DataGridViewColumn _col in dgv.Columns)
            {
                foreach (string _colname in columnname)
                {
                    if (_col.Name == _colname)
                    {
                        _col.Visible = false;
                    }
                }
            }
        }

        #endregion

        #region Combobox

        public void SetComboBoxDataSource(MetroFramework.Controls.MetroComboBox cbo,
                                         string valuemember,
                                         string displaymember,
                                         DataTable dt)
        {
            cbo.DataSource = dt;
            cbo.ValueMember = valuemember;
            cbo.DisplayMember = displaymember;
            cbo.SelectedIndex = -1;
        }

        public void SetCmbDataSource(ComboBox cmb, List<String> dtsource)
        {
            cmb.DataSource = dtsource;
            cmb.SelectedIndex = -1;
        }

        public void SetCmbDataSource(ComboBox cmb, String displaymember, String valuemember, DataTable dtsource)
        {
            cmb.DisplayMember = displaymember;
            cmb.ValueMember = valuemember;
            cmb.DataSource = dtsource;
            cmb.SelectedIndex = -1;
        }

        public void InvokeComboBox(ComboBox cmb, List<String> dtsource)
        {
            switch (cmb.InvokeRequired)
            {
                case true: cmb.Invoke(new Action(() => this.SetCmbDataSource(cmb, dtsource))); break;

                case false: this.SetCmbDataSource(cmb, dtsource); break;
            }
        }

        public void InvokeComboBox(ComboBox cmb, String displaymember, String valuemember, DataTable datasource)
        {
            switch (cmb.InvokeRequired)
            {
                case true: cmb.Invoke(new Action(() => this.SetCmbDataSource(cmb, displaymember, valuemember, datasource)));
                    break;

                case false: this.SetCmbDataSource(cmb, displaymember, valuemember, datasource);
                    break;
            }
        }

        public int DropDownWidth(MetroFramework.Controls.MetroComboBox myCombo)
        {
            if (myCombo.Items.Count <= 0)
            {
                return myCombo.Width;
            }

            int maxWidth = 0, temp = 0;
            foreach (var obj in myCombo.Items)
            {
                temp = TextRenderer.MeasureText(obj.ToString(), myCombo.Font).Width;
                if (temp > maxWidth)
                {
                    maxWidth = temp;
                }
            }
            return maxWidth;
        }

        #endregion

        #region Control

        public void EnableControl(bool isEnable, List<Control> _Controls)
        {
            foreach (Control _ctrl in _Controls)
            {
                if (_ctrl is Panel)
                {
                    foreach (Control _pnlCtrl in _ctrl.Controls)
                    {
                        _pnlCtrl.Enabled = isEnable;
                    }
                }
                else
                {
                    _ctrl.Enabled = isEnable;
                }
            }
        }

        public void ControlVisibility(bool isVisible, List<Control> _Controls)
        {
            foreach (Control _ctrl in _Controls)
            {
                _ctrl.Visible = isVisible;
            }
        }

        #endregion

        public enum State
        {
            Numeric = 1,
            Float = 2,
            Alphabet = 3,
            SpecialCharacters = 4,
            AlphaNumeric = 5,
            MixCharacters = 6,
            LockKey = 7,
            Date = 8
        }

        public static void updateConfigFile(string _companyCode)
        {
            StringBuilder Con = new StringBuilder();
            Con.Append("Server=" + ConfigurationManager.AppSettings.Get("Server") + ";");
            Con.Append("Database=" + _companyCode + ";");
            Con.Append("User Id=" + ConfigurationManager.AppSettings.Get("Id") + ";");
            Con.Append("Password=" + ConfigurationManager.AppSettings.Get("Password") + ";");
            Con.Append("Connection Timeout=" + ConfigurationManager.AppSettings.Get("Timeout")); ;


            XmlDocument XmlDoc = new XmlDocument();
            XmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            foreach (XmlElement xElement in XmlDoc.DocumentElement)
            {
                if (xElement.Name == "connectionStrings")
                {
                    foreach (XmlNode node in xElement.ChildNodes)
                    {
                        if (node.Attributes[0].Value.Equals("DBContext"))
                        {
                            //xElement.FirstChild.Attributes[1].Value = Con.ToString();
                            node.Attributes[1].Value = Con.ToString();
                            break;
                        }
                    }
                }
            }
            XmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            ConfigurationManager.RefreshSection("connectionStrings");
        }

        public static void ShowChildFrm(Form f)
        {
            if (Application.OpenForms[f.Name] != null)
            {
                for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                {
                    if (Application.OpenForms[i].Name != "frmLogIn" && Application.OpenForms[i].Name != "frmParent" && Application.OpenForms[i].Name != "frmDashboard")
                        Application.OpenForms[i].Close();
                }
                f.Show();
                return;
            }
            else
            {
                f.Show();
            }
        }

        public void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }

        public static string getPostFileNameDate()
        {
            return DateTime.Now.Month.ToString("#0") + DateTime.Now.Day.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString("#0") + DateTime.Now.Minute.ToString("#0") + DateTime.Now.Second.ToString("#0");
        }

        public DataTable ToDatable_ByListString(List<string> StringList, string Column)
        {
            DataTable DataTable = new DataTable();
            DataTable.Columns.Add(Column, typeof(string));
            foreach (string str in StringList)
            {
                DataRow row = DataTable.NewRow();
                row[Column] = str;
                DataTable.Rows.Add(row);
            }

            return DataTable;
        }

        public DataTable ToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection props =
            TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();

            for (int i = 0; i < props.Count; i++)
            {
                PropertyDescriptor prop = props[i];

                //table.Columns.Add(prop.Name, prop.PropertyType);

                DataColumn column;

                column = new DataColumn();

                column.ColumnName = prop.Name;

                //column.AllowDBNull = true;

                column.DataType = prop.PropertyType;

                column.Caption = prop.DisplayName;

                table.Columns.Add(column);

                //table.Columns.Add(prop.Name, prop.PropertyType); 
            }
            object[] values = new object[props.Count];
            if (data != null)
            {
                foreach (T item in data)
                {
                    for (int i = 0; i < values.Length; i++)
                    {
                        values[i] = props[i].GetValue(item);
                    }
                    table.Rows.Add(values);
                }
            }

            return table;
        }

        public void ShowTxtBoxClearButton(object sender, EventArgs e)
        {
            Control _control = (Control)sender;

            ((MetroFramework.Controls.MetroTextBox)_control).ShowClearButton = String.IsNullOrWhiteSpace(((MetroFramework.Controls.MetroTextBox)_control).Text) ? false : true;
        }

        public Boolean isValidDate(String value, String MsgHeader)
        {
            if (!String.IsNullOrWhiteSpace(value))
            {
                DateTime _dtval;
                if (!DateTime.TryParseExact(value, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _dtval) && !DateTime.TryParseExact(value, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _dtval))
                {
                    _MsgBox.NotifyInterface(MsgHeader, "Invalid date provided.\nPlease follow date format : MM/dd/yyyy or M/d/yyyy", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    return false;
                }
            }

            return true;
        }

        public void ValidateDecimalTxt(object sender, KeyPressEventArgs e)
        {
            Control _control = (Control)sender;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && ((MetroFramework.Controls.MetroTextBox)_control).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        public void AllowDigitsOnly(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public void txt_convertToDecimal_Leave(object sender, EventArgs e)
        {
            ((MetroFramework.Controls.MetroTextBox)sender).Text = ((MetroFramework.Controls.MetroTextBox)sender).Text == String.Empty ? "0.00" : Convert.ToDecimal(((MetroFramework.Controls.MetroTextBox)sender).Text).ToString("N");
        }

        public void TxtTextChangeDigitsOnly(MetroFramework.Controls.MetroTextBox Txt)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(Txt.Text, "  ^ [0-9]"))
            {
                Txt.Text = "";
            }
        }

        public bool LookUp_CheckTextBoxes(ref List<MetroFramework.Controls.MetroTextBox> Texts)
        {
            bool _ContentTrue = false;
            bool _ContentFalse = false;
            foreach (MetroFramework.Controls.MetroTextBox text in Texts)
            {
                if (string.IsNullOrWhiteSpace(text.Text))
                {
                    _ContentFalse = true;
                }
                else
                {
                    _ContentTrue = true;
                }
                if (_ContentFalse && _ContentTrue == true)
                {
                    return true;
                }
                else if (_ContentTrue == true)
                {
                    return true;
                }
            }
            return false;
        }

        public string FindEmpty(Control[,] Control, ref bool isEmpty) //Text before label
        {
            isEmpty = false;

            List<string> ListEmptyTxts = new List<string>();

            for (int i = 0; i < Control.GetLength(0); i++)
            {
                if (Control[i, 0] is MetroFramework.Controls.MetroTextBox || Control[i, 0] is MetroFramework.Controls.MetroComboBox)
                {
                    if (string.IsNullOrEmpty(Control[i, 0].Text.Trim()))
                    {
                        ListEmptyTxts.Add(Control[i, 1].Text);
                        isEmpty = true;
                    }
                }
                else if (Control[i, 0] is DataGridView)
                {
                    if (((DataGridView)Control[i, 0]).Rows.Count <= 0)
                    {
                        ListEmptyTxts.Add(Control[i, 1].Text);
                        isEmpty = true;
                    }
                }
                else if (Control[i, 0] is MetroFramework.Controls.MetroComboBox)
                {
                    if (((MetroFramework.Controls.MetroComboBox)Control[i, 0]).SelectedIndex == -1)
                    {
                        ListEmptyTxts.Add(Control[i, 1].Text);
                        isEmpty = true;
                    }
                }
            }

            var _ListOfEmpty = string.Join(", ", ListEmptyTxts.ToArray());
            var charsToRemove = new string[] { ":" };
            foreach (var c in charsToRemove)
            {
                _ListOfEmpty = _ListOfEmpty.Replace(c, string.Empty);
            }

            return _ListOfEmpty;
        }

        public void Clear(Control PanelID)
        {
            foreach (Control _ctrl in PanelID.Controls)
            {
                //if (_ctrl.Enabled == false)
                //{
                //    continue;
                //}
                if (_ctrl is MetroFramework.Controls.MetroTextBox)
                {
                    //if (!((MetroFramework.Controls.MetroTextBox)_ctrl).ReadOnly)
                    //{
                    //    ((MetroFramework.Controls.MetroTextBox)_ctrl).Text = String.Empty;
                    //}
                    ((MetroFramework.Controls.MetroTextBox)_ctrl).Text = String.Empty;
                }
                else if (_ctrl is MetroFramework.Controls.MetroDateTime)
                {
                    ((MetroFramework.Controls.MetroDateTime)_ctrl).Value = DateTime.Now;
                }
                else if (_ctrl is ComboBox)
                {
                    //if (((ComboBox)_ctrl).SelectedIndex == null)
                    //{
                    ((ComboBox)_ctrl).SelectedItem = null;
                    //}
                    //else
                    //{
                    //    ((ComboBox)_ctrl).SelectedIndex = 0;
                    //}
                }
                else if (_ctrl is MetroFramework.Controls.MetroComboBox)
                {
                    //if (((MetroFramework.Controls.MetroComboBox)_ctrl).SelectedIndex == null)
                    //{
                    ((MetroFramework.Controls.MetroComboBox)_ctrl).SelectedItem = null;
                    //}
                    //else
                    //{
                    //    ((MetroFramework.Controls.MetroComboBox)_ctrl).SelectedIndex = 0;
                    //}
                }
                else if (_ctrl is MetroFramework.Controls.MetroCheckBox)
                {
                    ((MetroFramework.Controls.MetroCheckBox)_ctrl).Checked = false;
                }
                else if (_ctrl is DataGridView)
                {
                    if (((DataGridView)_ctrl).DataSource != null)
                    {
                        ((DataGridView)_ctrl).DataSource = null;
                        ((DataGridView)_ctrl).Rows.Clear();
                        ((DataGridView)_ctrl).Columns.Clear();
                        ((DataGridView)_ctrl).Refresh();
                    }
                    else
                    {
                        ((DataGridView)_ctrl).Rows.Clear();
                    }
                }
                else if (_ctrl is MetroFramework.Controls.MetroPanel || _ctrl is Panel)
                {
                    Clear(_ctrl);
                }
            }
        }

        public static bool IsValidEntity(object entitymodel)
        {
            StringBuilder sb = new StringBuilder();
            bool isvalidentity = true;

            ValidationContext validationcontext = new ValidationContext(entitymodel, null, null);
            IList<ValidationResult> errors = new List<ValidationResult>();

            if (!Validator.TryValidateObject(entitymodel, validationcontext, errors, true))
            {
                isvalidentity = false;
                foreach (ValidationResult result in errors)
                {
                    sb.AppendLine(result.ErrorMessage);
                }
            }

            if (isvalidentity == false)
            {
                throw new Exception(sb.ToString());
            }
            else
            {
                return isvalidentity;
            }
        }

        public void LookUpEnter(ref object sender, ref object objLookUp)
        {
            if (sender.GetType() == typeof(MetroFramework.Controls.MetroComboBox))
            {
                ((MetroFramework.Controls.MetroComboBox)(sender)).BackColor = Color.LemonChiffon;
                objLookUp = ((MetroFramework.Controls.MetroComboBox)(sender)).Tag;
            }
            else if (sender.GetType() == typeof(MetroFramework.Controls.MetroTextBox))
            {
                //if (((TextBoxX)(sender)).ReadOnly == true || ((TextBoxX)(sender)).Enabled == false)
                if (((MetroFramework.Controls.MetroTextBox)(sender)).Enabled == false)
                {
                    return;
                }

                ((MetroFramework.Controls.MetroTextBox)(sender)).BackColor = Color.LemonChiffon;
                objLookUp = ((MetroFramework.Controls.MetroTextBox)(sender)).Tag;
            }

            else if (sender.GetType() == typeof(MetroFramework.Controls.MetroDateTime))
            {
                ((MetroFramework.Controls.MetroDateTime)(sender)).BackColor = Color.LemonChiffon;
                objLookUp = ((MetroFramework.Controls.MetroDateTime)(sender)).Tag;
            }
            else if (sender.GetType() == typeof(TextBox))
            {
                ((TextBox)(sender)).BackColor = Color.LemonChiffon;
                objLookUp = ((TextBox)(sender)).Tag;
            }
            else if (sender.GetType() == typeof(MetroFramework.Controls.MetroComboBox))
            {
                ((MetroFramework.Controls.MetroComboBox)(sender)).BackColor = Color.LemonChiffon;
                objLookUp = ((MetroFramework.Controls.MetroComboBox)(sender)).Tag;
            }
            else if (sender.GetType() == typeof(ComboBox))
            {
                ((ComboBox)(sender)).BackColor = Color.LemonChiffon;
                objLookUp = ((ComboBox)(sender)).Tag;
            }
        }

        public void LookUpLeave(ref object sender)
        {
            if (sender.GetType() == typeof(MetroFramework.Controls.MetroComboBox))
            {
                ((MetroFramework.Controls.MetroComboBox)(sender)).BackColor = Color.White;
            }
            else if (sender.GetType() == typeof(MetroFramework.Controls.MetroTextBox))
            {
                //if (((TextBoxX)(sender)).ReadOnly == true || ((TextBoxX)(sender)).Enabled == false)
                if (((MetroFramework.Controls.MetroTextBox)(sender)).Enabled == false)
                {
                    return;
                }
                ((MetroFramework.Controls.MetroTextBox)(sender)).BackColor = Color.White;
            }
            else if (sender.GetType() == typeof(MetroFramework.Controls.MetroDateTime))
            {
                ((MetroFramework.Controls.MetroTextBox)(sender)).BackColor = Color.White;
            }

            else if (sender.GetType() == typeof(TextBox))
            {
                ((TextBox)(sender)).BackColor = Color.White;
            }
        }

        public void ValidateKeyPress(ref KeyPressEventArgs e, State state, MetroFramework.Controls.MetroTextBox textboxname = null)
        {
            bool IsValid = false;
            int CharAscii;
            e.KeyChar = char.ToUpper(e.KeyChar);
            CharAscii = (int)e.KeyChar;

            if (CharAscii == 13) { SendKeys.Send("{Tab}"); }

            if (
                (e.KeyChar == (char)Keys.Back) ||
                (e.KeyChar == (char)Keys.Enter) ||
                (e.KeyChar == (char)Keys.Tab) ||
                (Control.ModifierKeys & Keys.Control) == Keys.Control && e.KeyChar == 1 || //ALL
                (Control.ModifierKeys & Keys.Control) == Keys.Control && e.KeyChar == 3 //COPY
               ) { return; }

            if ((Control.ModifierKeys & Keys.Control) == Keys.Control && e.KeyChar == 22) //PASTE
            {
                if (!this.ValidateTextValue(Clipboard.GetText(), state))
                {
                    e.Handled = true;
                }

                return;
            }

            switch (state)
            {
                case State.Numeric: if ((_strNumbers.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.Float:
                    if (textboxname != null)
                    {
                        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' ||
                            e.KeyChar == '.' && (textboxname as MetroFramework.Controls.MetroTextBox).Text.IndexOf('.') > -1) // only allow one decimal point
                        {
                            e.Handled = true;
                        }
                    }

                    if ((_strFloat.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.Alphabet: if ((_strAlphabet.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.SpecialCharacters: if ((_strSpecialChar.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.AlphaNumeric: if ((_strAlphaNumeric.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.MixCharacters: if ((_strMixChar.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.LockKey: IsValid = false;
                    break;

                case State.Date: if ((_strDate.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;
            }

            if (IsValid == false)
            {
                e.KeyChar = (char)Keys.Escape;
                Interaction.Beep();
                CharAscii = 0;
            }
        }
        //Windows TextBox
        public void ValidateKeyPress(ref KeyPressEventArgs e, State state, System.Windows.Forms.TextBox textboxname = null)
        {
            bool IsValid = false;
            int CharAscii;
            e.KeyChar = char.ToUpper(e.KeyChar);
            CharAscii = (int)e.KeyChar;

            if (CharAscii == 13) { SendKeys.Send("{Tab}"); }

            if (
                (e.KeyChar == (char)Keys.Back) ||
                (e.KeyChar == (char)Keys.Enter) ||
                (e.KeyChar == (char)Keys.Tab) ||
                (Control.ModifierKeys & Keys.Control) == Keys.Control && e.KeyChar == 1 || //ALL
                (Control.ModifierKeys & Keys.Control) == Keys.Control && e.KeyChar == 3 //COPY
               ) { return; }

            if ((Control.ModifierKeys & Keys.Control) == Keys.Control && e.KeyChar == 22) //PASTE
            {
                if (!this.ValidateTextValue(Clipboard.GetText(), state))
                {
                    e.Handled = true;
                }

                return;
            }

            switch (state)
            {
                case State.Numeric: if ((_strNumbers.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.Float:
                    if (textboxname != null)
                    {
                        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' ||
                            e.KeyChar == '.' && (textboxname as System.Windows.Forms.TextBox).Text.IndexOf('.') > -1) // only allow one decimal point
                        {
                            e.Handled = true;
                        }
                    }

                    if ((_strFloat.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.Alphabet: if ((_strAlphabet.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.SpecialCharacters: if ((_strSpecialChar.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.AlphaNumeric: if ((_strAlphaNumeric.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.MixCharacters: if ((_strMixChar.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;

                case State.LockKey: IsValid = false;
                    break;

                case State.Date: if ((_strDate.IndexOf(e.KeyChar.ToString()) >= 0)) { IsValid = true; }
                    break;
            }

            if (IsValid == false)
            {
                e.KeyChar = (char)Keys.Escape;
                Interaction.Beep();
                CharAscii = 0;
            }
        }

        private Boolean ValidateTextValue(String TextValue, State state)
        {
            DateTime _DateParsed;
            int _IntParsed;
            decimal _DecimalParsed;
            string _AllowedChar = "";

            if (!string.IsNullOrEmpty(TextValue))
            {
                switch (state)
                {
                    case State.Numeric: if (!int.TryParse(TextValue, out _IntParsed)) { return false; }
                        else { return true; }

                    case State.Float: if (!decimal.TryParse(TextValue, out _DecimalParsed)) { return false; }
                        else { return true; }

                    case State.Date: if (!DateTime.TryParseExact(TextValue, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _DateParsed) &&
                                         !DateTime.TryParseExact(TextValue, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _DateParsed)) { return false; }
                        else { return true; }

                    case State.Alphabet: _AllowedChar = _strAlphabet; break;
                    case State.AlphaNumeric: _AllowedChar = _strAlphaNumeric; break;
                    case State.SpecialCharacters: _AllowedChar = _strSpecialChar; break;
                    case State.MixCharacters: _AllowedChar = _strMixChar; break;

                    default: return false;
                }

                foreach (char c in TextValue)
                {
                    if (!_AllowedChar.Contains(c))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public void GetStartDateEndDate(ref MetroFramework.Controls.MetroDateTime StartDate, ref MetroFramework.Controls.MetroDateTime EndDate)
        {
            //StartDate.Value = DateTime.Now.AddMonths(-1);
            StartDate.Value = DateTime.Now;
            EndDate.Value = DateTime.Now;
        }

        public void SelectExcelFile(ref MetroFramework.Controls.MetroTextBox Txt)
        {
            try
            {
                //if (string.IsNullOrEmpty(Txt.Text))
                //{
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";//"Excel WorkBook 97-2003|*.xls|Excel WorkBook|*.xlsx"; // file types, that will be allowed to upload
                dialog.FilterIndex = 1;
                dialog.RestoreDirectory = true;
                dialog.Multiselect = false; // allow/deny user to upload more than one file at a time
                if (dialog.ShowDialog() == DialogResult.OK) // if user clicked OK
                {
                    if (dialog.FileName != "")
                    {
                        String path = dialog.FileName; // get name of file
                        using (StreamReader reader = new StreamReader(new FileStream(path, FileMode.Open), new UTF8Encoding())) // do anything you want, e.g. read it
                        {
                            Txt.Text = path;
                        }
                    }
                    else
                    {
                        _MsgBox.NotifyInterface("Notice", "Choose Excel sheet path..",
                        frmMessageBox.NotifyInterfaceType.Information,
                        frmMessageBox.NotifyInterfaceButton.OK);
                        //MetroMessageBox.Show(this, "", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    //string FileFormat = Txt.Text.Substring(Txt.Text.IndexOf(".") + 1);

                    //if (FileFormat.ToUpper().Trim() != "XLS" && FileFormat.ToUpper().Trim() != "XLSX")
                    //{
                    //    _MsgBox.NotifyInterface("Notice", "Please select excel file only with no character name.",
                    //    frmMessageBox.NotifyInterfaceType.Error,
                    //    frmMessageBox.NotifyInterfaceButton.OK);
                    //    //MetroMessageBox.Show(this, "", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //    Txt.Text = "";
                    //}
                }
                //}
                //}
                //else
                //{
                //    MetroMessageBox.Show(this, "", "Overall Amount is empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //}
            }
            catch (Exception ex)
            {
                _MsgBox.NotifyInterface("Error", ex.Message,
                frmMessageBox.NotifyInterfaceType.Error,
                frmMessageBox.NotifyInterfaceButton.OK);
                //MetroMessageBox.Show(this, ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        public void Validate_Text(object sender)
        {
            TextBox tb = sender as TextBox;
            if (tb != null)
            {
                int i;
                if (int.TryParse(tb.Text, out i))
                {
                    if (i >= 1 && i <= 360)
                        return;
                }
            }
            _MsgBox.NotifyInterface("Invalid Input", "Months should be less than 360.",
              frmMessageBox.NotifyInterfaceType.Error,
              frmMessageBox.NotifyInterfaceButton.OK);
            //e.Cancel = true;
        }

        public bool Check_ThreeMaxChar_Search(string _SearchString)
        {
            if (string.IsNullOrEmpty(_SearchString))
            {
                _MsgBox.NotifyInterface("Invalid Input", "Characters must be greater than 3.",
             frmMessageBox.NotifyInterfaceType.Error,
             frmMessageBox.NotifyInterfaceButton.OK);
                //objLookUp = null;
                return false;
            }
            else if (_SearchString.Length <= 2)
            {
                _MsgBox.NotifyInterface("Invalid Input", "Characters must be greater than 3.",
             frmMessageBox.NotifyInterfaceType.Error,
             frmMessageBox.NotifyInterfaceButton.OK);
                //objLookUp = null;
                return false;
            }
            else
            {
                return true;
            }
        }

        public void Download_Template_Loader(string[] FIlenames, string ServerTemplatePath_Source,
            string TemplatePath_Destination, bool OpenDIrectory)
        {
            //string path = "C:\\MyFolde";
            //foreach (string item in FIlenames)
            //{
            //foreach (string dirFile in Directory.GetDirectories(ServerTemplatePath_Source))
            //{
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                string[] filenames = Directory.GetFiles(ServerTemplatePath_Source, "*.*", SearchOption.AllDirectories).Select(Path.GetFullPath).ToArray();

                foreach (string fileName in filenames)
                {
                    // fileName  is the file name
                    if (FIlenames.Any(fileName.ToUpper().Contains))
                    {
                        if (File.Exists(TemplatePath_Destination + Path.GetFileName(fileName)))
                        {
                            File.Delete(TemplatePath_Destination + Path.GetFileName(fileName));
                        }
                        //File.Copy(fileName, TemplatePath_Destination + Path.GetFileName(fileName));
                    }
                }
                foreach (string fileName in filenames)
                {
                    // fileName  is the file name
                    if (FIlenames.Any(Path.GetFileNameWithoutExtension(fileName.ToUpper()).Contains))
                    {
                        //if (File.Exists(TemplatePath_Destination + Path.GetFileName(fileName)))
                        //{
                        File.Copy(fileName, TemplatePath_Destination + Path.GetFileName(fileName));
                        //}

                    }
                }
                //}
                switch (OpenDIrectory)
                {
                    case true:
                        System.Diagnostics.Process.Start(TemplatePath_Destination);
                        break;
                }
            }
            catch (Exception e)
            {
                _MsgBox.NotifyInterface("Error", e.Message,
                                frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
            //} 
            Cursor.Current = Cursors.Default;
        }

        public string RemoveNonNumeric(string s)
        {
            string ReturnString = string.Empty;
            s = string.Concat(s.Where(c => char.IsNumber(c) || c == '.') ?? "");
            int CountDecimalPoint = 0;
            CountDecimalPoint = s.Where(c => c == '.').Count();
            if (CountDecimalPoint >= 2)
            {
                int _DecimalPoint = 0;
                foreach (char item in s)
                {
                    if (item == '.')
                    {
                        _DecimalPoint = _DecimalPoint + 1;
                    }
                    if (_DecimalPoint >= 2)
                    {
                        break;
                    }
                    ReturnString += item;
                }
                s = ReturnString;
            }
            if (string.IsNullOrWhiteSpace(s) || string.IsNullOrEmpty(s) || s == ".")
            {
                s = "0";
            }
            return s;
        }

        public string GetStringUntilOrEmpty(string text, string stopAt)
        {
            if (!String.IsNullOrWhiteSpace(text))
            {
                int charLocation = text.IndexOf(stopAt, StringComparison.Ordinal);

                if (charLocation > 0)
                {
                    return text.Substring(0, charLocation);
                }
            }

            return String.Empty;
        }

        public void FitColumnsInGrid(ref DataGridView grd)
        {
            //grd.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //grd.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //grd.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Now that DataGridView has calculated it's Widths; we can now store each column Width values.
            //for (int i = 0; i <= grd.Columns.Count - 1; i++)
            //{
            //     Store Auto Sized Widths:
            //    grd.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //    int colw = grd.Columns[i].Width;

            //     Remove AutoSizing:
            //    grd.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            //     Set Width to calculated AutoSize value:
            //    grd.Columns[i].Width = colw;
            //}
            //grd.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.Fill);
            if (grd.Rows.Count > 0)
            {
                grd.AutoResizeColumns();
                //grd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                //grd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        public string Replace_SpecialChar(string _Sentence)
        {
            //if (string.IsNullOrEmpty(_Sentence))
            //{
            //    return string.Empty;
            //}

            string _ReturnString = string.Empty;

            foreach (char item in _Sentence)
            {
                switch (item)
                {
                    case 'ñ':
                        _ReturnString += 'n';
                        break;
                    case 'Ñ':
                        _ReturnString += 'N';
                        break;
                    case '&':
                        _ReturnString += "And";
                        break;
                    case '\n':
                        _ReturnString += " ";
                        break;
                    default:
                        _ReturnString += item;
                        break;
                    //case 'ñ':
                    //    _ReturnString += 'n';
                    //    break;
                    //case 'Ñ':
                    //    _ReturnString += 'N';
                    //    break;
                    //default:
                    //    _ReturnString += item;
                    //    break;
                }
            }

            return _ReturnString;
        }

        public void Remove_SelecAllInDgv(ref DataGridView dgv, string CheckBoxName)
        {
            if (string.IsNullOrEmpty(CheckBoxName))
            {
                dgv.Controls.Remove(dgv.Controls.Cast<Control>().
                Where(a => a is MaterialCheckBox).FirstOrDefault());
            }
            else
            {
                dgv.Controls.Remove(dgv.Controls.Cast<Control>().
                Where(a => a is MaterialCheckBox && a.Name.ToUpper() == CheckBoxName.ToUpper()).FirstOrDefault());
            }
        }

        public string GetUniqueFileName_Excel(string FileName)
        {
            int Count = 0;
            string Orig_FileName = FileName;
            while (File.Exists(FileName + ".xls"))
            {
                Count = Count + 1;
                FileName = Orig_FileName + " - " + Count;
            }
            FileName = FileName + ".xls";

            return FileName;
        }

        public void ShowMsgBox_WithBatchNo(string BatchNo)
        {
            if (_MsgBox.NotifyInterface("Payments Saved! Created batch is " + BatchNo, "Do you want to copy it to clipboard?", frmMessageBox.NotifyInterfaceType.Question,
                frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                try
                {
                    Clipboard.SetText(BatchNo);
                }
                catch (Exception ex)
                {

                }
            }
        }


        public List<char> GetInvalidFileNameCharList()
        {
            return new[] { '"', '\\', '/', '*', '<', '>', '?', '|', ':' }.ToList();
        }

        public void CheckDateTime()
        {
            CultureInfo ci = CultureInfo.CurrentCulture;
            DateTimeFormatInfo dtfi = ci.DateTimeFormat;
            string[] SystemDateTimePatterns = new string[250];
            int i = 0;
            foreach (string name in dtfi.GetAllDateTimePatterns('d'))
            {
                SystemDateTimePatterns[i] = name;
                i++;
            }

            string[] myDateTimeFormat = { "MM/dd/yyyy", "M/d/yyyy" };
            if (myDateTimeFormat[0].Equals(SystemDateTimePatterns[0]) || myDateTimeFormat[1].Equals(SystemDateTimePatterns[0]))
            {
                //Console.WriteLine("Your System DateTime Format " + SystemDateTimePatterns[0] + " is OK");
            }
            else
            {
                _MsgBox.NotifyInterface("Computer Date/Time Format", " Please contact Administrator. " + "\n" + "The System will automatically exit.",
                frmMessageBox.NotifyInterfaceType.Error,
                frmMessageBox.NotifyInterfaceButton.OK);
                Application.Exit();
            }
        }
    }
}
