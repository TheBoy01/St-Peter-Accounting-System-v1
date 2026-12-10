using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Configuration;

namespace SPASLauncher
{
    public partial class SPASv1Launcher : Form
    {
        //private String _Source = ConfigurationManager.AppSettings.Get("SystemBin");
        //private String _TemplateSource = ConfigurationManager.AppSettings.Get("Template");
        private String _Source = @"\\192.168.5.25\sis$\SPASv1\System_Bin\";
        private String _TemplateSource = @"\\192.168.5.25\sis$\SPASv1\Template\";
        private String _Destination = @"C:\SPASv1\System\";
        private String _Template = @"C:\SPASv1\System\Template\";
        private FileInfo[] _ServerFiles;
        private DirectoryInfo _ServerPath;
        //private String _ReportSource = @"\\192.168.5.25\sis$\SPASv1\Report";
        //private String _ReportDestination = @"C:\SPASv1\System\Reports";
        //private String _ReportDestination = @"C:\SPAS_WORKING_COPY\SPASv1\Reports";

        public SPASv1Launcher()
        {
            InitializeComponent();

            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
        }

        private void CreateFolder(String FilePath)
        {
            if (!Directory.Exists(FilePath))
            {
                Directory.CreateDirectory(FilePath);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (Process.GetProcessesByName("SPASv1").Count() == 1)
            {
                Process.GetProcessesByName("SPASv1").FirstOrDefault().Kill();
            }

            this.CreateFolder(_Destination);

            _ServerPath = new DirectoryInfo(_Source);
            var _extension = new string[] { "*.dll" };
            _ServerFiles = _extension.SelectMany(ext => this._ServerPath.GetFiles(ext, SearchOption.AllDirectories)).OrderBy(p => p.LastWriteTime).ToArray();
            int _percent = 0;

            foreach (FileInfo file in _ServerFiles)
            {
                File.Copy(file.FullName, _Destination + file.Name, true);
                _percent += 1;
                backgroundWorker1.ReportProgress(((_percent * 80) / _ServerFiles.Length));
            }

            File.Copy(_Source + "SPASv1.exe", _Destination + "SPASv1.exe", true);
            File.Copy(_Source + "SPASv1.exe.config", _Destination + "SPASv1.exe.config", true);

            backgroundWorker1.ReportProgress(90);

            //File.Copy(_Source + "SPASv1.DbManager.dll", _Destination + "SPASv1.DbManager.dll", true);
            //File.Copy(_Source + "SPASv1.Domain.dll", _Destination + "SPASv1.Domain.dll", true);
            //File.Copy(_Source + "SPASv1.Presentation.dll", _Destination + "SPASv1.Presentation.dll", true);
            //File.Copy(_Source + "SPASv1.Service.dll", _Destination + "SPASv1.Service.dll", true);
            //File.Copy(_Source + "SPASv1.Repository.dll", _Destination + "SPASv1.Repository.dll", true);

            //backgroundWorker1.ReportProgress(50);

            //File.Copy(_Source + "SPASv1.exe", _Destination + "SPASv1.exe", true);
            //File.Copy(_Source + "SPASv1.exe.config", _Destination + "SPASv1.exe.config", true);

            //backgroundWorker1.ReportProgress(70);

            //File.Copy(_Source + "MaterialSkin.dll", _Destination + "MaterialSkin.dll", true);
            //File.Copy(_Source + "MetroFramework.Design.dll", _Destination + "MetroFramework.Design.dll", true);
            ////File.Copy(_Source + "MetroFramework.Fonts.dll", _Destination + "MetroFramework.Fonts.dll", true);
            //File.Copy(_Source + "MetroFramework.dll", _Destination + "MetroFramework.dll", true);
            //File.Copy(_Source + "transitions.dll", _Destination + "transitions.dll", true);
            //File.Copy(_Source + "ZipForge.dll", _Destination + "ZipForge.dll", true);

            //File.Copy(_Source + "ClosedXML.dll", _Destination + "ClosedXML.dll", true);
            //File.Copy(_Source + "DocumentFormat.OpenXml.dll", _Destination + "DocumentFormat.OpenXml.dll", true);
            //File.Copy(_Source + "ExcelNumberFormat.dll", _Destination + "ExcelNumberFormat.dll", true);

            //backgroundWorker1.ReportProgress(90);

            this.CreateFolder(_Template);

            File.Copy(_TemplateSource + @"Print template.xls", _Template + "Print template.xls", true);
            File.Copy(_TemplateSource + @"SOA template.xls", _Template + "SOA template.xls", true);
            File.Copy(_TemplateSource + @"Trial Balance Template.xls", _Template + "Trial Balance Template.xls", true);
            File.Copy(_TemplateSource + @"AdvancesReport_Template.xls", _Template + "AdvancesReport_Template.xls", true);

            //if (!Directory.Exists(_ReportDestination))
            //{
            //    Directory.CreateDirectory(_ReportDestination);
            //}

            //string[] filenames = Directory.GetFiles(_ReportSource, "*.*", SearchOption.AllDirectories).Select(Path.GetFullPath).ToArray();

            //foreach (string fileName in filenames)
            //{
            //    // fileName  is the file name

            //    if (File.Exists(_ReportDestination + @"\" + Path.GetFileName(fileName)))
            //    {
            //        File.Delete(_ReportDestination + @"\" + Path.GetFileName(fileName));
            //    }
            //    File.Copy(fileName, _ReportDestination + @"\" + Path.GetFileName(fileName));
            //}

            backgroundWorker1.ReportProgress(100);
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Process.Start(_Destination + @"\SPASv1.exe");
            Application.Exit();
        }
    }
}
