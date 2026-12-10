namespace SPASv1.Forms.ActionFrm
{
    partial class frmPopPaymentInfo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPopPaymentInfo));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.lblTotalRowCount = new System.Windows.Forms.Label();
            this.lblTotalDebit = new System.Windows.Forms.Label();
            this.lblTotalCredit = new System.Windows.Forms.Label();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtStatus = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel10 = new MetroFramework.Controls.MetroLabel();
            this.txtCheckName = new MetroFramework.Controls.MetroTextBox();
            this.txtRemarks = new MetroFramework.Controls.MetroTextBox();
            this.txtCheckNo = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.txtAmount = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel7 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel8 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel9 = new MetroFramework.Controls.MetroLabel();
            this.txtPaymentNo = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.txtPaymentDate = new MetroFramework.Controls.MetroDateTime();
            this.txtVendorName = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.txtTypeOfPayment = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlPaymentHdr = new System.Windows.Forms.Panel();
            this.pnlDebitCredit = new System.Windows.Forms.Panel();
            this.dgv_PaymentDetails = new System.Windows.Forms.DataGridView();
            this.Account = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Div = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dept = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Debit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Credit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotal.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.pnlPaymentHdr.SuspendLayout();
            this.pnlDebitCredit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_PaymentDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // BGWorker
            // 
            this.BGWorker.WorkerReportsProgress = true;
            this.BGWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_DoWork);
            this.BGWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_ProgressChanged);
            this.BGWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_RunWorkerCompleted);
            // 
            // pnlTotal
            // 
            this.pnlTotal.Controls.Add(this.lblTotalRowCount);
            this.pnlTotal.Controls.Add(this.lblTotalDebit);
            this.pnlTotal.Controls.Add(this.lblTotalCredit);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotal.Location = new System.Drawing.Point(0, 436);
            this.pnlTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(899, 29);
            this.pnlTotal.TabIndex = 0;
            // 
            // lblTotalRowCount
            // 
            this.lblTotalRowCount.BackColor = System.Drawing.Color.White;
            this.lblTotalRowCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRowCount.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRowCount.Location = new System.Drawing.Point(0, 0);
            this.lblTotalRowCount.Name = "lblTotalRowCount";
            this.lblTotalRowCount.Size = new System.Drawing.Size(640, 29);
            this.lblTotalRowCount.TabIndex = 131;
            this.lblTotalRowCount.Text = "0";
            this.lblTotalRowCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalDebit
            // 
            this.lblTotalDebit.BackColor = System.Drawing.Color.White;
            this.lblTotalDebit.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTotalDebit.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDebit.Location = new System.Drawing.Point(640, 0);
            this.lblTotalDebit.Name = "lblTotalDebit";
            this.lblTotalDebit.Size = new System.Drawing.Size(172, 29);
            this.lblTotalDebit.TabIndex = 129;
            this.lblTotalDebit.Text = "0.00";
            this.lblTotalDebit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalCredit
            // 
            this.lblTotalCredit.BackColor = System.Drawing.Color.White;
            this.lblTotalCredit.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTotalCredit.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCredit.Location = new System.Drawing.Point(812, 0);
            this.lblTotalCredit.Name = "lblTotalCredit";
            this.lblTotalCredit.Size = new System.Drawing.Size(87, 29);
            this.lblTotalCredit.TabIndex = 130;
            this.lblTotalCredit.Text = "0.00";
            this.lblTotalCredit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnbk1
            // 
            this.btnbk1.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(785, 0);
            this.btnbk1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnbk1.Name = "btnbk1";
            this.btnbk1.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btnbk1.NoFocusImage")));
            this.btnbk1.Size = new System.Drawing.Size(114, 55);
            this.btnbk1.TabIndex = 5;
            this.btnbk1.Text = "Back";
            this.btnbk1.UseCustomBackColor = true;
            this.btnbk1.UseSelectable = true;
            this.btnbk1.Click += new System.EventHandler(this.btnbk1_Click);
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Controls.Add(this.btnbk1);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 14;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(899, 55);
            this.HeaderPanel.TabIndex = 372;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 14;
            // 
            // metroLabel1
            // 
            this.metroLabel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.metroLabel1.Location = new System.Drawing.Point(0, 0);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(296, 55);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "Payment Full Information";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.MainPanel);
            this.pnlMain.Controls.Add(this.HeaderPanel);
            this.pnlMain.Controls.Add(this.pnlTotal);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(6, 6);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(899, 465);
            this.pnlMain.TabIndex = 377;
            // 
            // MainPanel
            // 
            this.MainPanel.Controls.Add(this.pnlDebitCredit);
            this.MainPanel.Controls.Add(this.pnlPaymentHdr);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 55);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(899, 381);
            this.MainPanel.TabIndex = 373;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.OrangeRed;
            this.label3.Location = new System.Drawing.Point(3, 192);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(122, 30);
            this.label3.TabIndex = 922;
            this.label3.Text = "Payment Details";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtStatus
            // 
            this.txtStatus.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtStatus.CustomButton.Image = null;
            this.txtStatus.CustomButton.Location = new System.Drawing.Point(212, 2);
            this.txtStatus.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtStatus.CustomButton.Name = "";
            this.txtStatus.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtStatus.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtStatus.CustomButton.TabIndex = 1;
            this.txtStatus.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtStatus.CustomButton.UseSelectable = true;
            this.txtStatus.CustomButton.Visible = false;
            this.txtStatus.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtStatus.Lines = new string[0];
            this.txtStatus.Location = new System.Drawing.Point(551, 12);
            this.txtStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtStatus.MaxLength = 32767;
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.PasswordChar = '\0';
            this.txtStatus.ReadOnly = true;
            this.txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtStatus.SelectedText = "";
            this.txtStatus.SelectionLength = 0;
            this.txtStatus.SelectionStart = 0;
            this.txtStatus.ShortcutsEnabled = true;
            this.txtStatus.Size = new System.Drawing.Size(238, 28);
            this.txtStatus.TabIndex = 920;
            this.txtStatus.UseCustomBackColor = true;
            this.txtStatus.UseSelectable = true;
            this.txtStatus.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtStatus.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel10
            // 
            this.metroLabel10.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel10.Location = new System.Drawing.Point(438, 12);
            this.metroLabel10.Name = "metroLabel10";
            this.metroLabel10.Size = new System.Drawing.Size(114, 28);
            this.metroLabel10.TabIndex = 919;
            this.metroLabel10.Text = "Status:";
            this.metroLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel10.UseCustomBackColor = true;
            this.metroLabel10.UseCustomForeColor = true;
            // 
            // txtCheckName
            // 
            this.txtCheckName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtCheckName.CustomButton.Image = null;
            this.txtCheckName.CustomButton.Location = new System.Drawing.Point(212, 2);
            this.txtCheckName.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCheckName.CustomButton.Name = "";
            this.txtCheckName.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtCheckName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtCheckName.CustomButton.TabIndex = 1;
            this.txtCheckName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtCheckName.CustomButton.UseSelectable = true;
            this.txtCheckName.CustomButton.Visible = false;
            this.txtCheckName.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtCheckName.Lines = new string[0];
            this.txtCheckName.Location = new System.Drawing.Point(551, 66);
            this.txtCheckName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCheckName.MaxLength = 32767;
            this.txtCheckName.Name = "txtCheckName";
            this.txtCheckName.PasswordChar = '\0';
            this.txtCheckName.ReadOnly = true;
            this.txtCheckName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCheckName.SelectedText = "";
            this.txtCheckName.SelectionLength = 0;
            this.txtCheckName.SelectionStart = 0;
            this.txtCheckName.ShortcutsEnabled = true;
            this.txtCheckName.Size = new System.Drawing.Size(238, 28);
            this.txtCheckName.TabIndex = 918;
            this.txtCheckName.UseCustomBackColor = true;
            this.txtCheckName.UseSelectable = true;
            this.txtCheckName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtCheckName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtRemarks.CustomButton.Image = null;
            this.txtRemarks.CustomButton.Location = new System.Drawing.Point(219, 2);
            this.txtRemarks.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRemarks.CustomButton.Name = "";
            this.txtRemarks.CustomButton.Size = new System.Drawing.Size(45, 45);
            this.txtRemarks.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtRemarks.CustomButton.TabIndex = 1;
            this.txtRemarks.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtRemarks.CustomButton.UseSelectable = true;
            this.txtRemarks.CustomButton.Visible = false;
            this.txtRemarks.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtRemarks.Lines = new string[0];
            this.txtRemarks.Location = new System.Drawing.Point(126, 120);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRemarks.MaxLength = 32767;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.PasswordChar = '\0';
            this.txtRemarks.ReadOnly = true;
            this.txtRemarks.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRemarks.SelectedText = "";
            this.txtRemarks.SelectionLength = 0;
            this.txtRemarks.SelectionStart = 0;
            this.txtRemarks.ShortcutsEnabled = true;
            this.txtRemarks.Size = new System.Drawing.Size(267, 50);
            this.txtRemarks.TabIndex = 917;
            this.txtRemarks.UseCustomBackColor = true;
            this.txtRemarks.UseSelectable = true;
            this.txtRemarks.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtRemarks.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtCheckNo
            // 
            this.txtCheckNo.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtCheckNo.CustomButton.Image = null;
            this.txtCheckNo.CustomButton.Location = new System.Drawing.Point(212, 2);
            this.txtCheckNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCheckNo.CustomButton.Name = "";
            this.txtCheckNo.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtCheckNo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtCheckNo.CustomButton.TabIndex = 1;
            this.txtCheckNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtCheckNo.CustomButton.UseSelectable = true;
            this.txtCheckNo.CustomButton.Visible = false;
            this.txtCheckNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtCheckNo.Lines = new string[0];
            this.txtCheckNo.Location = new System.Drawing.Point(551, 39);
            this.txtCheckNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCheckNo.MaxLength = 32767;
            this.txtCheckNo.Name = "txtCheckNo";
            this.txtCheckNo.PasswordChar = '\0';
            this.txtCheckNo.ReadOnly = true;
            this.txtCheckNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCheckNo.SelectedText = "";
            this.txtCheckNo.SelectionLength = 0;
            this.txtCheckNo.SelectionStart = 0;
            this.txtCheckNo.ShortcutsEnabled = true;
            this.txtCheckNo.Size = new System.Drawing.Size(238, 28);
            this.txtCheckNo.TabIndex = 910;
            this.txtCheckNo.UseCustomBackColor = true;
            this.txtCheckNo.UseSelectable = true;
            this.txtCheckNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtCheckNo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel6
            // 
            this.metroLabel6.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel6.Location = new System.Drawing.Point(438, 39);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(114, 28);
            this.metroLabel6.TabIndex = 909;
            this.metroLabel6.Text = "Check No.:";
            this.metroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel6.UseCustomBackColor = true;
            this.metroLabel6.UseCustomForeColor = true;
            // 
            // txtAmount
            // 
            this.txtAmount.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtAmount.CustomButton.Image = null;
            this.txtAmount.CustomButton.Location = new System.Drawing.Point(212, 2);
            this.txtAmount.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAmount.CustomButton.Name = "";
            this.txtAmount.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtAmount.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtAmount.CustomButton.TabIndex = 1;
            this.txtAmount.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtAmount.CustomButton.UseSelectable = true;
            this.txtAmount.CustomButton.Visible = false;
            this.txtAmount.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtAmount.Lines = new string[0];
            this.txtAmount.Location = new System.Drawing.Point(551, 93);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAmount.MaxLength = 32767;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.PasswordChar = '\0';
            this.txtAmount.ReadOnly = true;
            this.txtAmount.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAmount.SelectedText = "";
            this.txtAmount.SelectionLength = 0;
            this.txtAmount.SelectionStart = 0;
            this.txtAmount.ShortcutsEnabled = true;
            this.txtAmount.Size = new System.Drawing.Size(238, 28);
            this.txtAmount.TabIndex = 916;
            this.txtAmount.UseCustomBackColor = true;
            this.txtAmount.UseSelectable = true;
            this.txtAmount.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAmount.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel7
            // 
            this.metroLabel7.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel7.Location = new System.Drawing.Point(438, 93);
            this.metroLabel7.Name = "metroLabel7";
            this.metroLabel7.Size = new System.Drawing.Size(114, 28);
            this.metroLabel7.TabIndex = 915;
            this.metroLabel7.Text = "Amount:";
            this.metroLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel7.UseCustomBackColor = true;
            this.metroLabel7.UseCustomForeColor = true;
            // 
            // metroLabel8
            // 
            this.metroLabel8.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel8.Location = new System.Drawing.Point(13, 120);
            this.metroLabel8.Name = "metroLabel8";
            this.metroLabel8.Size = new System.Drawing.Size(114, 50);
            this.metroLabel8.TabIndex = 913;
            this.metroLabel8.Text = "Remarks:";
            this.metroLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel8.UseCustomBackColor = true;
            this.metroLabel8.UseCustomForeColor = true;
            // 
            // metroLabel9
            // 
            this.metroLabel9.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel9.Location = new System.Drawing.Point(438, 66);
            this.metroLabel9.Name = "metroLabel9";
            this.metroLabel9.Size = new System.Drawing.Size(114, 28);
            this.metroLabel9.TabIndex = 912;
            this.metroLabel9.Text = "Check Name:";
            this.metroLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel9.UseCustomBackColor = true;
            this.metroLabel9.UseCustomForeColor = true;
            // 
            // txtPaymentNo
            // 
            this.txtPaymentNo.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtPaymentNo.CustomButton.Image = null;
            this.txtPaymentNo.CustomButton.Location = new System.Drawing.Point(241, 2);
            this.txtPaymentNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPaymentNo.CustomButton.Name = "";
            this.txtPaymentNo.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtPaymentNo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPaymentNo.CustomButton.TabIndex = 1;
            this.txtPaymentNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPaymentNo.CustomButton.UseSelectable = true;
            this.txtPaymentNo.CustomButton.Visible = false;
            this.txtPaymentNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtPaymentNo.Lines = new string[0];
            this.txtPaymentNo.Location = new System.Drawing.Point(126, 12);
            this.txtPaymentNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPaymentNo.MaxLength = 32767;
            this.txtPaymentNo.Name = "txtPaymentNo";
            this.txtPaymentNo.PasswordChar = '\0';
            this.txtPaymentNo.ReadOnly = true;
            this.txtPaymentNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPaymentNo.SelectedText = "";
            this.txtPaymentNo.SelectionLength = 0;
            this.txtPaymentNo.SelectionStart = 0;
            this.txtPaymentNo.ShortcutsEnabled = true;
            this.txtPaymentNo.Size = new System.Drawing.Size(267, 28);
            this.txtPaymentNo.TabIndex = 902;
            this.txtPaymentNo.UseCustomBackColor = true;
            this.txtPaymentNo.UseSelectable = true;
            this.txtPaymentNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPaymentNo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(13, 12);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(114, 28);
            this.metroLabel2.TabIndex = 901;
            this.metroLabel2.Text = "Payment No.:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // txtPaymentDate
            // 
            this.txtPaymentDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.txtPaymentDate.Enabled = false;
            this.txtPaymentDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.txtPaymentDate.Location = new System.Drawing.Point(126, 38);
            this.txtPaymentDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPaymentDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.txtPaymentDate.Name = "txtPaymentDate";
            this.txtPaymentDate.Size = new System.Drawing.Size(267, 29);
            this.txtPaymentDate.TabIndex = 903;
            this.txtPaymentDate.UseCustomBackColor = true;
            // 
            // txtVendorName
            // 
            this.txtVendorName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtVendorName.CustomButton.Image = null;
            this.txtVendorName.CustomButton.Location = new System.Drawing.Point(241, 2);
            this.txtVendorName.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtVendorName.CustomButton.Name = "";
            this.txtVendorName.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtVendorName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtVendorName.CustomButton.TabIndex = 1;
            this.txtVendorName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtVendorName.CustomButton.UseSelectable = true;
            this.txtVendorName.CustomButton.Visible = false;
            this.txtVendorName.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtVendorName.Lines = new string[0];
            this.txtVendorName.Location = new System.Drawing.Point(126, 93);
            this.txtVendorName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtVendorName.MaxLength = 32767;
            this.txtVendorName.Name = "txtVendorName";
            this.txtVendorName.PasswordChar = '\0';
            this.txtVendorName.ReadOnly = true;
            this.txtVendorName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtVendorName.SelectedText = "";
            this.txtVendorName.SelectionLength = 0;
            this.txtVendorName.SelectionStart = 0;
            this.txtVendorName.ShortcutsEnabled = true;
            this.txtVendorName.Size = new System.Drawing.Size(267, 28);
            this.txtVendorName.TabIndex = 908;
            this.txtVendorName.UseCustomBackColor = true;
            this.txtVendorName.UseSelectable = true;
            this.txtVendorName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtVendorName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel5
            // 
            this.metroLabel5.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel5.Location = new System.Drawing.Point(13, 93);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(114, 28);
            this.metroLabel5.TabIndex = 907;
            this.metroLabel5.Text = "Vendor Name:";
            this.metroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel5.UseCustomBackColor = true;
            this.metroLabel5.UseCustomForeColor = true;
            // 
            // txtTypeOfPayment
            // 
            this.txtTypeOfPayment.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.txtTypeOfPayment.CustomButton.Image = null;
            this.txtTypeOfPayment.CustomButton.Location = new System.Drawing.Point(241, 2);
            this.txtTypeOfPayment.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTypeOfPayment.CustomButton.Name = "";
            this.txtTypeOfPayment.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtTypeOfPayment.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtTypeOfPayment.CustomButton.TabIndex = 1;
            this.txtTypeOfPayment.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtTypeOfPayment.CustomButton.UseSelectable = true;
            this.txtTypeOfPayment.CustomButton.Visible = false;
            this.txtTypeOfPayment.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtTypeOfPayment.Lines = new string[0];
            this.txtTypeOfPayment.Location = new System.Drawing.Point(126, 66);
            this.txtTypeOfPayment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTypeOfPayment.MaxLength = 32767;
            this.txtTypeOfPayment.Name = "txtTypeOfPayment";
            this.txtTypeOfPayment.PasswordChar = '\0';
            this.txtTypeOfPayment.ReadOnly = true;
            this.txtTypeOfPayment.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTypeOfPayment.SelectedText = "";
            this.txtTypeOfPayment.SelectionLength = 0;
            this.txtTypeOfPayment.SelectionStart = 0;
            this.txtTypeOfPayment.ShortcutsEnabled = true;
            this.txtTypeOfPayment.Size = new System.Drawing.Size(267, 28);
            this.txtTypeOfPayment.TabIndex = 906;
            this.txtTypeOfPayment.UseCustomBackColor = true;
            this.txtTypeOfPayment.UseSelectable = true;
            this.txtTypeOfPayment.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtTypeOfPayment.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel4
            // 
            this.metroLabel4.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel4.Location = new System.Drawing.Point(13, 66);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(114, 28);
            this.metroLabel4.TabIndex = 905;
            this.metroLabel4.Text = "Type of Payment:";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(13, 39);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(114, 28);
            this.metroLabel3.TabIndex = 904;
            this.metroLabel3.Text = "Payment Date:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(6, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(899, 6);
            this.pnlTop.TabIndex = 373;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(6, 471);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(899, 6);
            this.pnlBottom.TabIndex = 375;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(905, 0);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(6, 477);
            this.pnlRight.TabIndex = 376;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(6, 477);
            this.pnlLeft.TabIndex = 374;
            // 
            // pnlPaymentHdr
            // 
            this.pnlPaymentHdr.Controls.Add(this.metroLabel2);
            this.pnlPaymentHdr.Controls.Add(this.label3);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel3);
            this.pnlPaymentHdr.Controls.Add(this.txtStatus);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel4);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel10);
            this.pnlPaymentHdr.Controls.Add(this.txtTypeOfPayment);
            this.pnlPaymentHdr.Controls.Add(this.txtCheckName);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel5);
            this.pnlPaymentHdr.Controls.Add(this.txtRemarks);
            this.pnlPaymentHdr.Controls.Add(this.txtVendorName);
            this.pnlPaymentHdr.Controls.Add(this.txtCheckNo);
            this.pnlPaymentHdr.Controls.Add(this.txtPaymentDate);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel6);
            this.pnlPaymentHdr.Controls.Add(this.txtPaymentNo);
            this.pnlPaymentHdr.Controls.Add(this.txtAmount);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel9);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel7);
            this.pnlPaymentHdr.Controls.Add(this.metroLabel8);
            this.pnlPaymentHdr.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPaymentHdr.Location = new System.Drawing.Point(0, 0);
            this.pnlPaymentHdr.Name = "pnlPaymentHdr";
            this.pnlPaymentHdr.Size = new System.Drawing.Size(899, 222);
            this.pnlPaymentHdr.TabIndex = 923;
            // 
            // pnlDebitCredit
            // 
            this.pnlDebitCredit.Controls.Add(this.dgv_PaymentDetails);
            this.pnlDebitCredit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDebitCredit.Location = new System.Drawing.Point(0, 222);
            this.pnlDebitCredit.Name = "pnlDebitCredit";
            this.pnlDebitCredit.Size = new System.Drawing.Size(899, 159);
            this.pnlDebitCredit.TabIndex = 924;
            // 
            // dgv_PaymentDetails
            // 
            this.dgv_PaymentDetails.AllowUserToAddRows = false;
            this.dgv_PaymentDetails.AllowUserToDeleteRows = false;
            this.dgv_PaymentDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_PaymentDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_PaymentDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_PaymentDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgv_PaymentDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_PaymentDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_PaymentDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_PaymentDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_PaymentDetails.ColumnHeadersHeight = 30;
            this.dgv_PaymentDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_PaymentDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Account,
            this.Description,
            this.Ter,
            this.Div,
            this.Dept,
            this.Debit,
            this.Credit});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_PaymentDetails.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgv_PaymentDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_PaymentDetails.EnableHeadersVisualStyles = false;
            this.dgv_PaymentDetails.Location = new System.Drawing.Point(0, 0);
            this.dgv_PaymentDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_PaymentDetails.Name = "dgv_PaymentDetails";
            this.dgv_PaymentDetails.ReadOnly = true;
            this.dgv_PaymentDetails.RowHeadersVisible = false;
            this.dgv_PaymentDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_PaymentDetails.Size = new System.Drawing.Size(899, 159);
            this.dgv_PaymentDetails.TabIndex = 320;
            this.dgv_PaymentDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgv_PaymentDetails_RowsAdded);
            // 
            // Account
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Account.DefaultCellStyle = dataGridViewCellStyle3;
            this.Account.FillWeight = 2.87906F;
            this.Account.HeaderText = "Account";
            this.Account.Name = "Account";
            this.Account.ReadOnly = true;
            this.Account.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Description
            // 
            this.Description.FillWeight = 5.56099F;
            this.Description.HeaderText = "Description";
            this.Description.Name = "Description";
            this.Description.ReadOnly = true;
            // 
            // Ter
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Ter.DefaultCellStyle = dataGridViewCellStyle4;
            this.Ter.FillWeight = 1.791936F;
            this.Ter.HeaderText = "Territory";
            this.Ter.Name = "Ter";
            this.Ter.ReadOnly = true;
            // 
            // Div
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Div.DefaultCellStyle = dataGridViewCellStyle5;
            this.Div.FillWeight = 1.791936F;
            this.Div.HeaderText = "Division";
            this.Div.Name = "Div";
            this.Div.ReadOnly = true;
            // 
            // Dept
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Dept.DefaultCellStyle = dataGridViewCellStyle6;
            this.Dept.FillWeight = 8.801282F;
            this.Dept.HeaderText = "Department";
            this.Dept.Name = "Dept";
            this.Dept.ReadOnly = true;
            this.Dept.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Debit
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Debit.DefaultCellStyle = dataGridViewCellStyle7;
            this.Debit.FillWeight = 1.791936F;
            this.Debit.HeaderText = "Debit";
            this.Debit.Name = "Debit";
            this.Debit.ReadOnly = true;
            // 
            // Credit
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Credit.DefaultCellStyle = dataGridViewCellStyle8;
            this.Credit.FillWeight = 1.791936F;
            this.Credit.HeaderText = "Credit";
            this.Credit.Name = "Credit";
            this.Credit.ReadOnly = true;
            // 
            // frmPopPaymentInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(911, 477);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmPopPaymentInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment Info";
            this.Load += new System.EventHandler(this.frmPopPaymentInfo_Load);
            this.pnlTotal.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.MainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.pnlPaymentHdr.ResumeLayout(false);
            this.pnlDebitCredit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_PaymentDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.ComponentModel.BackgroundWorker BGWorker;
        private System.Windows.Forms.Panel pnlTotal;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Panel pnlTop;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlLeft;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroTextBox txtPaymentNo;
        private MetroFramework.Controls.MetroDateTime txtPaymentDate;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private MetroFramework.Controls.MetroTextBox txtTypeOfPayment;
        private MetroFramework.Controls.MetroTextBox txtStatus;
        private MetroFramework.Controls.MetroLabel metroLabel10;
        private MetroFramework.Controls.MetroTextBox txtCheckName;
        private MetroFramework.Controls.MetroTextBox txtRemarks;
        private MetroFramework.Controls.MetroTextBox txtCheckNo;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private MetroFramework.Controls.MetroTextBox txtAmount;
        private MetroFramework.Controls.MetroLabel metroLabel7;
        private MetroFramework.Controls.MetroLabel metroLabel8;
        private MetroFramework.Controls.MetroLabel metroLabel9;
        private MetroFramework.Controls.MetroTextBox txtVendorName;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalRowCount;
        private System.Windows.Forms.Label lblTotalDebit;
        private System.Windows.Forms.Label lblTotalCredit;
        private System.Windows.Forms.Panel pnlDebitCredit;
        private System.Windows.Forms.DataGridView dgv_PaymentDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ter;
        private System.Windows.Forms.DataGridViewTextBoxColumn Div;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dept;
        private System.Windows.Forms.DataGridViewTextBoxColumn Debit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Credit;
        private System.Windows.Forms.Panel pnlPaymentHdr;

    }
}