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
using System.IO;
using SPASv1.Domain.Models;
using SPASv1.Components;
using SPASv1.Utilities;
using SPASv1.Domain.Model;
using System.Xml;
using System.Configuration;

namespace SPASv1.Forms
{
    public partial class frmCompany : Form, ICompanyView
    {
        private bool isSuccess;
        private IList<Domain.Models.RefCompany> _RefCompanyList;
        private LogInPresenter _LogInPresenter;
        private Domain.Models.TblPerson _tblPerson;
        public frmCompany()
        {
            InitializeComponent();
        }

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (e.Success == false)
            {
                MyMessageBox.ShowMessage(e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MyMessageBox.ShowMessage(e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            isSuccess = e.Success;
        }

        public IList<Domain.Models.RefCompany> RefCompanyList
        {
            get
            {
                return _RefCompanyList;
            }
            set
            {
                _RefCompanyList = value;
            }
        }

        private void frmCompany_Load(object sender, EventArgs e)
        {
            _LogInPresenter = new LogInPresenter(this);
            _LogInPresenter.readRefCompanyList();

            this.displayList(_RefCompanyList);
            //AutoCompleteStringCollection sourceName = new AutoCompleteStringCollection();

            //foreach (string name in RefCompanyList.Select(a => a.CompanyName).ToList())
            //{
            //    sourceName.Add(name);
            //}
            //textBoxX1.AutoCompleteCustomSource = sourceName;
        }

        private void displayList(IList<RefCompany> RefCompanyList)
        {
            DirectoryInfo dir = new DirectoryInfo(@"C:\SIS\SPASv1\logo\");
            foreach (FileInfo file in dir.GetFiles())
            {
                try
                {
                    this.imageList1.Images.Add(file.Name,Image.FromFile(file.FullName));
                }
                catch
                {
                    //Console.WriteLine("This is not an image file");
                }
            }
            this.listComp.View = View.SmallIcon;
            this.imageList1.ImageSize = new Size(64, 64);
            this.listComp.SmallImageList = this.imageList1;
            //or
            //this.listView1.View = View.SmallIcon;
            //this.listView1.SmallImageList = this.imageList1;

            foreach (RefCompany _ref in RefCompanyList)
            {
                ListViewItem item = new ListViewItem(_ref.CompanyName);
                item.ImageKey = _ref.CompanyCode + ".png";
                this.listComp.Items.Add(item);
            }
        }

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {
            listComp.Items.Clear(); 
            this.displayList(_RefCompanyList.Where(a=> a.CompanyName.ToUpper().Contains(textBoxX1.Text.ToUpper())).ToList());
        }

        private void listComp_ItemActivate(object sender, EventArgs e)
        {
            if (MyMessageBox.ShowMessage("Connect to "+ listComp.SelectedItems[0].Text+"?","Confirm Connection",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                string _companyCode = _RefCompanyList.Where(a=> a.CompanyName == listComp.SelectedItems[0].Text).Select(a=> a.CompanyCode).SingleOrDefault();
                Utility.updateConfigFile(_companyCode);
                _LogInPresenter.readTblPersonList();


                frmDashboard f = new frmDashboard();
                f.MdiParent = this.MdiParent;
                this.Hide();
                Utility.ShowChildFrm(f);
            }
        }

        public TblPerson TblPerson
        {
            set { _tblPerson = value; }
        }
    }
}
