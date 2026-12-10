namespace SPASv1.Forms.AP
{
    partial class pnlPaymentMaintenance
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlPaymentMaintenance));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.miniToolStrip = new System.Windows.Forms.ToolStrip();
            this.BGWorker_LookUp = new System.ComponentModel.BackgroundWorker();
            this.BGWorker_Posting = new System.ComponentModel.BackgroundWorker();
            this.BGWorker_Upload = new System.ComponentModel.BackgroundWorker();
            this.pnlPaymentMainPanel = new MetroFramework.Controls.MetroPanel();
            this.PaymentMaintenance_BodyTab = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_CheckUpdate = new System.Windows.Forms.TabPage();
            this.panel24 = new System.Windows.Forms.Panel();
            this.panel30 = new System.Windows.Forms.Panel();
            this.panel31 = new System.Windows.Forms.Panel();
            this.ICR_pnlCheckUploadedTotal = new System.Windows.Forms.Panel();
            this.ICR_lblFailedChecksTotal = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ICR_lblSuccessChecksTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ICR_lblUploadedChecksTotal = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.ICR_dgvCheckResult = new System.Windows.Forms.DataGridView();
            this.ICR_lblUpdatingCheckResult = new System.Windows.Forms.Label();
            this.panel42 = new System.Windows.Forms.Panel();
            this.panel43 = new System.Windows.Forms.Panel();
            this.ICR_txtUploadExcel = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel42 = new MetroFramework.Controls.MetroLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.ICR_cmbUploadType = new System.Windows.Forms.ComboBox();
            this.metroLabel12 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel11 = new MetroFramework.Controls.MetroLabel();
            this.panel44 = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.panel45 = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.ICR_btnRefResh = new System.Windows.Forms.ToolStripButton();
            this.ICR_btnDlLoader = new System.Windows.Forms.ToolStripDropDownButton();
            this.tsmenu_DlTemplate = new System.Windows.Forms.ToolStripMenuItem();
            this.tab_posting = new System.Windows.Forms.TabPage();
            this.PostingPanel = new System.Windows.Forms.Panel();
            this.Posting_dgv_PaymentPosting = new System.Windows.Forms.DataGridView();
            this.panel21 = new System.Windows.Forms.Panel();
            this.Posting_lblTotalAmount = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel22 = new System.Windows.Forms.Panel();
            this.Posting_lblTotalSelectedRows = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.Posting_pnlSearchByFOP = new System.Windows.Forms.Panel();
            this.Posting_cmbTOP = new MetroFramework.Controls.MetroComboBox();
            this.metroLabel34 = new MetroFramework.Controls.MetroLabel();
            this.Posting_pnlSearchByDate = new System.Windows.Forms.Panel();
            this.Posting_SearchPostedPayment = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Posting_dtpEndDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel23 = new MetroFramework.Controls.MetroLabel();
            this.Posting_dtpStartDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel27 = new MetroFramework.Controls.MetroLabel();
            this.Posting_pnlPostingLabel = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.pnl_PostingTools = new System.Windows.Forms.Panel();
            this.PostingPaymentMenu = new System.Windows.Forms.ToolStrip();
            this.Posting_btnPost = new System.Windows.Forms.ToolStripButton();
            this.Posting_btn_Refresh = new System.Windows.Forms.ToolStripButton();
            this.tabCreditAdvice = new System.Windows.Forms.TabPage();
            this.SendAdvise_dgvPaymentList = new System.Windows.Forms.DataGridView();
            this.SendAdvise_ColChk = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.SendAdvise_ColBatchNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColPaymentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColVendorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColCheckNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColDeptCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SendAdvise_ColContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Territory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.SendAdvise_lblTotal = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SendAdvise_lblListInfo = new MetroFramework.Controls.MetroLink();
            this.SendAdvise_pnlSearchAPVNo = new System.Windows.Forms.Panel();
            this.SendAdvise_cmbTerritory = new System.Windows.Forms.ComboBox();
            this.metroLabel9 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel10 = new MetroFramework.Controls.MetroLabel();
            this.SendAdvise_txtSearchInGrid = new MetroFramework.Controls.MetroTextBox();
            this.SendAdvise_pnlBatchList = new System.Windows.Forms.Panel();
            this.SendAdvise__btnSearchBatch = new System.Windows.Forms.Button();
            this.SendAdvise_cmbBatchTo = new System.Windows.Forms.ComboBox();
            this.metroLabel7 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel8 = new MetroFramework.Controls.MetroLabel();
            this.SendAdvise_cmbBatchFrom = new System.Windows.Forms.ComboBox();
            this.metroLabel49 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.SendAdvise_pnlParameter = new System.Windows.Forms.Panel();
            this.SendAdvise_cmbAdviseType = new System.Windows.Forms.ComboBox();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.SendAdvise_cmbTOP = new System.Windows.Forms.ComboBox();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.SendAdvise_dtpEndDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.SendAdvise_dtpStartDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel16 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel33 = new MetroFramework.Controls.MetroLabel();
            this.metroLink2 = new MetroFramework.Controls.MetroLink();
            this.TransmittalMenu = new System.Windows.Forms.ToolStrip();
            this.SendAdvise_btnLookUp = new System.Windows.Forms.ToolStripButton();
            this.SendAdvise_btnRefresh = new System.Windows.Forms.ToolStripButton();
            this.SendAdvise_btnSendRequest = new System.Windows.Forms.ToolStripButton();
            this.pnl_TabHeader = new System.Windows.Forms.Panel();
            this.TabControl_Header = new MaterialSkin.Controls.MaterialTabSelector();
            this.RightSidePanel = new MetroFramework.Controls.MetroPanel();
            this.LeftSidePanel = new MetroFramework.Controls.MetroPanel();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.pnlSeperator = new MetroFramework.Controls.MetroPanel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pnlPaymentMainPanel.SuspendLayout();
            this.PaymentMaintenance_BodyTab.SuspendLayout();
            this.tab_CheckUpdate.SuspendLayout();
            this.panel24.SuspendLayout();
            this.panel30.SuspendLayout();
            this.panel31.SuspendLayout();
            this.ICR_pnlCheckUploadedTotal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ICR_dgvCheckResult)).BeginInit();
            this.panel42.SuspendLayout();
            this.panel43.SuspendLayout();
            this.panel44.SuspendLayout();
            this.panel45.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.tab_posting.SuspendLayout();
            this.PostingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Posting_dgv_PaymentPosting)).BeginInit();
            this.panel21.SuspendLayout();
            this.panel22.SuspendLayout();
            this.Posting_pnlSearchByFOP.SuspendLayout();
            this.Posting_pnlSearchByDate.SuspendLayout();
            this.Posting_pnlPostingLabel.SuspendLayout();
            this.pnl_PostingTools.SuspendLayout();
            this.PostingPaymentMenu.SuspendLayout();
            this.tabCreditAdvice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SendAdvise_dgvPaymentList)).BeginInit();
            this.panel2.SuspendLayout();
            this.SendAdvise_pnlSearchAPVNo.SuspendLayout();
            this.SendAdvise_pnlBatchList.SuspendLayout();
            this.SendAdvise_pnlParameter.SuspendLayout();
            this.TransmittalMenu.SuspendLayout();
            this.pnl_TabHeader.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // miniToolStrip
            // 
            this.miniToolStrip.AutoSize = false;
            this.miniToolStrip.CanOverflow = false;
            this.miniToolStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.miniToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.miniToolStrip.Location = new System.Drawing.Point(46, 10);
            this.miniToolStrip.Name = "miniToolStrip";
            this.miniToolStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.miniToolStrip.Size = new System.Drawing.Size(833, 39);
            this.miniToolStrip.TabIndex = 298;
            // 
            // BGWorker_LookUp
            // 
            this.BGWorker_LookUp.WorkerReportsProgress = true;
            this.BGWorker_LookUp.WorkerSupportsCancellation = true;
            this.BGWorker_LookUp.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_LookUp_DoWork);
            this.BGWorker_LookUp.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_LookUp_ProgressChanged);
            this.BGWorker_LookUp.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_LookUp_RunWorkerCompleted);
            // 
            // BGWorker_Posting
            // 
            this.BGWorker_Posting.WorkerReportsProgress = true;
            this.BGWorker_Posting.WorkerSupportsCancellation = true;
            this.BGWorker_Posting.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_Posting_DoWork);
            this.BGWorker_Posting.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_Posting_ProgressChanged);
            this.BGWorker_Posting.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_Posting_RunWorkerCompleted);
            // 
            // BGWorker_Upload
            // 
            this.BGWorker_Upload.WorkerReportsProgress = true;
            this.BGWorker_Upload.WorkerSupportsCancellation = true;
            this.BGWorker_Upload.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_Upload_DoWork);
            this.BGWorker_Upload.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_Upload_ProgressChanged);
            this.BGWorker_Upload.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_Upload_RunWorkerCompleted);
            // 
            // pnlPaymentMainPanel
            // 
            this.pnlPaymentMainPanel.Controls.Add(this.PaymentMaintenance_BodyTab);
            this.pnlPaymentMainPanel.Controls.Add(this.pnl_TabHeader);
            this.pnlPaymentMainPanel.Controls.Add(this.RightSidePanel);
            this.pnlPaymentMainPanel.Controls.Add(this.LeftSidePanel);
            this.pnlPaymentMainPanel.Controls.Add(this.HeaderPanel);
            this.pnlPaymentMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPaymentMainPanel.HorizontalScrollbarBarColor = true;
            this.pnlPaymentMainPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlPaymentMainPanel.HorizontalScrollbarSize = 15;
            this.pnlPaymentMainPanel.Location = new System.Drawing.Point(0, 0);
            this.pnlPaymentMainPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnlPaymentMainPanel.Name = "pnlPaymentMainPanel";
            this.pnlPaymentMainPanel.Size = new System.Drawing.Size(1550, 818);
            this.pnlPaymentMainPanel.TabIndex = 1;
            this.pnlPaymentMainPanel.VerticalScrollbarBarColor = true;
            this.pnlPaymentMainPanel.VerticalScrollbarHighlightOnWheel = false;
            this.pnlPaymentMainPanel.VerticalScrollbarSize = 14;
            // 
            // PaymentMaintenance_BodyTab
            // 
            this.PaymentMaintenance_BodyTab.Controls.Add(this.tab_CheckUpdate);
            this.PaymentMaintenance_BodyTab.Controls.Add(this.tab_posting);
            this.PaymentMaintenance_BodyTab.Controls.Add(this.tabCreditAdvice);
            this.PaymentMaintenance_BodyTab.Depth = 0;
            this.PaymentMaintenance_BodyTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PaymentMaintenance_BodyTab.Location = new System.Drawing.Point(48, 122);
            this.PaymentMaintenance_BodyTab.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.PaymentMaintenance_BodyTab.MouseState = MaterialSkin.MouseState.HOVER;
            this.PaymentMaintenance_BodyTab.Name = "PaymentMaintenance_BodyTab";
            this.PaymentMaintenance_BodyTab.SelectedIndex = 0;
            this.PaymentMaintenance_BodyTab.Size = new System.Drawing.Size(1454, 696);
            this.PaymentMaintenance_BodyTab.TabIndex = 138;
            this.PaymentMaintenance_BodyTab.SelectedIndexChanged += new System.EventHandler(this.PaymentMaintenance_BodyTab_SelectedIndexChanged);
            // 
            // tab_CheckUpdate
            // 
            this.tab_CheckUpdate.Controls.Add(this.panel24);
            this.tab_CheckUpdate.Location = new System.Drawing.Point(4, 25);
            this.tab_CheckUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_CheckUpdate.Name = "tab_CheckUpdate";
            this.tab_CheckUpdate.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_CheckUpdate.Size = new System.Drawing.Size(1446, 667);
            this.tab_CheckUpdate.TabIndex = 13;
            this.tab_CheckUpdate.Text = "Uploading";
            this.tab_CheckUpdate.UseVisualStyleBackColor = true;
            // 
            // panel24
            // 
            this.panel24.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel24.Controls.Add(this.panel30);
            this.panel24.Controls.Add(this.panel44);
            this.panel24.Controls.Add(this.panel45);
            this.panel24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel24.Location = new System.Drawing.Point(3, 4);
            this.panel24.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel24.Name = "panel24";
            this.panel24.Size = new System.Drawing.Size(1440, 659);
            this.panel24.TabIndex = 246;
            // 
            // panel30
            // 
            this.panel30.Controls.Add(this.panel31);
            this.panel30.Controls.Add(this.panel42);
            this.panel30.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel30.Location = new System.Drawing.Point(0, 69);
            this.panel30.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel30.Name = "panel30";
            this.panel30.Size = new System.Drawing.Size(1440, 590);
            this.panel30.TabIndex = 245;
            // 
            // panel31
            // 
            this.panel31.Controls.Add(this.ICR_pnlCheckUploadedTotal);
            this.panel31.Controls.Add(this.ICR_dgvCheckResult);
            this.panel31.Controls.Add(this.ICR_lblUpdatingCheckResult);
            this.panel31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel31.Location = new System.Drawing.Point(0, 34);
            this.panel31.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel31.Name = "panel31";
            this.panel31.Size = new System.Drawing.Size(1440, 556);
            this.panel31.TabIndex = 60099;
            // 
            // ICR_pnlCheckUploadedTotal
            // 
            this.ICR_pnlCheckUploadedTotal.Controls.Add(this.ICR_lblFailedChecksTotal);
            this.ICR_pnlCheckUploadedTotal.Controls.Add(this.label5);
            this.ICR_pnlCheckUploadedTotal.Controls.Add(this.ICR_lblSuccessChecksTotal);
            this.ICR_pnlCheckUploadedTotal.Controls.Add(this.label1);
            this.ICR_pnlCheckUploadedTotal.Controls.Add(this.ICR_lblUploadedChecksTotal);
            this.ICR_pnlCheckUploadedTotal.Controls.Add(this.label12);
            this.ICR_pnlCheckUploadedTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ICR_pnlCheckUploadedTotal.Location = new System.Drawing.Point(0, 538);
            this.ICR_pnlCheckUploadedTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ICR_pnlCheckUploadedTotal.Name = "ICR_pnlCheckUploadedTotal";
            this.ICR_pnlCheckUploadedTotal.Size = new System.Drawing.Size(1440, 18);
            this.ICR_pnlCheckUploadedTotal.TabIndex = 258;
            this.ICR_pnlCheckUploadedTotal.Visible = false;
            // 
            // ICR_lblFailedChecksTotal
            // 
            this.ICR_lblFailedChecksTotal.BackColor = System.Drawing.Color.White;
            this.ICR_lblFailedChecksTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.ICR_lblFailedChecksTotal.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ICR_lblFailedChecksTotal.Location = new System.Drawing.Point(630, 0);
            this.ICR_lblFailedChecksTotal.Name = "ICR_lblFailedChecksTotal";
            this.ICR_lblFailedChecksTotal.Size = new System.Drawing.Size(108, 18);
            this.ICR_lblFailedChecksTotal.TabIndex = 267;
            this.ICR_lblFailedChecksTotal.Text = "0";
            this.ICR_lblFailedChecksTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Dock = System.Windows.Forms.DockStyle.Left;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Maroon;
            this.label5.Location = new System.Drawing.Point(500, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(130, 18);
            this.label5.TabIndex = 266;
            this.label5.Text = "Failed Checks Total:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ICR_lblSuccessChecksTotal
            // 
            this.ICR_lblSuccessChecksTotal.BackColor = System.Drawing.Color.White;
            this.ICR_lblSuccessChecksTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.ICR_lblSuccessChecksTotal.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ICR_lblSuccessChecksTotal.Location = new System.Drawing.Point(401, 0);
            this.ICR_lblSuccessChecksTotal.Name = "ICR_lblSuccessChecksTotal";
            this.ICR_lblSuccessChecksTotal.Size = new System.Drawing.Size(99, 18);
            this.ICR_lblSuccessChecksTotal.TabIndex = 265;
            this.ICR_lblSuccessChecksTotal.Text = "0";
            this.ICR_lblSuccessChecksTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Green;
            this.label1.Location = new System.Drawing.Point(265, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 18);
            this.label1.TabIndex = 264;
            this.label1.Text = "Success Checks Total:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ICR_lblUploadedChecksTotal
            // 
            this.ICR_lblUploadedChecksTotal.BackColor = System.Drawing.Color.White;
            this.ICR_lblUploadedChecksTotal.Dock = System.Windows.Forms.DockStyle.Left;
            this.ICR_lblUploadedChecksTotal.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ICR_lblUploadedChecksTotal.Location = new System.Drawing.Point(157, 0);
            this.ICR_lblUploadedChecksTotal.Name = "ICR_lblUploadedChecksTotal";
            this.ICR_lblUploadedChecksTotal.Size = new System.Drawing.Size(108, 18);
            this.ICR_lblUploadedChecksTotal.TabIndex = 263;
            this.ICR_lblUploadedChecksTotal.Text = "0";
            this.ICR_lblUploadedChecksTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.White;
            this.label12.Dock = System.Windows.Forms.DockStyle.Left;
            this.label12.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(0, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(157, 18);
            this.label12.TabIndex = 262;
            this.label12.Text = "Checks Uploaded Total:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ICR_dgvCheckResult
            // 
            this.ICR_dgvCheckResult.AllowUserToAddRows = false;
            this.ICR_dgvCheckResult.AllowUserToDeleteRows = false;
            this.ICR_dgvCheckResult.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.ICR_dgvCheckResult.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.ICR_dgvCheckResult.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ICR_dgvCheckResult.BackgroundColor = System.Drawing.Color.White;
            this.ICR_dgvCheckResult.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ICR_dgvCheckResult.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.ICR_dgvCheckResult.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ICR_dgvCheckResult.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.ICR_dgvCheckResult.ColumnHeadersHeight = 30;
            this.ICR_dgvCheckResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ICR_dgvCheckResult.DefaultCellStyle = dataGridViewCellStyle3;
            this.ICR_dgvCheckResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ICR_dgvCheckResult.EnableHeadersVisualStyles = false;
            this.ICR_dgvCheckResult.Location = new System.Drawing.Point(0, 33);
            this.ICR_dgvCheckResult.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ICR_dgvCheckResult.Name = "ICR_dgvCheckResult";
            this.ICR_dgvCheckResult.ReadOnly = true;
            this.ICR_dgvCheckResult.RowHeadersVisible = false;
            this.ICR_dgvCheckResult.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ICR_dgvCheckResult.Size = new System.Drawing.Size(1440, 523);
            this.ICR_dgvCheckResult.TabIndex = 322;
            this.ICR_dgvCheckResult.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.ICR_dgvCheckResult_RowsAdded);
            // 
            // ICR_lblUpdatingCheckResult
            // 
            this.ICR_lblUpdatingCheckResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.ICR_lblUpdatingCheckResult.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ICR_lblUpdatingCheckResult.ForeColor = System.Drawing.Color.OrangeRed;
            this.ICR_lblUpdatingCheckResult.Location = new System.Drawing.Point(0, 0);
            this.ICR_lblUpdatingCheckResult.Name = "ICR_lblUpdatingCheckResult";
            this.ICR_lblUpdatingCheckResult.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.ICR_lblUpdatingCheckResult.Size = new System.Drawing.Size(1440, 33);
            this.ICR_lblUpdatingCheckResult.TabIndex = 321;
            this.ICR_lblUpdatingCheckResult.Text = "Update Result";
            this.ICR_lblUpdatingCheckResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ICR_lblUpdatingCheckResult.Visible = false;
            // 
            // panel42
            // 
            this.panel42.Controls.Add(this.panel43);
            this.panel42.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel42.Location = new System.Drawing.Point(0, 0);
            this.panel42.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel42.Name = "panel42";
            this.panel42.Size = new System.Drawing.Size(1440, 34);
            this.panel42.TabIndex = 254;
            // 
            // panel43
            // 
            this.panel43.Controls.Add(this.ICR_txtUploadExcel);
            this.panel43.Controls.Add(this.metroLabel42);
            this.panel43.Controls.Add(this.label2);
            this.panel43.Controls.Add(this.ICR_cmbUploadType);
            this.panel43.Controls.Add(this.metroLabel12);
            this.panel43.Controls.Add(this.metroLabel11);
            this.panel43.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel43.Location = new System.Drawing.Point(0, 0);
            this.panel43.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel43.Name = "panel43";
            this.panel43.Size = new System.Drawing.Size(1440, 30);
            this.panel43.TabIndex = 60036;
            // 
            // ICR_txtUploadExcel
            // 
            this.ICR_txtUploadExcel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ICR_txtUploadExcel.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.ICR_txtUploadExcel.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ICR_txtUploadExcel.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.ICR_txtUploadExcel.CustomButton.Location = new System.Drawing.Point(385, 2);
            this.ICR_txtUploadExcel.CustomButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ICR_txtUploadExcel.CustomButton.Name = "";
            this.ICR_txtUploadExcel.CustomButton.Size = new System.Drawing.Size(25, 25);
            this.ICR_txtUploadExcel.CustomButton.Style = MetroFramework.MetroColorStyle.Orange;
            this.ICR_txtUploadExcel.CustomButton.TabIndex = 1;
            this.ICR_txtUploadExcel.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.ICR_txtUploadExcel.CustomButton.UseSelectable = true;
            this.ICR_txtUploadExcel.Dock = System.Windows.Forms.DockStyle.Left;
            this.ICR_txtUploadExcel.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.ICR_txtUploadExcel.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.ICR_txtUploadExcel.Lines = new string[0];
            this.ICR_txtUploadExcel.Location = new System.Drawing.Point(456, 0);
            this.ICR_txtUploadExcel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ICR_txtUploadExcel.MaxLength = 32767;
            this.ICR_txtUploadExcel.Name = "ICR_txtUploadExcel";
            this.ICR_txtUploadExcel.PasswordChar = '\0';
            this.ICR_txtUploadExcel.PromptText = "Click to Upload Excel File";
            this.ICR_txtUploadExcel.ReadOnly = true;
            this.ICR_txtUploadExcel.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.ICR_txtUploadExcel.SelectedText = "";
            this.ICR_txtUploadExcel.SelectionLength = 0;
            this.ICR_txtUploadExcel.SelectionStart = 0;
            this.ICR_txtUploadExcel.ShortcutsEnabled = true;
            this.ICR_txtUploadExcel.ShowButton = true;
            this.ICR_txtUploadExcel.Size = new System.Drawing.Size(413, 30);
            this.ICR_txtUploadExcel.TabIndex = 60053;
            this.ICR_txtUploadExcel.Tag = "ICRExcelUpload";
            this.ICR_txtUploadExcel.UseCustomBackColor = true;
            this.ICR_txtUploadExcel.UseSelectable = true;
            this.ICR_txtUploadExcel.WaterMark = "Click to Upload Excel File";
            this.ICR_txtUploadExcel.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.ICR_txtUploadExcel.WaterMarkFont = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ICR_txtUploadExcel.ButtonClick += new MetroFramework.Controls.MetroTextBox.ButClick(this.ICR_txtUploadExcel_ButtonClick);
            this.ICR_txtUploadExcel.Click += new System.EventHandler(this.ICR_txtUploadExcel_Click);
            // 
            // metroLabel42
            // 
            this.metroLabel42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel42.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel42.Location = new System.Drawing.Point(366, 0);
            this.metroLabel42.Name = "metroLabel42";
            this.metroLabel42.Size = new System.Drawing.Size(90, 30);
            this.metroLabel42.TabIndex = 60052;
            this.metroLabel42.Text = "Upload File:";
            this.metroLabel42.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Left;
            this.label2.Location = new System.Drawing.Point(331, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 30);
            this.label2.TabIndex = 60051;
            // 
            // ICR_cmbUploadType
            // 
            this.ICR_cmbUploadType.DropDownWidth = 225;
            this.ICR_cmbUploadType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ICR_cmbUploadType.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ICR_cmbUploadType.FormattingEnabled = true;
            this.ICR_cmbUploadType.IntegralHeight = false;
            this.ICR_cmbUploadType.ItemHeight = 17;
            this.ICR_cmbUploadType.Items.AddRange(new object[] {
            "Updating Check No.",
            "Collection Report"});
            this.ICR_cmbUploadType.Location = new System.Drawing.Point(108, 4);
            this.ICR_cmbUploadType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ICR_cmbUploadType.MaxDropDownItems = 10;
            this.ICR_cmbUploadType.Name = "ICR_cmbUploadType";
            this.ICR_cmbUploadType.Size = new System.Drawing.Size(218, 25);
            this.ICR_cmbUploadType.TabIndex = 60049;
            // 
            // metroLabel12
            // 
            this.metroLabel12.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel12.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel12.Enabled = false;
            this.metroLabel12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel12.Location = new System.Drawing.Point(103, 0);
            this.metroLabel12.Name = "metroLabel12";
            this.metroLabel12.Size = new System.Drawing.Size(228, 30);
            this.metroLabel12.TabIndex = 60050;
            this.metroLabel12.Text = " ";
            this.metroLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel12.UseCustomBackColor = true;
            this.metroLabel12.UseCustomForeColor = true;
            // 
            // metroLabel11
            // 
            this.metroLabel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel11.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel11.Location = new System.Drawing.Point(0, 0);
            this.metroLabel11.Name = "metroLabel11";
            this.metroLabel11.Size = new System.Drawing.Size(103, 30);
            this.metroLabel11.TabIndex = 299;
            this.metroLabel11.Text = "Upload Type:";
            this.metroLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel44
            // 
            this.panel44.Controls.Add(this.label15);
            this.panel44.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel44.Location = new System.Drawing.Point(0, 43);
            this.panel44.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel44.Name = "panel44";
            this.panel44.Size = new System.Drawing.Size(1440, 26);
            this.panel44.TabIndex = 247;
            // 
            // label15
            // 
            this.label15.Dock = System.Windows.Forms.DockStyle.Left;
            this.label15.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.OrangeRed;
            this.label15.Location = new System.Drawing.Point(0, 0);
            this.label15.Name = "label15";
            this.label15.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.label15.Size = new System.Drawing.Size(190, 26);
            this.label15.TabIndex = 319;
            this.label15.Text = "Upload Criteria";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel45
            // 
            this.panel45.BackColor = System.Drawing.Color.Transparent;
            this.panel45.Controls.Add(this.toolStrip1);
            this.panel45.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel45.Location = new System.Drawing.Point(0, 0);
            this.panel45.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel45.Name = "panel45";
            this.panel45.Size = new System.Drawing.Size(1440, 43);
            this.panel45.TabIndex = 317;
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ICR_btnRefResh,
            this.ICR_btnDlLoader});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(1440, 47);
            this.toolStrip1.TabIndex = 297;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // ICR_btnRefResh
            // 
            this.ICR_btnRefResh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ICR_btnRefResh.Image = ((System.Drawing.Image)(resources.GetObject("ICR_btnRefResh.Image")));
            this.ICR_btnRefResh.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ICR_btnRefResh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ICR_btnRefResh.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.ICR_btnRefResh.Name = "ICR_btnRefResh";
            this.ICR_btnRefResh.Size = new System.Drawing.Size(36, 44);
            this.ICR_btnRefResh.ToolTipText = "Refresh";
            this.ICR_btnRefResh.Click += new System.EventHandler(this.ICR_btnRefResh_Click);
            // 
            // ICR_btnDlLoader
            // 
            this.ICR_btnDlLoader.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ICR_btnDlLoader.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmenu_DlTemplate});
            this.ICR_btnDlLoader.Image = ((System.Drawing.Image)(resources.GetObject("ICR_btnDlLoader.Image")));
            this.ICR_btnDlLoader.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ICR_btnDlLoader.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ICR_btnDlLoader.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.ICR_btnDlLoader.Name = "ICR_btnDlLoader";
            this.ICR_btnDlLoader.Size = new System.Drawing.Size(53, 44);
            this.ICR_btnDlLoader.ToolTipText = "Download Template";
            // 
            // tsmenu_DlTemplate
            // 
            this.tsmenu_DlTemplate.Name = "tsmenu_DlTemplate";
            this.tsmenu_DlTemplate.Size = new System.Drawing.Size(179, 22);
            this.tsmenu_DlTemplate.Text = "Collection Template";
            this.tsmenu_DlTemplate.Click += new System.EventHandler(this.tsmenu_DlLoader_Click);
            // 
            // tab_posting
            // 
            this.tab_posting.Controls.Add(this.PostingPanel);
            this.tab_posting.Location = new System.Drawing.Point(4, 25);
            this.tab_posting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_posting.Name = "tab_posting";
            this.tab_posting.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_posting.Size = new System.Drawing.Size(1446, 667);
            this.tab_posting.TabIndex = 15;
            this.tab_posting.Text = "Posting";
            this.tab_posting.UseVisualStyleBackColor = true;
            // 
            // PostingPanel
            // 
            this.PostingPanel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.PostingPanel.Controls.Add(this.Posting_dgv_PaymentPosting);
            this.PostingPanel.Controls.Add(this.panel21);
            this.PostingPanel.Controls.Add(this.panel22);
            this.PostingPanel.Controls.Add(this.Posting_pnlSearchByFOP);
            this.PostingPanel.Controls.Add(this.Posting_pnlSearchByDate);
            this.PostingPanel.Controls.Add(this.Posting_pnlPostingLabel);
            this.PostingPanel.Controls.Add(this.pnl_PostingTools);
            this.PostingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PostingPanel.Location = new System.Drawing.Point(3, 4);
            this.PostingPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.PostingPanel.Name = "PostingPanel";
            this.PostingPanel.Size = new System.Drawing.Size(1440, 659);
            this.PostingPanel.TabIndex = 246;
            // 
            // Posting_dgv_PaymentPosting
            // 
            this.Posting_dgv_PaymentPosting.AllowUserToAddRows = false;
            this.Posting_dgv_PaymentPosting.AllowUserToDeleteRows = false;
            this.Posting_dgv_PaymentPosting.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.Posting_dgv_PaymentPosting.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.Posting_dgv_PaymentPosting.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Posting_dgv_PaymentPosting.BackgroundColor = System.Drawing.Color.White;
            this.Posting_dgv_PaymentPosting.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Posting_dgv_PaymentPosting.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.Posting_dgv_PaymentPosting.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Posting_dgv_PaymentPosting.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.Posting_dgv_PaymentPosting.ColumnHeadersHeight = 30;
            this.Posting_dgv_PaymentPosting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Posting_dgv_PaymentPosting.DefaultCellStyle = dataGridViewCellStyle6;
            this.Posting_dgv_PaymentPosting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Posting_dgv_PaymentPosting.EnableHeadersVisualStyles = false;
            this.Posting_dgv_PaymentPosting.Location = new System.Drawing.Point(0, 133);
            this.Posting_dgv_PaymentPosting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Posting_dgv_PaymentPosting.Name = "Posting_dgv_PaymentPosting";
            this.Posting_dgv_PaymentPosting.ReadOnly = true;
            this.Posting_dgv_PaymentPosting.RowHeadersVisible = false;
            this.Posting_dgv_PaymentPosting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Posting_dgv_PaymentPosting.Size = new System.Drawing.Size(1440, 483);
            this.Posting_dgv_PaymentPosting.TabIndex = 60048;
            this.Posting_dgv_PaymentPosting.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Posting_dgv_PaymentPosting_CellContentClick);
            this.Posting_dgv_PaymentPosting.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.Posting_dgv_PaymentPosting_CellValueChanged);
            this.Posting_dgv_PaymentPosting.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.Posting_dgv_PaymentPosting_RowsAdded);
            this.Posting_dgv_PaymentPosting.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.Posting_dgv_PaymentPosting_RowsRemoved);
            // 
            // panel21
            // 
            this.panel21.Controls.Add(this.Posting_lblTotalAmount);
            this.panel21.Controls.Add(this.label6);
            this.panel21.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel21.Location = new System.Drawing.Point(0, 616);
            this.panel21.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel21.Name = "panel21";
            this.panel21.Size = new System.Drawing.Size(1440, 18);
            this.panel21.TabIndex = 258;
            // 
            // Posting_lblTotalAmount
            // 
            this.Posting_lblTotalAmount.BackColor = System.Drawing.Color.White;
            this.Posting_lblTotalAmount.Dock = System.Windows.Forms.DockStyle.Right;
            this.Posting_lblTotalAmount.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Posting_lblTotalAmount.Location = new System.Drawing.Point(1244, 0);
            this.Posting_lblTotalAmount.Name = "Posting_lblTotalAmount";
            this.Posting_lblTotalAmount.Size = new System.Drawing.Size(196, 18);
            this.Posting_lblTotalAmount.TabIndex = 263;
            this.Posting_lblTotalAmount.Text = "0";
            this.Posting_lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Dock = System.Windows.Forms.DockStyle.Left;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(1246, 18);
            this.label6.TabIndex = 262;
            this.label6.Text = "Total Amount:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel22
            // 
            this.panel22.Controls.Add(this.Posting_lblTotalSelectedRows);
            this.panel22.Controls.Add(this.label8);
            this.panel22.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel22.Location = new System.Drawing.Point(0, 634);
            this.panel22.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel22.Name = "panel22";
            this.panel22.Size = new System.Drawing.Size(1440, 25);
            this.panel22.TabIndex = 257;
            // 
            // Posting_lblTotalSelectedRows
            // 
            this.Posting_lblTotalSelectedRows.BackColor = System.Drawing.Color.White;
            this.Posting_lblTotalSelectedRows.Dock = System.Windows.Forms.DockStyle.Right;
            this.Posting_lblTotalSelectedRows.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Posting_lblTotalSelectedRows.Location = new System.Drawing.Point(1244, 0);
            this.Posting_lblTotalSelectedRows.Name = "Posting_lblTotalSelectedRows";
            this.Posting_lblTotalSelectedRows.Size = new System.Drawing.Size(196, 25);
            this.Posting_lblTotalSelectedRows.TabIndex = 263;
            this.Posting_lblTotalSelectedRows.Text = "0";
            this.Posting_lblTotalSelectedRows.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.Dock = System.Windows.Forms.DockStyle.Left;
            this.label8.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(1246, 25);
            this.label8.TabIndex = 262;
            this.label8.Text = "Total Selected Invoice";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Posting_pnlSearchByFOP
            // 
            this.Posting_pnlSearchByFOP.Controls.Add(this.Posting_cmbTOP);
            this.Posting_pnlSearchByFOP.Controls.Add(this.metroLabel34);
            this.Posting_pnlSearchByFOP.Dock = System.Windows.Forms.DockStyle.Top;
            this.Posting_pnlSearchByFOP.Location = new System.Drawing.Point(0, 103);
            this.Posting_pnlSearchByFOP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Posting_pnlSearchByFOP.Name = "Posting_pnlSearchByFOP";
            this.Posting_pnlSearchByFOP.Size = new System.Drawing.Size(1440, 30);
            this.Posting_pnlSearchByFOP.TabIndex = 60047;
            // 
            // Posting_cmbTOP
            // 
            this.Posting_cmbTOP.Dock = System.Windows.Forms.DockStyle.Left;
            this.Posting_cmbTOP.DropDownHeight = 105;
            this.Posting_cmbTOP.FormattingEnabled = true;
            this.Posting_cmbTOP.IntegralHeight = false;
            this.Posting_cmbTOP.ItemHeight = 23;
            this.Posting_cmbTOP.Location = new System.Drawing.Point(135, 0);
            this.Posting_cmbTOP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Posting_cmbTOP.Name = "Posting_cmbTOP";
            this.Posting_cmbTOP.Size = new System.Drawing.Size(290, 29);
            this.Posting_cmbTOP.TabIndex = 60047;
            this.Posting_cmbTOP.UseSelectable = true;
            this.Posting_cmbTOP.SelectionChangeCommitted += new System.EventHandler(this.Posting_cmbTOP_SelectionChangeCommitted);
            // 
            // metroLabel34
            // 
            this.metroLabel34.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel34.Location = new System.Drawing.Point(0, 0);
            this.metroLabel34.Name = "metroLabel34";
            this.metroLabel34.Size = new System.Drawing.Size(135, 30);
            this.metroLabel34.TabIndex = 297;
            this.metroLabel34.Text = "Form of Payment:";
            this.metroLabel34.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Posting_pnlSearchByDate
            // 
            this.Posting_pnlSearchByDate.Controls.Add(this.Posting_SearchPostedPayment);
            this.Posting_pnlSearchByDate.Controls.Add(this.panel1);
            this.Posting_pnlSearchByDate.Controls.Add(this.Posting_dtpEndDate);
            this.Posting_pnlSearchByDate.Controls.Add(this.metroLabel23);
            this.Posting_pnlSearchByDate.Controls.Add(this.Posting_dtpStartDate);
            this.Posting_pnlSearchByDate.Controls.Add(this.metroLabel27);
            this.Posting_pnlSearchByDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.Posting_pnlSearchByDate.Location = new System.Drawing.Point(0, 73);
            this.Posting_pnlSearchByDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Posting_pnlSearchByDate.Name = "Posting_pnlSearchByDate";
            this.Posting_pnlSearchByDate.Size = new System.Drawing.Size(1440, 30);
            this.Posting_pnlSearchByDate.TabIndex = 60044;
            // 
            // Posting_SearchPostedPayment
            // 
            this.Posting_SearchPostedPayment.Dock = System.Windows.Forms.DockStyle.Left;
            this.Posting_SearchPostedPayment.FlatAppearance.BorderSize = 0;
            this.Posting_SearchPostedPayment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Posting_SearchPostedPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Posting_SearchPostedPayment.Image = ((System.Drawing.Image)(resources.GetObject("Posting_SearchPostedPayment.Image")));
            this.Posting_SearchPostedPayment.Location = new System.Drawing.Point(835, 0);
            this.Posting_SearchPostedPayment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Posting_SearchPostedPayment.Name = "Posting_SearchPostedPayment";
            this.Posting_SearchPostedPayment.Size = new System.Drawing.Size(40, 30);
            this.Posting_SearchPostedPayment.TabIndex = 60056;
            this.Posting_SearchPostedPayment.UseVisualStyleBackColor = true;
            this.Posting_SearchPostedPayment.Click += new System.EventHandler(this.Posting_SearchPostedPayment_Click);
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(801, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(34, 30);
            this.panel1.TabIndex = 60055;
            // 
            // Posting_dtpEndDate
            // 
            this.Posting_dtpEndDate.Dock = System.Windows.Forms.DockStyle.Left;
            this.Posting_dtpEndDate.Location = new System.Drawing.Point(511, 0);
            this.Posting_dtpEndDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Posting_dtpEndDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.Posting_dtpEndDate.Name = "Posting_dtpEndDate";
            this.Posting_dtpEndDate.Size = new System.Drawing.Size(290, 29);
            this.Posting_dtpEndDate.TabIndex = 60035;
            this.Posting_dtpEndDate.Value = new System.DateTime(2020, 4, 29, 0, 0, 0, 0);
            // 
            // metroLabel23
            // 
            this.metroLabel23.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel23.Location = new System.Drawing.Point(425, 0);
            this.metroLabel23.Name = "metroLabel23";
            this.metroLabel23.Size = new System.Drawing.Size(86, 30);
            this.metroLabel23.TabIndex = 60034;
            this.metroLabel23.Text = "End Date:";
            this.metroLabel23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Posting_dtpStartDate
            // 
            this.Posting_dtpStartDate.Dock = System.Windows.Forms.DockStyle.Left;
            this.Posting_dtpStartDate.Location = new System.Drawing.Point(135, 0);
            this.Posting_dtpStartDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Posting_dtpStartDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.Posting_dtpStartDate.Name = "Posting_dtpStartDate";
            this.Posting_dtpStartDate.Size = new System.Drawing.Size(290, 29);
            this.Posting_dtpStartDate.TabIndex = 297;
            this.Posting_dtpStartDate.Value = new System.DateTime(2019, 1, 1, 0, 0, 0, 0);
            this.Posting_dtpStartDate.CloseUp += new System.EventHandler(this.Posting_dtpStartDate_CloseUp);
            // 
            // metroLabel27
            // 
            this.metroLabel27.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel27.Location = new System.Drawing.Point(0, 0);
            this.metroLabel27.Name = "metroLabel27";
            this.metroLabel27.Size = new System.Drawing.Size(135, 30);
            this.metroLabel27.TabIndex = 296;
            this.metroLabel27.Text = "Start Date:";
            this.metroLabel27.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Posting_pnlPostingLabel
            // 
            this.Posting_pnlPostingLabel.Controls.Add(this.label10);
            this.Posting_pnlPostingLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.Posting_pnlPostingLabel.Location = new System.Drawing.Point(0, 50);
            this.Posting_pnlPostingLabel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Posting_pnlPostingLabel.Name = "Posting_pnlPostingLabel";
            this.Posting_pnlPostingLabel.Size = new System.Drawing.Size(1440, 23);
            this.Posting_pnlPostingLabel.TabIndex = 247;
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Left;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.OrangeRed;
            this.label10.Location = new System.Drawing.Point(0, 0);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(190, 23);
            this.label10.TabIndex = 319;
            this.label10.Text = "Payment Posting";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_PostingTools
            // 
            this.pnl_PostingTools.BackColor = System.Drawing.Color.Transparent;
            this.pnl_PostingTools.Controls.Add(this.PostingPaymentMenu);
            this.pnl_PostingTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_PostingTools.Location = new System.Drawing.Point(0, 0);
            this.pnl_PostingTools.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_PostingTools.Name = "pnl_PostingTools";
            this.pnl_PostingTools.Size = new System.Drawing.Size(1440, 50);
            this.pnl_PostingTools.TabIndex = 317;
            // 
            // PostingPaymentMenu
            // 
            this.PostingPaymentMenu.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.PostingPaymentMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Posting_btnPost,
            this.Posting_btn_Refresh});
            this.PostingPaymentMenu.Location = new System.Drawing.Point(0, 0);
            this.PostingPaymentMenu.Name = "PostingPaymentMenu";
            this.PostingPaymentMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.PostingPaymentMenu.Size = new System.Drawing.Size(1440, 47);
            this.PostingPaymentMenu.TabIndex = 297;
            this.PostingPaymentMenu.Text = "toolStrip1";
            // 
            // Posting_btnPost
            // 
            this.Posting_btnPost.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Posting_btnPost.Image = ((System.Drawing.Image)(resources.GetObject("Posting_btnPost.Image")));
            this.Posting_btnPost.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.Posting_btnPost.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Posting_btnPost.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.Posting_btnPost.Name = "Posting_btnPost";
            this.Posting_btnPost.Size = new System.Drawing.Size(44, 44);
            this.Posting_btnPost.ToolTipText = "Post";
            this.Posting_btnPost.Click += new System.EventHandler(this.Posting_btnPost_Click);
            // 
            // Posting_btn_Refresh
            // 
            this.Posting_btn_Refresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Posting_btn_Refresh.Image = ((System.Drawing.Image)(resources.GetObject("Posting_btn_Refresh.Image")));
            this.Posting_btn_Refresh.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.Posting_btn_Refresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Posting_btn_Refresh.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.Posting_btn_Refresh.Name = "Posting_btn_Refresh";
            this.Posting_btn_Refresh.Size = new System.Drawing.Size(36, 44);
            this.Posting_btn_Refresh.ToolTipText = "Refresh";
            this.Posting_btn_Refresh.Click += new System.EventHandler(this.Posting_btn_Refresh_Click);
            // 
            // tabCreditAdvice
            // 
            this.tabCreditAdvice.Controls.Add(this.SendAdvise_dgvPaymentList);
            this.tabCreditAdvice.Controls.Add(this.panel2);
            this.tabCreditAdvice.Controls.Add(this.SendAdvise_lblListInfo);
            this.tabCreditAdvice.Controls.Add(this.SendAdvise_pnlSearchAPVNo);
            this.tabCreditAdvice.Controls.Add(this.SendAdvise_pnlBatchList);
            this.tabCreditAdvice.Controls.Add(this.SendAdvise_pnlParameter);
            this.tabCreditAdvice.Controls.Add(this.metroLink2);
            this.tabCreditAdvice.Controls.Add(this.TransmittalMenu);
            this.tabCreditAdvice.Location = new System.Drawing.Point(4, 25);
            this.tabCreditAdvice.Name = "tabCreditAdvice";
            this.tabCreditAdvice.Padding = new System.Windows.Forms.Padding(3);
            this.tabCreditAdvice.Size = new System.Drawing.Size(1446, 667);
            this.tabCreditAdvice.TabIndex = 17;
            this.tabCreditAdvice.Text = "Send Advice";
            this.tabCreditAdvice.UseVisualStyleBackColor = true;
            // 
            // SendAdvise_dgvPaymentList
            // 
            this.SendAdvise_dgvPaymentList.AllowUserToAddRows = false;
            this.SendAdvise_dgvPaymentList.AllowUserToDeleteRows = false;
            this.SendAdvise_dgvPaymentList.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.SendAdvise_dgvPaymentList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.SendAdvise_dgvPaymentList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.SendAdvise_dgvPaymentList.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.SendAdvise_dgvPaymentList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SendAdvise_dgvPaymentList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.SendAdvise_dgvPaymentList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.SendAdvise_dgvPaymentList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.SendAdvise_dgvPaymentList.ColumnHeadersHeight = 30;
            this.SendAdvise_dgvPaymentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.SendAdvise_dgvPaymentList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SendAdvise_ColChk,
            this.SendAdvise_ColBatchNo,
            this.SendAdvise_ColPaymentNo,
            this.SendAdvise_ColDate,
            this.SendAdvise_ColAmount,
            this.SendAdvise_ColType,
            this.SendAdvise_ColVendorName,
            this.SendAdvise_ColCheckNo,
            this.SendAdvise_ColDeptCode,
            this.SendAdvise_ColEmail,
            this.SendAdvise_ColContactNo,
            this.Territory});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.SendAdvise_dgvPaymentList.DefaultCellStyle = dataGridViewCellStyle9;
            this.SendAdvise_dgvPaymentList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SendAdvise_dgvPaymentList.EnableHeadersVisualStyles = false;
            this.SendAdvise_dgvPaymentList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.SendAdvise_dgvPaymentList.Location = new System.Drawing.Point(3, 227);
            this.SendAdvise_dgvPaymentList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_dgvPaymentList.MultiSelect = false;
            this.SendAdvise_dgvPaymentList.Name = "SendAdvise_dgvPaymentList";
            this.SendAdvise_dgvPaymentList.ReadOnly = true;
            this.SendAdvise_dgvPaymentList.RowHeadersVisible = false;
            this.SendAdvise_dgvPaymentList.RowTemplate.Height = 25;
            this.SendAdvise_dgvPaymentList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.SendAdvise_dgvPaymentList.ShowEditingIcon = false;
            this.SendAdvise_dgvPaymentList.Size = new System.Drawing.Size(1440, 416);
            this.SendAdvise_dgvPaymentList.TabIndex = 347;
            this.SendAdvise_dgvPaymentList.Tag = "";
            this.SendAdvise_dgvPaymentList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.InvalidNotif_dgvPaymentList_CellContentClick);
            this.SendAdvise_dgvPaymentList.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.InvalidNotif_dgvPaymentList_RowsAdded);
            // 
            // SendAdvise_ColChk
            // 
            this.SendAdvise_ColChk.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.SendAdvise_ColChk.HeaderText = "";
            this.SendAdvise_ColChk.MinimumWidth = 50;
            this.SendAdvise_ColChk.Name = "SendAdvise_ColChk";
            this.SendAdvise_ColChk.ReadOnly = true;
            this.SendAdvise_ColChk.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.SendAdvise_ColChk.Width = 50;
            // 
            // SendAdvise_ColBatchNo
            // 
            this.SendAdvise_ColBatchNo.DataPropertyName = "BatchNo";
            this.SendAdvise_ColBatchNo.HeaderText = "Batch No";
            this.SendAdvise_ColBatchNo.Name = "SendAdvise_ColBatchNo";
            this.SendAdvise_ColBatchNo.ReadOnly = true;
            // 
            // SendAdvise_ColPaymentNo
            // 
            this.SendAdvise_ColPaymentNo.DataPropertyName = "PaymentNumber";
            this.SendAdvise_ColPaymentNo.HeaderText = "Payment Number";
            this.SendAdvise_ColPaymentNo.Name = "SendAdvise_ColPaymentNo";
            this.SendAdvise_ColPaymentNo.ReadOnly = true;
            // 
            // SendAdvise_ColDate
            // 
            this.SendAdvise_ColDate.DataPropertyName = "PaymentDate";
            this.SendAdvise_ColDate.HeaderText = "Payment Date";
            this.SendAdvise_ColDate.Name = "SendAdvise_ColDate";
            this.SendAdvise_ColDate.ReadOnly = true;
            // 
            // SendAdvise_ColAmount
            // 
            this.SendAdvise_ColAmount.DataPropertyName = "PaymentAmount";
            this.SendAdvise_ColAmount.HeaderText = "Payment Amount";
            this.SendAdvise_ColAmount.Name = "SendAdvise_ColAmount";
            this.SendAdvise_ColAmount.ReadOnly = true;
            // 
            // SendAdvise_ColType
            // 
            this.SendAdvise_ColType.DataPropertyName = "PaymentType";
            this.SendAdvise_ColType.HeaderText = "Payment Type";
            this.SendAdvise_ColType.Name = "SendAdvise_ColType";
            this.SendAdvise_ColType.ReadOnly = true;
            // 
            // SendAdvise_ColVendorName
            // 
            this.SendAdvise_ColVendorName.DataPropertyName = "VendorName";
            this.SendAdvise_ColVendorName.HeaderText = "Vendor Name";
            this.SendAdvise_ColVendorName.Name = "SendAdvise_ColVendorName";
            this.SendAdvise_ColVendorName.ReadOnly = true;
            // 
            // SendAdvise_ColCheckNo
            // 
            this.SendAdvise_ColCheckNo.DataPropertyName = "CheckNo";
            this.SendAdvise_ColCheckNo.HeaderText = "Check No";
            this.SendAdvise_ColCheckNo.Name = "SendAdvise_ColCheckNo";
            this.SendAdvise_ColCheckNo.ReadOnly = true;
            // 
            // SendAdvise_ColDeptCode
            // 
            this.SendAdvise_ColDeptCode.DataPropertyName = "DeptCode";
            this.SendAdvise_ColDeptCode.HeaderText = "Branch";
            this.SendAdvise_ColDeptCode.Name = "SendAdvise_ColDeptCode";
            this.SendAdvise_ColDeptCode.ReadOnly = true;
            // 
            // SendAdvise_ColEmail
            // 
            this.SendAdvise_ColEmail.DataPropertyName = "Email";
            this.SendAdvise_ColEmail.HeaderText = "Email";
            this.SendAdvise_ColEmail.Name = "SendAdvise_ColEmail";
            this.SendAdvise_ColEmail.ReadOnly = true;
            // 
            // SendAdvise_ColContactNo
            // 
            this.SendAdvise_ColContactNo.DataPropertyName = "ContactNo";
            this.SendAdvise_ColContactNo.HeaderText = "Contact No";
            this.SendAdvise_ColContactNo.Name = "SendAdvise_ColContactNo";
            this.SendAdvise_ColContactNo.ReadOnly = true;
            // 
            // Territory
            // 
            this.Territory.DataPropertyName = "Territory";
            this.Territory.HeaderText = "Territory";
            this.Territory.Name = "Territory";
            this.Territory.ReadOnly = true;
            this.Territory.Visible = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.SendAdvise_lblTotal);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(3, 643);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1440, 21);
            this.panel2.TabIndex = 346;
            // 
            // SendAdvise_lblTotal
            // 
            this.SendAdvise_lblTotal.BackColor = System.Drawing.Color.White;
            this.SendAdvise_lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SendAdvise_lblTotal.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SendAdvise_lblTotal.Location = new System.Drawing.Point(1152, 0);
            this.SendAdvise_lblTotal.Name = "SendAdvise_lblTotal";
            this.SendAdvise_lblTotal.Size = new System.Drawing.Size(288, 21);
            this.SendAdvise_lblTotal.TabIndex = 345;
            this.SendAdvise_lblTotal.Text = "0";
            this.SendAdvise_lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Dock = System.Windows.Forms.DockStyle.Left;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1152, 21);
            this.label3.TabIndex = 343;
            this.label3.Text = "Total Amount:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // SendAdvise_lblListInfo
            // 
            this.SendAdvise_lblListInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.SendAdvise_lblListInfo.ForeColor = System.Drawing.Color.OrangeRed;
            this.SendAdvise_lblListInfo.Location = new System.Drawing.Point(3, 210);
            this.SendAdvise_lblListInfo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_lblListInfo.Name = "SendAdvise_lblListInfo";
            this.SendAdvise_lblListInfo.Size = new System.Drawing.Size(1440, 17);
            this.SendAdvise_lblListInfo.TabIndex = 334;
            this.SendAdvise_lblListInfo.Text = "Payment List";
            this.SendAdvise_lblListInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SendAdvise_lblListInfo.UseCustomForeColor = true;
            this.SendAdvise_lblListInfo.UseSelectable = true;
            // 
            // SendAdvise_pnlSearchAPVNo
            // 
            this.SendAdvise_pnlSearchAPVNo.Controls.Add(this.SendAdvise_cmbTerritory);
            this.SendAdvise_pnlSearchAPVNo.Controls.Add(this.metroLabel9);
            this.SendAdvise_pnlSearchAPVNo.Controls.Add(this.metroLabel10);
            this.SendAdvise_pnlSearchAPVNo.Controls.Add(this.SendAdvise_txtSearchInGrid);
            this.SendAdvise_pnlSearchAPVNo.Dock = System.Windows.Forms.DockStyle.Top;
            this.SendAdvise_pnlSearchAPVNo.Location = new System.Drawing.Point(3, 175);
            this.SendAdvise_pnlSearchAPVNo.Name = "SendAdvise_pnlSearchAPVNo";
            this.SendAdvise_pnlSearchAPVNo.Size = new System.Drawing.Size(1440, 35);
            this.SendAdvise_pnlSearchAPVNo.TabIndex = 332;
            // 
            // SendAdvise_cmbTerritory
            // 
            this.SendAdvise_cmbTerritory.DropDownWidth = 225;
            this.SendAdvise_cmbTerritory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendAdvise_cmbTerritory.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SendAdvise_cmbTerritory.FormattingEnabled = true;
            this.SendAdvise_cmbTerritory.IntegralHeight = false;
            this.SendAdvise_cmbTerritory.ItemHeight = 17;
            this.SendAdvise_cmbTerritory.Location = new System.Drawing.Point(586, 5);
            this.SendAdvise_cmbTerritory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_cmbTerritory.MaxDropDownItems = 15;
            this.SendAdvise_cmbTerritory.Name = "SendAdvise_cmbTerritory";
            this.SendAdvise_cmbTerritory.Size = new System.Drawing.Size(218, 25);
            this.SendAdvise_cmbTerritory.TabIndex = 60049;
            this.SendAdvise_cmbTerritory.SelectionChangeCommitted += new System.EventHandler(this.SendAdvise_cmbTerritory_SelectionChangeCommitted);
            // 
            // metroLabel9
            // 
            this.metroLabel9.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel9.Enabled = false;
            this.metroLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel9.Location = new System.Drawing.Point(578, 3);
            this.metroLabel9.Name = "metroLabel9";
            this.metroLabel9.Size = new System.Drawing.Size(228, 29);
            this.metroLabel9.TabIndex = 60050;
            this.metroLabel9.Text = " ";
            this.metroLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel9.UseCustomBackColor = true;
            this.metroLabel9.UseCustomForeColor = true;
            // 
            // metroLabel10
            // 
            this.metroLabel10.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel10.Location = new System.Drawing.Point(417, 3);
            this.metroLabel10.Name = "metroLabel10";
            this.metroLabel10.Size = new System.Drawing.Size(163, 29);
            this.metroLabel10.TabIndex = 60048;
            this.metroLabel10.Text = "Territory:";
            this.metroLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel10.UseCustomBackColor = true;
            this.metroLabel10.UseCustomForeColor = true;
            // 
            // SendAdvise_txtSearchInGrid
            // 
            this.SendAdvise_txtSearchInGrid.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.SendAdvise_txtSearchInGrid.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.SendAdvise_txtSearchInGrid.CustomButton.Location = new System.Drawing.Point(361, 1);
            this.SendAdvise_txtSearchInGrid.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_txtSearchInGrid.CustomButton.Name = "";
            this.SendAdvise_txtSearchInGrid.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.SendAdvise_txtSearchInGrid.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.SendAdvise_txtSearchInGrid.CustomButton.TabIndex = 1;
            this.SendAdvise_txtSearchInGrid.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.SendAdvise_txtSearchInGrid.CustomButton.UseSelectable = true;
            this.SendAdvise_txtSearchInGrid.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.SendAdvise_txtSearchInGrid.Lines = new string[0];
            this.SendAdvise_txtSearchInGrid.Location = new System.Drawing.Point(5, 3);
            this.SendAdvise_txtSearchInGrid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_txtSearchInGrid.MaxLength = 32767;
            this.SendAdvise_txtSearchInGrid.Name = "SendAdvise_txtSearchInGrid";
            this.SendAdvise_txtSearchInGrid.PasswordChar = '\0';
            this.SendAdvise_txtSearchInGrid.PromptText = "Search";
            this.SendAdvise_txtSearchInGrid.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.SendAdvise_txtSearchInGrid.SelectedText = "";
            this.SendAdvise_txtSearchInGrid.SelectionLength = 0;
            this.SendAdvise_txtSearchInGrid.SelectionStart = 0;
            this.SendAdvise_txtSearchInGrid.ShortcutsEnabled = true;
            this.SendAdvise_txtSearchInGrid.ShowButton = true;
            this.SendAdvise_txtSearchInGrid.Size = new System.Drawing.Size(389, 29);
            this.SendAdvise_txtSearchInGrid.TabIndex = 301;
            this.SendAdvise_txtSearchInGrid.Tag = "";
            this.SendAdvise_txtSearchInGrid.UseCustomBackColor = true;
            this.SendAdvise_txtSearchInGrid.UseSelectable = true;
            this.SendAdvise_txtSearchInGrid.WaterMark = "Search";
            this.SendAdvise_txtSearchInGrid.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.SendAdvise_txtSearchInGrid.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.SendAdvise_txtSearchInGrid.TextChanged += new System.EventHandler(this.SendAdvise_txtAPVNo_TextChanged);
            // 
            // SendAdvise_pnlBatchList
            // 
            this.SendAdvise_pnlBatchList.Controls.Add(this.SendAdvise__btnSearchBatch);
            this.SendAdvise_pnlBatchList.Controls.Add(this.SendAdvise_cmbBatchTo);
            this.SendAdvise_pnlBatchList.Controls.Add(this.metroLabel7);
            this.SendAdvise_pnlBatchList.Controls.Add(this.metroLabel8);
            this.SendAdvise_pnlBatchList.Controls.Add(this.SendAdvise_cmbBatchFrom);
            this.SendAdvise_pnlBatchList.Controls.Add(this.metroLabel49);
            this.SendAdvise_pnlBatchList.Controls.Add(this.metroLabel3);
            this.SendAdvise_pnlBatchList.Dock = System.Windows.Forms.DockStyle.Top;
            this.SendAdvise_pnlBatchList.Location = new System.Drawing.Point(3, 140);
            this.SendAdvise_pnlBatchList.Name = "SendAdvise_pnlBatchList";
            this.SendAdvise_pnlBatchList.Size = new System.Drawing.Size(1440, 35);
            this.SendAdvise_pnlBatchList.TabIndex = 342;
            // 
            // SendAdvise__btnSearchBatch
            // 
            this.SendAdvise__btnSearchBatch.FlatAppearance.BorderSize = 0;
            this.SendAdvise__btnSearchBatch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.SendAdvise__btnSearchBatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendAdvise__btnSearchBatch.Image = ((System.Drawing.Image)(resources.GetObject("SendAdvise__btnSearchBatch.Image")));
            this.SendAdvise__btnSearchBatch.Location = new System.Drawing.Point(823, 3);
            this.SendAdvise__btnSearchBatch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise__btnSearchBatch.Name = "SendAdvise__btnSearchBatch";
            this.SendAdvise__btnSearchBatch.Size = new System.Drawing.Size(43, 32);
            this.SendAdvise__btnSearchBatch.TabIndex = 60048;
            this.SendAdvise__btnSearchBatch.UseVisualStyleBackColor = true;
            this.SendAdvise__btnSearchBatch.Click += new System.EventHandler(this.SendAdvise__btnSearchBatch_Click);
            // 
            // SendAdvise_cmbBatchTo
            // 
            this.SendAdvise_cmbBatchTo.DropDownWidth = 225;
            this.SendAdvise_cmbBatchTo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendAdvise_cmbBatchTo.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SendAdvise_cmbBatchTo.FormattingEnabled = true;
            this.SendAdvise_cmbBatchTo.IntegralHeight = false;
            this.SendAdvise_cmbBatchTo.ItemHeight = 17;
            this.SendAdvise_cmbBatchTo.Location = new System.Drawing.Point(586, 7);
            this.SendAdvise_cmbBatchTo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_cmbBatchTo.MaxDropDownItems = 10;
            this.SendAdvise_cmbBatchTo.Name = "SendAdvise_cmbBatchTo";
            this.SendAdvise_cmbBatchTo.Size = new System.Drawing.Size(218, 25);
            this.SendAdvise_cmbBatchTo.TabIndex = 60046;
            // 
            // metroLabel7
            // 
            this.metroLabel7.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel7.Enabled = false;
            this.metroLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel7.Location = new System.Drawing.Point(578, 5);
            this.metroLabel7.Name = "metroLabel7";
            this.metroLabel7.Size = new System.Drawing.Size(228, 29);
            this.metroLabel7.TabIndex = 60047;
            this.metroLabel7.Text = " ";
            this.metroLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel7.UseCustomBackColor = true;
            this.metroLabel7.UseCustomForeColor = true;
            // 
            // metroLabel8
            // 
            this.metroLabel8.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel8.Location = new System.Drawing.Point(417, 5);
            this.metroLabel8.Name = "metroLabel8";
            this.metroLabel8.Size = new System.Drawing.Size(163, 29);
            this.metroLabel8.TabIndex = 60045;
            this.metroLabel8.Text = "Batch To:";
            this.metroLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel8.UseCustomBackColor = true;
            this.metroLabel8.UseCustomForeColor = true;
            // 
            // SendAdvise_cmbBatchFrom
            // 
            this.SendAdvise_cmbBatchFrom.DropDownWidth = 225;
            this.SendAdvise_cmbBatchFrom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendAdvise_cmbBatchFrom.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SendAdvise_cmbBatchFrom.FormattingEnabled = true;
            this.SendAdvise_cmbBatchFrom.IntegralHeight = false;
            this.SendAdvise_cmbBatchFrom.ItemHeight = 17;
            this.SendAdvise_cmbBatchFrom.Location = new System.Drawing.Point(174, 6);
            this.SendAdvise_cmbBatchFrom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_cmbBatchFrom.MaxDropDownItems = 10;
            this.SendAdvise_cmbBatchFrom.Name = "SendAdvise_cmbBatchFrom";
            this.SendAdvise_cmbBatchFrom.Size = new System.Drawing.Size(218, 25);
            this.SendAdvise_cmbBatchFrom.TabIndex = 60043;
            this.SendAdvise_cmbBatchFrom.TextChanged += new System.EventHandler(this.SendAdvise_cmbBatchList_TextChanged);
            // 
            // metroLabel49
            // 
            this.metroLabel49.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel49.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel49.Enabled = false;
            this.metroLabel49.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel49.Location = new System.Drawing.Point(166, 4);
            this.metroLabel49.Name = "metroLabel49";
            this.metroLabel49.Size = new System.Drawing.Size(228, 29);
            this.metroLabel49.TabIndex = 60044;
            this.metroLabel49.Text = " ";
            this.metroLabel49.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel49.UseCustomBackColor = true;
            this.metroLabel49.UseCustomForeColor = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(5, 4);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(163, 29);
            this.metroLabel3.TabIndex = 293;
            this.metroLabel3.Text = "Batch From:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // SendAdvise_pnlParameter
            // 
            this.SendAdvise_pnlParameter.Controls.Add(this.SendAdvise_cmbAdviseType);
            this.SendAdvise_pnlParameter.Controls.Add(this.metroLabel5);
            this.SendAdvise_pnlParameter.Controls.Add(this.SendAdvise_cmbTOP);
            this.SendAdvise_pnlParameter.Controls.Add(this.metroLabel4);
            this.SendAdvise_pnlParameter.Controls.Add(this.metroLabel2);
            this.SendAdvise_pnlParameter.Controls.Add(this.SendAdvise_dtpEndDate);
            this.SendAdvise_pnlParameter.Controls.Add(this.metroLabel6);
            this.SendAdvise_pnlParameter.Controls.Add(this.SendAdvise_dtpStartDate);
            this.SendAdvise_pnlParameter.Controls.Add(this.metroLabel16);
            this.SendAdvise_pnlParameter.Controls.Add(this.metroLabel33);
            this.SendAdvise_pnlParameter.Dock = System.Windows.Forms.DockStyle.Top;
            this.SendAdvise_pnlParameter.Location = new System.Drawing.Point(3, 71);
            this.SendAdvise_pnlParameter.Name = "SendAdvise_pnlParameter";
            this.SendAdvise_pnlParameter.Size = new System.Drawing.Size(1440, 69);
            this.SendAdvise_pnlParameter.TabIndex = 324;
            // 
            // SendAdvise_cmbAdviseType
            // 
            this.SendAdvise_cmbAdviseType.DropDownWidth = 225;
            this.SendAdvise_cmbAdviseType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendAdvise_cmbAdviseType.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SendAdvise_cmbAdviseType.FormattingEnabled = true;
            this.SendAdvise_cmbAdviseType.IntegralHeight = false;
            this.SendAdvise_cmbAdviseType.ItemHeight = 17;
            this.SendAdvise_cmbAdviseType.Items.AddRange(new object[] {
            "Credit Advise",
            "Invalid Account Advise"});
            this.SendAdvise_cmbAdviseType.Location = new System.Drawing.Point(174, 11);
            this.SendAdvise_cmbAdviseType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_cmbAdviseType.MaxDropDownItems = 10;
            this.SendAdvise_cmbAdviseType.Name = "SendAdvise_cmbAdviseType";
            this.SendAdvise_cmbAdviseType.Size = new System.Drawing.Size(218, 25);
            this.SendAdvise_cmbAdviseType.TabIndex = 60047;
            this.SendAdvise_cmbAdviseType.SelectionChangeCommitted += new System.EventHandler(this.SendAdvise_cmbAdviseType_SelectionChangeCommitted);
            this.SendAdvise_cmbAdviseType.SelectedValueChanged += new System.EventHandler(this.SendAdvise_cmbAdviseType_SelectedValueChanged);
            // 
            // metroLabel5
            // 
            this.metroLabel5.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel5.Enabled = false;
            this.metroLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel5.Location = new System.Drawing.Point(166, 8);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(228, 29);
            this.metroLabel5.TabIndex = 60048;
            this.metroLabel5.Text = " ";
            this.metroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel5.UseCustomBackColor = true;
            this.metroLabel5.UseCustomForeColor = true;
            // 
            // SendAdvise_cmbTOP
            // 
            this.SendAdvise_cmbTOP.DropDownWidth = 225;
            this.SendAdvise_cmbTOP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendAdvise_cmbTOP.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SendAdvise_cmbTOP.FormattingEnabled = true;
            this.SendAdvise_cmbTOP.IntegralHeight = false;
            this.SendAdvise_cmbTOP.ItemHeight = 17;
            this.SendAdvise_cmbTOP.Location = new System.Drawing.Point(174, 38);
            this.SendAdvise_cmbTOP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_cmbTOP.MaxDropDownItems = 10;
            this.SendAdvise_cmbTOP.Name = "SendAdvise_cmbTOP";
            this.SendAdvise_cmbTOP.Size = new System.Drawing.Size(218, 25);
            this.SendAdvise_cmbTOP.TabIndex = 60045;
            // 
            // metroLabel4
            // 
            this.metroLabel4.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel4.Enabled = false;
            this.metroLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel4.Location = new System.Drawing.Point(166, 36);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(228, 29);
            this.metroLabel4.TabIndex = 60046;
            this.metroLabel4.Text = " ";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(5, 8);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(163, 29);
            this.metroLabel2.TabIndex = 293;
            this.metroLabel2.Text = "Advice Type";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // SendAdvise_dtpEndDate
            // 
            this.SendAdvise_dtpEndDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.SendAdvise_dtpEndDate.Location = new System.Drawing.Point(578, 36);
            this.SendAdvise_dtpEndDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_dtpEndDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.SendAdvise_dtpEndDate.Name = "SendAdvise_dtpEndDate";
            this.SendAdvise_dtpEndDate.Size = new System.Drawing.Size(228, 29);
            this.SendAdvise_dtpEndDate.TabIndex = 290;
            this.SendAdvise_dtpEndDate.Value = new System.DateTime(2020, 4, 30, 15, 56, 53, 0);
            // 
            // metroLabel6
            // 
            this.metroLabel6.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel6.Location = new System.Drawing.Point(417, 36);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(163, 29);
            this.metroLabel6.TabIndex = 289;
            this.metroLabel6.Text = "Tran Date End:";
            this.metroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel6.UseCustomBackColor = true;
            this.metroLabel6.UseCustomForeColor = true;
            // 
            // SendAdvise_dtpStartDate
            // 
            this.SendAdvise_dtpStartDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.SendAdvise_dtpStartDate.Location = new System.Drawing.Point(578, 8);
            this.SendAdvise_dtpStartDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SendAdvise_dtpStartDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.SendAdvise_dtpStartDate.Name = "SendAdvise_dtpStartDate";
            this.SendAdvise_dtpStartDate.Size = new System.Drawing.Size(228, 29);
            this.SendAdvise_dtpStartDate.TabIndex = 287;
            // 
            // metroLabel16
            // 
            this.metroLabel16.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel16.Location = new System.Drawing.Point(417, 8);
            this.metroLabel16.Name = "metroLabel16";
            this.metroLabel16.Size = new System.Drawing.Size(163, 29);
            this.metroLabel16.TabIndex = 285;
            this.metroLabel16.Text = "Tran Date Start:";
            this.metroLabel16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel16.UseCustomBackColor = true;
            this.metroLabel16.UseCustomForeColor = true;
            // 
            // metroLabel33
            // 
            this.metroLabel33.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel33.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel33.Location = new System.Drawing.Point(5, 36);
            this.metroLabel33.Name = "metroLabel33";
            this.metroLabel33.Size = new System.Drawing.Size(163, 29);
            this.metroLabel33.TabIndex = 288;
            this.metroLabel33.Text = "Form of Payment:";
            this.metroLabel33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel33.UseCustomBackColor = true;
            this.metroLabel33.UseCustomForeColor = true;
            // 
            // metroLink2
            // 
            this.metroLink2.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroLink2.ForeColor = System.Drawing.Color.OrangeRed;
            this.metroLink2.Location = new System.Drawing.Point(3, 50);
            this.metroLink2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.metroLink2.Name = "metroLink2";
            this.metroLink2.Size = new System.Drawing.Size(1440, 21);
            this.metroLink2.TabIndex = 323;
            this.metroLink2.Text = "Send Advice Entry Fields";
            this.metroLink2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink2.UseCustomForeColor = true;
            this.metroLink2.UseSelectable = true;
            // 
            // TransmittalMenu
            // 
            this.TransmittalMenu.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.TransmittalMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SendAdvise_btnLookUp,
            this.SendAdvise_btnRefresh,
            this.SendAdvise_btnSendRequest});
            this.TransmittalMenu.Location = new System.Drawing.Point(3, 3);
            this.TransmittalMenu.Name = "TransmittalMenu";
            this.TransmittalMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.TransmittalMenu.Size = new System.Drawing.Size(1440, 47);
            this.TransmittalMenu.TabIndex = 300;
            this.TransmittalMenu.Text = "toolStrip1";
            // 
            // SendAdvise_btnLookUp
            // 
            this.SendAdvise_btnLookUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SendAdvise_btnLookUp.Image = ((System.Drawing.Image)(resources.GetObject("SendAdvise_btnLookUp.Image")));
            this.SendAdvise_btnLookUp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.SendAdvise_btnLookUp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SendAdvise_btnLookUp.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.SendAdvise_btnLookUp.Name = "SendAdvise_btnLookUp";
            this.SendAdvise_btnLookUp.Size = new System.Drawing.Size(44, 44);
            this.SendAdvise_btnLookUp.ToolTipText = "Look Up";
            this.SendAdvise_btnLookUp.Click += new System.EventHandler(this.InvalidNotif_btnLookUp_Click);
            // 
            // SendAdvise_btnRefresh
            // 
            this.SendAdvise_btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SendAdvise_btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("SendAdvise_btnRefresh.Image")));
            this.SendAdvise_btnRefresh.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.SendAdvise_btnRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SendAdvise_btnRefresh.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.SendAdvise_btnRefresh.Name = "SendAdvise_btnRefresh";
            this.SendAdvise_btnRefresh.Size = new System.Drawing.Size(36, 44);
            this.SendAdvise_btnRefresh.ToolTipText = "Refresh";
            this.SendAdvise_btnRefresh.Click += new System.EventHandler(this.InvalidNotif_btnRefresh_Click);
            // 
            // SendAdvise_btnSendRequest
            // 
            this.SendAdvise_btnSendRequest.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SendAdvise_btnSendRequest.Image = ((System.Drawing.Image)(resources.GetObject("SendAdvise_btnSendRequest.Image")));
            this.SendAdvise_btnSendRequest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.SendAdvise_btnSendRequest.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SendAdvise_btnSendRequest.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.SendAdvise_btnSendRequest.Name = "SendAdvise_btnSendRequest";
            this.SendAdvise_btnSendRequest.Size = new System.Drawing.Size(44, 44);
            this.SendAdvise_btnSendRequest.ToolTipText = "Send Advise";
            this.SendAdvise_btnSendRequest.Click += new System.EventHandler(this.InvalidNotif_btnSendRequest_Click);
            // 
            // pnl_TabHeader
            // 
            this.pnl_TabHeader.Controls.Add(this.TabControl_Header);
            this.pnl_TabHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_TabHeader.Location = new System.Drawing.Point(48, 62);
            this.pnl_TabHeader.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_TabHeader.Name = "pnl_TabHeader";
            this.pnl_TabHeader.Size = new System.Drawing.Size(1454, 60);
            this.pnl_TabHeader.TabIndex = 137;
            // 
            // TabControl_Header
            // 
            this.TabControl_Header.BaseTabControl = this.PaymentMaintenance_BodyTab;
            this.TabControl_Header.Depth = 0;
            this.TabControl_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Header.Location = new System.Drawing.Point(0, 0);
            this.TabControl_Header.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TabControl_Header.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Header.Name = "TabControl_Header";
            this.TabControl_Header.Size = new System.Drawing.Size(1454, 60);
            this.TabControl_Header.TabIndex = 0;
            this.TabControl_Header.Text = "materialTabSelector1";
            // 
            // RightSidePanel
            // 
            this.RightSidePanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.RightSidePanel.HorizontalScrollbarBarColor = true;
            this.RightSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.HorizontalScrollbarSize = 15;
            this.RightSidePanel.Location = new System.Drawing.Point(1502, 62);
            this.RightSidePanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.RightSidePanel.Name = "RightSidePanel";
            this.RightSidePanel.Size = new System.Drawing.Size(48, 756);
            this.RightSidePanel.TabIndex = 136;
            this.RightSidePanel.VerticalScrollbarBarColor = true;
            this.RightSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.VerticalScrollbarSize = 14;
            // 
            // LeftSidePanel
            // 
            this.LeftSidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.LeftSidePanel.HorizontalScrollbarBarColor = true;
            this.LeftSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.HorizontalScrollbarSize = 15;
            this.LeftSidePanel.Location = new System.Drawing.Point(0, 62);
            this.LeftSidePanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.LeftSidePanel.Name = "LeftSidePanel";
            this.LeftSidePanel.Size = new System.Drawing.Size(48, 756);
            this.LeftSidePanel.TabIndex = 135;
            this.LeftSidePanel.VerticalScrollbarBarColor = true;
            this.LeftSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.VerticalScrollbarSize = 14;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.pnlSeperator);
            this.HeaderPanel.Controls.Add(this.btnbk1);
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 15;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(1550, 62);
            this.HeaderPanel.TabIndex = 130;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 14;
            // 
            // pnlSeperator
            // 
            this.pnlSeperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSeperator.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlSeperator.HorizontalScrollbarBarColor = true;
            this.pnlSeperator.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlSeperator.HorizontalScrollbarSize = 15;
            this.pnlSeperator.Location = new System.Drawing.Point(3, 5);
            this.pnlSeperator.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnlSeperator.Name = "pnlSeperator";
            this.pnlSeperator.Size = new System.Drawing.Size(1542, 7);
            this.pnlSeperator.TabIndex = 4;
            this.pnlSeperator.UseCustomBackColor = true;
            this.pnlSeperator.VerticalScrollbarBarColor = true;
            this.pnlSeperator.VerticalScrollbarHighlightOnWheel = false;
            this.pnlSeperator.VerticalScrollbarSize = 14;
            // 
            // btnbk1
            // 
            this.btnbk1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(1413, 9);
            this.btnbk1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btnbk1.Name = "btnbk1";
            this.btnbk1.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btnbk1.NoFocusImage")));
            this.btnbk1.Size = new System.Drawing.Size(133, 64);
            this.btnbk1.TabIndex = 2;
            this.btnbk1.Text = "Back";
            this.btnbk1.UseCustomBackColor = true;
            this.btnbk1.UseSelectable = true;
            this.btnbk1.Click += new System.EventHandler(this.btnbk1_Click);
            // 
            // metroLabel1
            // 
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.metroLabel1.Location = new System.Drawing.Point(24, 9);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(296, 64);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "&PAYMENT MAINTENANCE";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // pnlPaymentMaintenance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlPaymentMainPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlPaymentMaintenance";
            this.Size = new System.Drawing.Size(1550, 818);
            this.Tag = "Payment Posting";
            this.Load += new System.EventHandler(this.pnlPaymentMaintenance_Load);
            this.pnlPaymentMainPanel.ResumeLayout(false);
            this.PaymentMaintenance_BodyTab.ResumeLayout(false);
            this.tab_CheckUpdate.ResumeLayout(false);
            this.panel24.ResumeLayout(false);
            this.panel30.ResumeLayout(false);
            this.panel31.ResumeLayout(false);
            this.ICR_pnlCheckUploadedTotal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ICR_dgvCheckResult)).EndInit();
            this.panel42.ResumeLayout(false);
            this.panel43.ResumeLayout(false);
            this.panel44.ResumeLayout(false);
            this.panel45.ResumeLayout(false);
            this.panel45.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tab_posting.ResumeLayout(false);
            this.PostingPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Posting_dgv_PaymentPosting)).EndInit();
            this.panel21.ResumeLayout(false);
            this.panel22.ResumeLayout(false);
            this.Posting_pnlSearchByFOP.ResumeLayout(false);
            this.Posting_pnlSearchByDate.ResumeLayout(false);
            this.Posting_pnlPostingLabel.ResumeLayout(false);
            this.pnl_PostingTools.ResumeLayout(false);
            this.pnl_PostingTools.PerformLayout();
            this.PostingPaymentMenu.ResumeLayout(false);
            this.PostingPaymentMenu.PerformLayout();
            this.tabCreditAdvice.ResumeLayout(false);
            this.tabCreditAdvice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SendAdvise_dgvPaymentList)).EndInit();
            this.panel2.ResumeLayout(false);
            this.SendAdvise_pnlSearchAPVNo.ResumeLayout(false);
            this.SendAdvise_pnlBatchList.ResumeLayout(false);
            this.SendAdvise_pnlParameter.ResumeLayout(false);
            this.TransmittalMenu.ResumeLayout(false);
            this.TransmittalMenu.PerformLayout();
            this.pnl_TabHeader.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnlPaymentMainPanel;
        private System.Windows.Forms.Panel pnl_TabHeader;
        private MaterialSkin.Controls.MaterialTabSelector TabControl_Header;
        private MetroFramework.Controls.MetroPanel RightSidePanel;
        private MetroFramework.Controls.MetroPanel LeftSidePanel;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel pnlSeperator;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MaterialSkin.Controls.MaterialTabControl PaymentMaintenance_BodyTab;
        private System.Windows.Forms.TabPage tab_CheckUpdate;
        private System.Windows.Forms.Panel panel24;
        private System.Windows.Forms.Panel panel30;
        private System.Windows.Forms.Panel panel31;
        private System.Windows.Forms.Panel ICR_pnlCheckUploadedTotal;
        private System.Windows.Forms.Label ICR_lblUploadedChecksTotal;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel42;
        private System.Windows.Forms.Panel panel43;
        private System.Windows.Forms.Panel panel44;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel panel45;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton ICR_btnRefResh;
        private System.Windows.Forms.ToolStrip miniToolStrip;
        private System.ComponentModel.BackgroundWorker BGWorker_LookUp;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.ComponentModel.BackgroundWorker BGWorker_Posting;
        private System.ComponentModel.BackgroundWorker BGWorker_Upload;
        private System.Windows.Forms.TabPage tab_posting;
        private System.Windows.Forms.Panel PostingPanel;
        private System.Windows.Forms.Panel Posting_pnlSearchByDate;
        private MetroFramework.Controls.MetroDateTime Posting_dtpEndDate;
        private MetroFramework.Controls.MetroLabel metroLabel23;
        private MetroFramework.Controls.MetroDateTime Posting_dtpStartDate;
        private MetroFramework.Controls.MetroLabel metroLabel27;
        private System.Windows.Forms.Panel Posting_pnlPostingLabel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel pnl_PostingTools;
        private System.Windows.Forms.ToolStrip PostingPaymentMenu;
        private System.Windows.Forms.ToolStripButton Posting_btnPost;
        private System.Windows.Forms.ToolStripButton Posting_btn_Refresh;
        private System.Windows.Forms.Label ICR_lblUpdatingCheckResult;
        private System.Windows.Forms.DataGridView ICR_dgvCheckResult;
        private System.Windows.Forms.Label ICR_lblFailedChecksTotal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label ICR_lblSuccessChecksTotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabCreditAdvice;
        private System.Windows.Forms.ToolStrip TransmittalMenu;
        private System.Windows.Forms.ToolStripButton SendAdvise_btnSendRequest;
        private System.Windows.Forms.ToolStripButton SendAdvise_btnRefresh;
        private System.Windows.Forms.ToolStripButton SendAdvise_btnLookUp;
        private MetroFramework.Controls.MetroLink metroLink2;
        private System.Windows.Forms.Panel SendAdvise_pnlParameter;
        private MetroFramework.Controls.MetroDateTime SendAdvise_dtpEndDate;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private MetroFramework.Controls.MetroDateTime SendAdvise_dtpStartDate;
        private MetroFramework.Controls.MetroLabel metroLabel16;
        private MetroFramework.Controls.MetroLabel metroLabel33;
        private System.Windows.Forms.Panel SendAdvise_pnlSearchAPVNo;
        private MetroFramework.Controls.MetroTextBox SendAdvise_txtSearchInGrid;
        private MetroFramework.Controls.MetroLink SendAdvise_lblListInfo;
        private System.Windows.Forms.Panel Posting_pnlSearchByFOP;
        private MetroFramework.Controls.MetroComboBox Posting_cmbTOP;
        private MetroFramework.Controls.MetroLabel metroLabel34;
        private System.Windows.Forms.Panel panel21;
        private System.Windows.Forms.Label Posting_lblTotalAmount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel22;
        private System.Windows.Forms.Label Posting_lblTotalSelectedRows;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button Posting_SearchPostedPayment;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView Posting_dgv_PaymentPosting;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private System.Windows.Forms.Panel SendAdvise_pnlBatchList;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private System.Windows.Forms.ComboBox SendAdvise_cmbBatchFrom;
        private MetroFramework.Controls.MetroLabel metroLabel49;
        private System.Windows.Forms.ComboBox SendAdvise_cmbAdviseType;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private System.Windows.Forms.ComboBox SendAdvise_cmbTOP;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label SendAdvise_lblTotal;
        private System.Windows.Forms.DataGridView SendAdvise_dgvPaymentList;
        private System.Windows.Forms.ComboBox SendAdvise_cmbBatchTo;
        private MetroFramework.Controls.MetroLabel metroLabel7;
        private MetroFramework.Controls.MetroLabel metroLabel8;
        private System.Windows.Forms.Button SendAdvise__btnSearchBatch;
        private System.Windows.Forms.ComboBox SendAdvise_cmbTerritory;
        private MetroFramework.Controls.MetroLabel metroLabel9;
        private MetroFramework.Controls.MetroLabel metroLabel10;
        private System.Windows.Forms.DataGridViewCheckBoxColumn SendAdvise_ColChk;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColBatchNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColPaymentNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColType;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColVendorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColCheckNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColDeptCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn SendAdvise_ColContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Territory;
        private MetroFramework.Controls.MetroTextBox ICR_txtUploadExcel;
        private MetroFramework.Controls.MetroLabel metroLabel42;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ICR_cmbUploadType;
        private MetroFramework.Controls.MetroLabel metroLabel12;
        private MetroFramework.Controls.MetroLabel metroLabel11;
        private System.Windows.Forms.ToolStripDropDownButton ICR_btnDlLoader;
        private System.Windows.Forms.ToolStripMenuItem tsmenu_DlTemplate;
    }
}
