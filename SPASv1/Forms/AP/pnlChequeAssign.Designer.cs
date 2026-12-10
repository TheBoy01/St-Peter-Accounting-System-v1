namespace SPASv1.Forms.AP
{
    partial class pnlChequeAssign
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlChequeAssign));
            this.BgWorker = new System.ComponentModel.BackgroundWorker();
            this.pnlChequeAssignMainPanel = new System.Windows.Forms.Panel();
            this.tab_CheckAssign = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_Assign = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.AssignChk_dgvChequeAssignList = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.CheckAssignTS = new System.Windows.Forms.ToolStrip();
            this.AssignChk_btnClear = new System.Windows.Forms.ToolStripButton();
            this.AssignChk_btnSave = new System.Windows.Forms.ToolStripButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.AssignChk_txtBankAcctNo = new MetroFramework.Controls.MetroTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Assign_pnlChequeForm = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.AssignChk_txtBooletQty = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.AssignChk_txtChkStart = new MetroFramework.Controls.MetroTextBox();
            this.AssignChk_lblBankCode = new System.Windows.Forms.Label();
            this.AssignChk_lblListOfCheque = new System.Windows.Forms.Label();
            this.tab_TrackingNo = new System.Windows.Forms.TabPage();
            this.UploadTrackNo_lblPaymentNo = new System.Windows.Forms.Label();
            this.UploadTrackNo_lblTrackingNo = new System.Windows.Forms.Label();
            this.ICR_lblUpdatingCheckResult = new System.Windows.Forms.Label();
            this.panel43 = new System.Windows.Forms.Panel();
            this.TrackingNo_txtUpload = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel42 = new MetroFramework.Controls.MetroLabel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.BatchUploadTSMenu = new System.Windows.Forms.ToolStrip();
            this.TrackNo_btnDlLoader = new System.Windows.Forms.ToolStripDropDownButton();
            this.tsmenu_DlTrackingNoTemplate = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmenu_TrackingNoRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.pnl_TabHeader = new System.Windows.Forms.Panel();
            this.TabControl_Header = new MaterialSkin.Controls.MaterialTabSelector();
            this.RightSidePanel = new MetroFramework.Controls.MetroPanel();
            this.LeftSidePanel = new MetroFramework.Controls.MetroPanel();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.pnlSeperator = new MetroFramework.Controls.MetroPanel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.TrackNo_btnRefresh = new System.Windows.Forms.ToolStripButton();
            this.pnlChequeAssignMainPanel.SuspendLayout();
            this.tab_CheckAssign.SuspendLayout();
            this.tab_Assign.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AssignChk_dgvChequeAssignList)).BeginInit();
            this.CheckAssignTS.SuspendLayout();
            this.panel1.SuspendLayout();
            this.Assign_pnlChequeForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AssignChk_txtBooletQty)).BeginInit();
            this.tab_TrackingNo.SuspendLayout();
            this.panel43.SuspendLayout();
            this.panel5.SuspendLayout();
            this.BatchUploadTSMenu.SuspendLayout();
            this.pnl_TabHeader.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // BgWorker
            // 
            this.BgWorker.WorkerReportsProgress = true;
            this.BgWorker.WorkerSupportsCancellation = true;
            this.BgWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BgWorker_DoWork);
            this.BgWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BgWorker_ProgressChanged);
            this.BgWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BgWorker_RunWorkerCompleted);
            // 
            // pnlChequeAssignMainPanel
            // 
            this.pnlChequeAssignMainPanel.Controls.Add(this.tab_CheckAssign);
            this.pnlChequeAssignMainPanel.Controls.Add(this.pnl_TabHeader);
            this.pnlChequeAssignMainPanel.Controls.Add(this.RightSidePanel);
            this.pnlChequeAssignMainPanel.Controls.Add(this.LeftSidePanel);
            this.pnlChequeAssignMainPanel.Controls.Add(this.HeaderPanel);
            this.pnlChequeAssignMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChequeAssignMainPanel.Location = new System.Drawing.Point(0, 0);
            this.pnlChequeAssignMainPanel.Name = "pnlChequeAssignMainPanel";
            this.pnlChequeAssignMainPanel.Size = new System.Drawing.Size(1329, 665);
            this.pnlChequeAssignMainPanel.TabIndex = 0;
            // 
            // tab_CheckAssign
            // 
            this.tab_CheckAssign.Controls.Add(this.tab_Assign);
            this.tab_CheckAssign.Controls.Add(this.tab_TrackingNo);
            this.tab_CheckAssign.Depth = 0;
            this.tab_CheckAssign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_CheckAssign.Location = new System.Drawing.Point(41, 99);
            this.tab_CheckAssign.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_CheckAssign.MouseState = MaterialSkin.MouseState.HOVER;
            this.tab_CheckAssign.Name = "tab_CheckAssign";
            this.tab_CheckAssign.SelectedIndex = 0;
            this.tab_CheckAssign.Size = new System.Drawing.Size(1247, 566);
            this.tab_CheckAssign.TabIndex = 138;
            // 
            // tab_Assign
            // 
            this.tab_Assign.Controls.Add(this.tableLayoutPanel1);
            this.tab_Assign.Location = new System.Drawing.Point(4, 25);
            this.tab_Assign.Name = "tab_Assign";
            this.tab_Assign.Padding = new System.Windows.Forms.Padding(3);
            this.tab_Assign.Size = new System.Drawing.Size(1239, 537);
            this.tab_Assign.TabIndex = 5;
            this.tab_Assign.Text = "Assigning";
            this.tab_Assign.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.AssignChk_dgvChequeAssignList, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.CheckAssignTS, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.AssignChk_lblListOfCheque, 0, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1233, 531);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // AssignChk_dgvChequeAssignList
            // 
            this.AssignChk_dgvChequeAssignList.AllowUserToAddRows = false;
            this.AssignChk_dgvChequeAssignList.AllowUserToDeleteRows = false;
            this.AssignChk_dgvChequeAssignList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.AssignChk_dgvChequeAssignList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.AssignChk_dgvChequeAssignList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.AssignChk_dgvChequeAssignList.BackgroundColor = System.Drawing.Color.White;
            this.AssignChk_dgvChequeAssignList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.AssignChk_dgvChequeAssignList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.AssignChk_dgvChequeAssignList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.AssignChk_dgvChequeAssignList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.AssignChk_dgvChequeAssignList.ColumnHeadersHeight = 30;
            this.AssignChk_dgvChequeAssignList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.AssignChk_dgvChequeAssignList.DefaultCellStyle = dataGridViewCellStyle3;
            this.AssignChk_dgvChequeAssignList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AssignChk_dgvChequeAssignList.EnableHeadersVisualStyles = false;
            this.AssignChk_dgvChequeAssignList.Location = new System.Drawing.Point(3, 189);
            this.AssignChk_dgvChequeAssignList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.AssignChk_dgvChequeAssignList.MultiSelect = false;
            this.AssignChk_dgvChequeAssignList.Name = "AssignChk_dgvChequeAssignList";
            this.AssignChk_dgvChequeAssignList.ReadOnly = true;
            this.AssignChk_dgvChequeAssignList.RowHeadersVisible = false;
            this.AssignChk_dgvChequeAssignList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.AssignChk_dgvChequeAssignList.Size = new System.Drawing.Size(1227, 338);
            this.AssignChk_dgvChequeAssignList.TabIndex = 328;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Left;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.OrangeRed;
            this.label2.Location = new System.Drawing.Point(3, 50);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(183, 20);
            this.label2.TabIndex = 320;
            this.label2.Text = "Assign Cheque Parameters";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CheckAssignTS
            // 
            this.CheckAssignTS.AutoSize = false;
            this.CheckAssignTS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CheckAssignTS.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.CheckAssignTS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AssignChk_btnClear,
            this.AssignChk_btnSave});
            this.CheckAssignTS.Location = new System.Drawing.Point(0, 0);
            this.CheckAssignTS.Name = "CheckAssignTS";
            this.CheckAssignTS.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.CheckAssignTS.Size = new System.Drawing.Size(1233, 50);
            this.CheckAssignTS.TabIndex = 299;
            this.CheckAssignTS.Text = "toolStrip1";
            // 
            // AssignChk_btnClear
            // 
            this.AssignChk_btnClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.AssignChk_btnClear.Image = ((System.Drawing.Image)(resources.GetObject("AssignChk_btnClear.Image")));
            this.AssignChk_btnClear.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.AssignChk_btnClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.AssignChk_btnClear.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.AssignChk_btnClear.Name = "AssignChk_btnClear";
            this.AssignChk_btnClear.Size = new System.Drawing.Size(36, 47);
            this.AssignChk_btnClear.ToolTipText = "Clear";
            this.AssignChk_btnClear.Click += new System.EventHandler(this.AssignChk_btnClear_Click);
            // 
            // AssignChk_btnSave
            // 
            this.AssignChk_btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.AssignChk_btnSave.Image = ((System.Drawing.Image)(resources.GetObject("AssignChk_btnSave.Image")));
            this.AssignChk_btnSave.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.AssignChk_btnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.AssignChk_btnSave.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.AssignChk_btnSave.Name = "AssignChk_btnSave";
            this.AssignChk_btnSave.Size = new System.Drawing.Size(44, 47);
            this.AssignChk_btnSave.ToolTipText = "Assign Cheque No.";
            this.AssignChk_btnSave.Click += new System.EventHandler(this.AssignChk_btnSave_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.AssignChk_txtBankAcctNo);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Assign_pnlChequeForm);
            this.panel1.Controls.Add(this.AssignChk_lblBankCode);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 73);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1227, 89);
            this.panel1.TabIndex = 300;
            // 
            // AssignChk_txtBankAcctNo
            // 
            // 
            // 
            // 
            this.AssignChk_txtBankAcctNo.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AssignChk_txtBankAcctNo.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.AssignChk_txtBankAcctNo.CustomButton.Location = new System.Drawing.Point(400, 2);
            this.AssignChk_txtBankAcctNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AssignChk_txtBankAcctNo.CustomButton.Name = "";
            this.AssignChk_txtBankAcctNo.CustomButton.Size = new System.Drawing.Size(25, 25);
            this.AssignChk_txtBankAcctNo.CustomButton.Style = MetroFramework.MetroColorStyle.Orange;
            this.AssignChk_txtBankAcctNo.CustomButton.TabIndex = 1;
            this.AssignChk_txtBankAcctNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.AssignChk_txtBankAcctNo.CustomButton.UseSelectable = true;
            this.AssignChk_txtBankAcctNo.CustomButton.Visible = false;
            this.AssignChk_txtBankAcctNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.AssignChk_txtBankAcctNo.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.AssignChk_txtBankAcctNo.Lines = new string[0];
            this.AssignChk_txtBankAcctNo.Location = new System.Drawing.Point(127, 17);
            this.AssignChk_txtBankAcctNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.AssignChk_txtBankAcctNo.MaxLength = 32767;
            this.AssignChk_txtBankAcctNo.Name = "AssignChk_txtBankAcctNo";
            this.AssignChk_txtBankAcctNo.PasswordChar = '\0';
            this.AssignChk_txtBankAcctNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.AssignChk_txtBankAcctNo.SelectedText = "";
            this.AssignChk_txtBankAcctNo.SelectionLength = 0;
            this.AssignChk_txtBankAcctNo.SelectionStart = 0;
            this.AssignChk_txtBankAcctNo.ShortcutsEnabled = true;
            this.AssignChk_txtBankAcctNo.ShowClearButton = true;
            this.AssignChk_txtBankAcctNo.Size = new System.Drawing.Size(428, 30);
            this.AssignChk_txtBankAcctNo.TabIndex = 60043;
            this.AssignChk_txtBankAcctNo.Tag = "InvoiceBatchUploadExcelFile";
            this.AssignChk_txtBankAcctNo.UseSelectable = true;
            this.AssignChk_txtBankAcctNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.AssignChk_txtBankAcctNo.WaterMarkFont = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AssignChk_txtBankAcctNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Assign_txtBankAcctNo_KeyDown);
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(9, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 30);
            this.label3.TabIndex = 60044;
            this.label3.Text = "Bank Account No.";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Assign_pnlChequeForm
            // 
            this.Assign_pnlChequeForm.Controls.Add(this.label1);
            this.Assign_pnlChequeForm.Controls.Add(this.AssignChk_txtBooletQty);
            this.Assign_pnlChequeForm.Controls.Add(this.label14);
            this.Assign_pnlChequeForm.Controls.Add(this.AssignChk_txtChkStart);
            this.Assign_pnlChequeForm.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Assign_pnlChequeForm.Location = new System.Drawing.Point(0, 49);
            this.Assign_pnlChequeForm.Name = "Assign_pnlChequeForm";
            this.Assign_pnlChequeForm.Size = new System.Drawing.Size(1227, 40);
            this.Assign_pnlChequeForm.TabIndex = 60042;
            this.Assign_pnlChequeForm.Visible = false;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(293, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 31);
            this.label1.TabIndex = 60042;
            this.label1.Text = "Booklet Quantity:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AssignChk_txtBooletQty
            // 
            this.AssignChk_txtBooletQty.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AssignChk_txtBooletQty.Location = new System.Drawing.Point(405, 5);
            this.AssignChk_txtBooletQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.AssignChk_txtBooletQty.Name = "AssignChk_txtBooletQty";
            this.AssignChk_txtBooletQty.Size = new System.Drawing.Size(150, 31);
            this.AssignChk_txtBooletQty.TabIndex = 60046;
            this.AssignChk_txtBooletQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label14
            // 
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(9, 5);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(119, 30);
            this.label14.TabIndex = 60040;
            this.label14.Text = "Cheque No Start:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AssignChk_txtChkStart
            // 
            // 
            // 
            // 
            this.AssignChk_txtChkStart.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AssignChk_txtChkStart.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.AssignChk_txtChkStart.CustomButton.Location = new System.Drawing.Point(123, 2);
            this.AssignChk_txtChkStart.CustomButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.AssignChk_txtChkStart.CustomButton.Name = "";
            this.AssignChk_txtChkStart.CustomButton.Size = new System.Drawing.Size(25, 25);
            this.AssignChk_txtChkStart.CustomButton.Style = MetroFramework.MetroColorStyle.Orange;
            this.AssignChk_txtChkStart.CustomButton.TabIndex = 1;
            this.AssignChk_txtChkStart.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.AssignChk_txtChkStart.CustomButton.UseSelectable = true;
            this.AssignChk_txtChkStart.CustomButton.Visible = false;
            this.AssignChk_txtChkStart.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.AssignChk_txtChkStart.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.AssignChk_txtChkStart.Lines = new string[0];
            this.AssignChk_txtChkStart.Location = new System.Drawing.Point(127, 5);
            this.AssignChk_txtChkStart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.AssignChk_txtChkStart.MaxLength = 32767;
            this.AssignChk_txtChkStart.Name = "AssignChk_txtChkStart";
            this.AssignChk_txtChkStart.PasswordChar = '\0';
            this.AssignChk_txtChkStart.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.AssignChk_txtChkStart.SelectedText = "";
            this.AssignChk_txtChkStart.SelectionLength = 0;
            this.AssignChk_txtChkStart.SelectionStart = 0;
            this.AssignChk_txtChkStart.ShortcutsEnabled = true;
            this.AssignChk_txtChkStart.ShowClearButton = true;
            this.AssignChk_txtChkStart.Size = new System.Drawing.Size(151, 30);
            this.AssignChk_txtChkStart.TabIndex = 60044;
            this.AssignChk_txtChkStart.Tag = "InvoiceBatchUploadExcelFile";
            this.AssignChk_txtChkStart.UseSelectable = true;
            this.AssignChk_txtChkStart.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.AssignChk_txtChkStart.WaterMarkFont = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AssignChk_txtChkStart.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AssignChk_txtChkStart_KeyDown);
            this.AssignChk_txtChkStart.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.AssignChk_txtChkStart_KeyPress);
            // 
            // AssignChk_lblBankCode
            // 
            this.AssignChk_lblBankCode.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AssignChk_lblBankCode.ForeColor = System.Drawing.Color.OrangeRed;
            this.AssignChk_lblBankCode.Location = new System.Drawing.Point(127, 0);
            this.AssignChk_lblBankCode.Name = "AssignChk_lblBankCode";
            this.AssignChk_lblBankCode.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.AssignChk_lblBankCode.Size = new System.Drawing.Size(1097, 20);
            this.AssignChk_lblBankCode.TabIndex = 60045;
            this.AssignChk_lblBankCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AssignChk_lblListOfCheque
            // 
            this.AssignChk_lblListOfCheque.Dock = System.Windows.Forms.DockStyle.Left;
            this.AssignChk_lblListOfCheque.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AssignChk_lblListOfCheque.ForeColor = System.Drawing.Color.OrangeRed;
            this.AssignChk_lblListOfCheque.Location = new System.Drawing.Point(3, 165);
            this.AssignChk_lblListOfCheque.Name = "AssignChk_lblListOfCheque";
            this.AssignChk_lblListOfCheque.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.AssignChk_lblListOfCheque.Size = new System.Drawing.Size(183, 20);
            this.AssignChk_lblListOfCheque.TabIndex = 321;
            this.AssignChk_lblListOfCheque.Text = "List of Active Cheque No.";
            this.AssignChk_lblListOfCheque.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AssignChk_lblListOfCheque.Visible = false;
            // 
            // tab_TrackingNo
            // 
            this.tab_TrackingNo.Controls.Add(this.UploadTrackNo_lblPaymentNo);
            this.tab_TrackingNo.Controls.Add(this.UploadTrackNo_lblTrackingNo);
            this.tab_TrackingNo.Controls.Add(this.ICR_lblUpdatingCheckResult);
            this.tab_TrackingNo.Controls.Add(this.panel43);
            this.tab_TrackingNo.Controls.Add(this.panel5);
            this.tab_TrackingNo.Controls.Add(this.BatchUploadTSMenu);
            this.tab_TrackingNo.Location = new System.Drawing.Point(4, 25);
            this.tab_TrackingNo.Name = "tab_TrackingNo";
            this.tab_TrackingNo.Padding = new System.Windows.Forms.Padding(3);
            this.tab_TrackingNo.Size = new System.Drawing.Size(1239, 537);
            this.tab_TrackingNo.TabIndex = 7;
            this.tab_TrackingNo.Text = "Upload Tracking No";
            this.tab_TrackingNo.UseVisualStyleBackColor = true;
            // 
            // UploadTrackNo_lblPaymentNo
            // 
            this.UploadTrackNo_lblPaymentNo.AutoSize = true;
            this.UploadTrackNo_lblPaymentNo.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UploadTrackNo_lblPaymentNo.Location = new System.Drawing.Point(15, 186);
            this.UploadTrackNo_lblPaymentNo.Name = "UploadTrackNo_lblPaymentNo";
            this.UploadTrackNo_lblPaymentNo.Size = new System.Drawing.Size(0, 21);
            this.UploadTrackNo_lblPaymentNo.TabIndex = 60043;
            // 
            // UploadTrackNo_lblTrackingNo
            // 
            this.UploadTrackNo_lblTrackingNo.AutoSize = true;
            this.UploadTrackNo_lblTrackingNo.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UploadTrackNo_lblTrackingNo.Location = new System.Drawing.Point(15, 144);
            this.UploadTrackNo_lblTrackingNo.Name = "UploadTrackNo_lblTrackingNo";
            this.UploadTrackNo_lblTrackingNo.Size = new System.Drawing.Size(0, 21);
            this.UploadTrackNo_lblTrackingNo.TabIndex = 60042;
            // 
            // ICR_lblUpdatingCheckResult
            // 
            this.ICR_lblUpdatingCheckResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.ICR_lblUpdatingCheckResult.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ICR_lblUpdatingCheckResult.ForeColor = System.Drawing.Color.OrangeRed;
            this.ICR_lblUpdatingCheckResult.Location = new System.Drawing.Point(3, 103);
            this.ICR_lblUpdatingCheckResult.Name = "ICR_lblUpdatingCheckResult";
            this.ICR_lblUpdatingCheckResult.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.ICR_lblUpdatingCheckResult.Size = new System.Drawing.Size(1233, 23);
            this.ICR_lblUpdatingCheckResult.TabIndex = 60040;
            this.ICR_lblUpdatingCheckResult.Text = "Upload Result";
            this.ICR_lblUpdatingCheckResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ICR_lblUpdatingCheckResult.Visible = false;
            // 
            // panel43
            // 
            this.panel43.Controls.Add(this.TrackingNo_txtUpload);
            this.panel43.Controls.Add(this.metroLabel42);
            this.panel43.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel43.Location = new System.Drawing.Point(3, 69);
            this.panel43.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel43.Name = "panel43";
            this.panel43.Size = new System.Drawing.Size(1233, 34);
            this.panel43.TabIndex = 60041;
            // 
            // TrackingNo_txtUpload
            // 
            // 
            // 
            // 
            this.TrackingNo_txtUpload.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TrackingNo_txtUpload.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image2")));
            this.TrackingNo_txtUpload.CustomButton.Location = new System.Drawing.Point(358, 2);
            this.TrackingNo_txtUpload.CustomButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TrackingNo_txtUpload.CustomButton.Name = "";
            this.TrackingNo_txtUpload.CustomButton.Size = new System.Drawing.Size(29, 29);
            this.TrackingNo_txtUpload.CustomButton.Style = MetroFramework.MetroColorStyle.Orange;
            this.TrackingNo_txtUpload.CustomButton.TabIndex = 1;
            this.TrackingNo_txtUpload.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.TrackingNo_txtUpload.CustomButton.UseSelectable = true;
            this.TrackingNo_txtUpload.Dock = System.Windows.Forms.DockStyle.Left;
            this.TrackingNo_txtUpload.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.TrackingNo_txtUpload.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.TrackingNo_txtUpload.Lines = new string[0];
            this.TrackingNo_txtUpload.Location = new System.Drawing.Point(90, 0);
            this.TrackingNo_txtUpload.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TrackingNo_txtUpload.MaxLength = 32767;
            this.TrackingNo_txtUpload.Name = "TrackingNo_txtUpload";
            this.TrackingNo_txtUpload.PasswordChar = '\0';
            this.TrackingNo_txtUpload.PromptText = "Click to Select Excel File";
            this.TrackingNo_txtUpload.ReadOnly = true;
            this.TrackingNo_txtUpload.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.TrackingNo_txtUpload.SelectedText = "";
            this.TrackingNo_txtUpload.SelectionLength = 0;
            this.TrackingNo_txtUpload.SelectionStart = 0;
            this.TrackingNo_txtUpload.ShortcutsEnabled = true;
            this.TrackingNo_txtUpload.ShowButton = true;
            this.TrackingNo_txtUpload.ShowClearButton = true;
            this.TrackingNo_txtUpload.Size = new System.Drawing.Size(390, 34);
            this.TrackingNo_txtUpload.TabIndex = 60054;
            this.TrackingNo_txtUpload.Tag = "InvoiceDetails";
            this.TrackingNo_txtUpload.UseSelectable = true;
            this.TrackingNo_txtUpload.WaterMark = "Click to Select Excel File";
            this.TrackingNo_txtUpload.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.TrackingNo_txtUpload.WaterMarkFont = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TrackingNo_txtUpload.ButtonClick += new MetroFramework.Controls.MetroTextBox.ButClick(this.TrackingNo_txtUpload_ButtonClick);
            this.TrackingNo_txtUpload.Click += new System.EventHandler(this.TrackingNo_txtUpload_Click);
            // 
            // metroLabel42
            // 
            this.metroLabel42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel42.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel42.Location = new System.Drawing.Point(0, 0);
            this.metroLabel42.Name = "metroLabel42";
            this.metroLabel42.Size = new System.Drawing.Size(90, 34);
            this.metroLabel42.TabIndex = 60052;
            this.metroLabel42.Text = "Upload File:";
            this.metroLabel42.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.label4);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(3, 48);
            this.panel5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1233, 21);
            this.panel5.TabIndex = 60039;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Left;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.OrangeRed;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(192, 21);
            this.label4.TabIndex = 319;
            this.label4.Text = "Cheque Tracking No. Upload";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BatchUploadTSMenu
            // 
            this.BatchUploadTSMenu.AutoSize = false;
            this.BatchUploadTSMenu.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.BatchUploadTSMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TrackNo_btnDlLoader,
            this.TrackNo_btnRefresh});
            this.BatchUploadTSMenu.Location = new System.Drawing.Point(3, 3);
            this.BatchUploadTSMenu.Name = "BatchUploadTSMenu";
            this.BatchUploadTSMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.BatchUploadTSMenu.Size = new System.Drawing.Size(1233, 45);
            this.BatchUploadTSMenu.TabIndex = 300;
            this.BatchUploadTSMenu.Text = "toolStrip1";
            // 
            // TrackNo_btnDlLoader
            // 
            this.TrackNo_btnDlLoader.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TrackNo_btnDlLoader.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmenu_DlTrackingNoTemplate,
            this.tsmenu_TrackingNoRpt});
            this.TrackNo_btnDlLoader.Image = ((System.Drawing.Image)(resources.GetObject("TrackNo_btnDlLoader.Image")));
            this.TrackNo_btnDlLoader.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.TrackNo_btnDlLoader.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TrackNo_btnDlLoader.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.TrackNo_btnDlLoader.Name = "TrackNo_btnDlLoader";
            this.TrackNo_btnDlLoader.Size = new System.Drawing.Size(53, 42);
            this.TrackNo_btnDlLoader.ToolTipText = "Tracking No. Report";
            // 
            // tsmenu_DlTrackingNoTemplate
            // 
            this.tsmenu_DlTrackingNoTemplate.Name = "tsmenu_DlTrackingNoTemplate";
            this.tsmenu_DlTrackingNoTemplate.Size = new System.Drawing.Size(179, 22);
            this.tsmenu_DlTrackingNoTemplate.Text = "Download Template";
            this.tsmenu_DlTrackingNoTemplate.Click += new System.EventHandler(this.tsmenu_DlTrackingNoTemplate_Click);
            // 
            // tsmenu_TrackingNoRpt
            // 
            this.tsmenu_TrackingNoRpt.Name = "tsmenu_TrackingNoRpt";
            this.tsmenu_TrackingNoRpt.Size = new System.Drawing.Size(179, 22);
            this.tsmenu_TrackingNoRpt.Text = "Tracking No. Report";
            this.tsmenu_TrackingNoRpt.Click += new System.EventHandler(this.tsmenu_TrackingNoRpt_Click);
            // 
            // pnl_TabHeader
            // 
            this.pnl_TabHeader.Controls.Add(this.TabControl_Header);
            this.pnl_TabHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_TabHeader.Location = new System.Drawing.Point(41, 50);
            this.pnl_TabHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_TabHeader.Name = "pnl_TabHeader";
            this.pnl_TabHeader.Size = new System.Drawing.Size(1247, 49);
            this.pnl_TabHeader.TabIndex = 140;
            // 
            // TabControl_Header
            // 
            this.TabControl_Header.BaseTabControl = this.tab_CheckAssign;
            this.TabControl_Header.Depth = 0;
            this.TabControl_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Header.Location = new System.Drawing.Point(0, 0);
            this.TabControl_Header.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TabControl_Header.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Header.Name = "TabControl_Header";
            this.TabControl_Header.Size = new System.Drawing.Size(1247, 49);
            this.TabControl_Header.TabIndex = 0;
            this.TabControl_Header.Text = "materialTabSelector1";
            // 
            // RightSidePanel
            // 
            this.RightSidePanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.RightSidePanel.HorizontalScrollbarBarColor = true;
            this.RightSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.HorizontalScrollbarSize = 12;
            this.RightSidePanel.Location = new System.Drawing.Point(1288, 50);
            this.RightSidePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.RightSidePanel.Name = "RightSidePanel";
            this.RightSidePanel.Size = new System.Drawing.Size(41, 615);
            this.RightSidePanel.TabIndex = 137;
            this.RightSidePanel.VerticalScrollbarBarColor = true;
            this.RightSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.VerticalScrollbarSize = 12;
            // 
            // LeftSidePanel
            // 
            this.LeftSidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.LeftSidePanel.HorizontalScrollbarBarColor = true;
            this.LeftSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.HorizontalScrollbarSize = 12;
            this.LeftSidePanel.Location = new System.Drawing.Point(0, 50);
            this.LeftSidePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.LeftSidePanel.Name = "LeftSidePanel";
            this.LeftSidePanel.Size = new System.Drawing.Size(41, 615);
            this.LeftSidePanel.TabIndex = 135;
            this.LeftSidePanel.VerticalScrollbarBarColor = true;
            this.LeftSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.VerticalScrollbarSize = 12;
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
            this.HeaderPanel.HorizontalScrollbarSize = 12;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(1329, 50);
            this.HeaderPanel.TabIndex = 139;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 12;
            // 
            // pnlSeperator
            // 
            this.pnlSeperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSeperator.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlSeperator.HorizontalScrollbarBarColor = true;
            this.pnlSeperator.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlSeperator.HorizontalScrollbarSize = 12;
            this.pnlSeperator.Location = new System.Drawing.Point(4, 4);
            this.pnlSeperator.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlSeperator.Name = "pnlSeperator";
            this.pnlSeperator.Size = new System.Drawing.Size(1320, 6);
            this.pnlSeperator.TabIndex = 4;
            this.pnlSeperator.UseCustomBackColor = true;
            this.pnlSeperator.VerticalScrollbarBarColor = true;
            this.pnlSeperator.VerticalScrollbarHighlightOnWheel = false;
            this.pnlSeperator.VerticalScrollbarSize = 12;
            // 
            // btnbk1
            // 
            this.btnbk1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(1170, 4);
            this.btnbk1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnbk1.Name = "btnbk1";
            this.btnbk1.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btnbk1.NoFocusImage")));
            this.btnbk1.Size = new System.Drawing.Size(114, 50);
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
            this.metroLabel1.Location = new System.Drawing.Point(16, 8);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(254, 32);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "Cheque Settings";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // TrackNo_btnRefresh
            // 
            this.TrackNo_btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TrackNo_btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("TrackNo_btnRefresh.Image")));
            this.TrackNo_btnRefresh.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.TrackNo_btnRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TrackNo_btnRefresh.Margin = new System.Windows.Forms.Padding(0, 1, 10, 2);
            this.TrackNo_btnRefresh.Name = "TrackNo_btnRefresh";
            this.TrackNo_btnRefresh.Size = new System.Drawing.Size(36, 42);
            this.TrackNo_btnRefresh.ToolTipText = "Refresh";
            this.TrackNo_btnRefresh.Click += new System.EventHandler(this.TrackNo_btnRefresh_Click);
            // 
            // pnlChequeAssign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlChequeAssignMainPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlChequeAssign";
            this.Size = new System.Drawing.Size(1329, 665);
            this.Tag = "CHEQUE ASSIGNING";
            this.Load += new System.EventHandler(this.pnlChequeAssign_Load);
            this.pnlChequeAssignMainPanel.ResumeLayout(false);
            this.tab_CheckAssign.ResumeLayout(false);
            this.tab_Assign.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AssignChk_dgvChequeAssignList)).EndInit();
            this.CheckAssignTS.ResumeLayout(false);
            this.CheckAssignTS.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.Assign_pnlChequeForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AssignChk_txtBooletQty)).EndInit();
            this.tab_TrackingNo.ResumeLayout(false);
            this.tab_TrackingNo.PerformLayout();
            this.panel43.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.BatchUploadTSMenu.ResumeLayout(false);
            this.BatchUploadTSMenu.PerformLayout();
            this.pnl_TabHeader.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlChequeAssignMainPanel;
        private MetroFramework.Controls.MetroPanel LeftSidePanel;
        private MetroFramework.Controls.MetroPanel RightSidePanel;
        private MaterialSkin.Controls.MaterialTabControl tab_CheckAssign;
        private System.Windows.Forms.TabPage tab_Assign;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel pnlSeperator;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private System.Windows.Forms.Panel pnl_TabHeader;
        private MaterialSkin.Controls.MaterialTabSelector TabControl_Header;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ToolStrip CheckAssignTS;
        private System.Windows.Forms.ToolStripButton AssignChk_btnClear;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel Assign_pnlChequeForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label2;
        private MetroFramework.Controls.MetroTextBox AssignChk_txtBankAcctNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolStripButton AssignChk_btnSave;
        private System.Windows.Forms.Label AssignChk_lblListOfCheque;
        private System.Windows.Forms.DataGridView AssignChk_dgvChequeAssignList;
        private System.ComponentModel.BackgroundWorker BgWorker;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Label AssignChk_lblBankCode;
        private MetroFramework.Controls.MetroTextBox AssignChk_txtChkStart;
        private System.Windows.Forms.NumericUpDown AssignChk_txtBooletQty;
        private System.Windows.Forms.TabPage tab_TrackingNo;
        private System.Windows.Forms.Label ICR_lblUpdatingCheckResult;
        private System.Windows.Forms.Panel panel43;
        private MetroFramework.Controls.MetroLabel metroLabel42;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ToolStrip BatchUploadTSMenu;
        private System.Windows.Forms.ToolStripDropDownButton TrackNo_btnDlLoader;
        private System.Windows.Forms.ToolStripMenuItem tsmenu_DlTrackingNoTemplate;
        private System.Windows.Forms.ToolStripMenuItem tsmenu_TrackingNoRpt;
        private System.Windows.Forms.Label UploadTrackNo_lblPaymentNo;
        private System.Windows.Forms.Label UploadTrackNo_lblTrackingNo;
        private MetroFramework.Controls.MetroTextBox TrackingNo_txtUpload;
        private System.Windows.Forms.ToolStripButton TrackNo_btnRefresh;
    }
}
