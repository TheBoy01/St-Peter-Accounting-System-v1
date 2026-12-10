namespace SPASv1.Forms.ReportsPanel
{
    partial class pnlBIRReports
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlBIRReports));
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.BankCheckAccountsPanel = new MetroFramework.Controls.MetroPanel();
            this.TabControl_Body = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_InputTaxBIR = new System.Windows.Forms.TabPage();
            this.InputTax_dgvInputTaxList = new System.Windows.Forms.DataGridView();
            this.pnl_CheckCuttingTotal = new System.Windows.Forms.Panel();
            this.InputTax_lblTotalAmount = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.InputTax_lblTotalRows = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.metroLink4 = new MetroFramework.Controls.MetroLink();
            this.CWS_pnlSearchAPVNo = new System.Windows.Forms.Panel();
            this.InputTax_dtpEndDate = new MetroFramework.Controls.MetroDateTime();
            this.InputTax_dtpStartDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel24 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel25 = new MetroFramework.Controls.MetroLabel();
            this.lbl_Invoice = new System.Windows.Forms.Label();
            this.SIMP_pnlTools = new System.Windows.Forms.Panel();
            this.InputTax_btnPrint = new System.Windows.Forms.Button();
            this.InputTax_btnLookUp = new System.Windows.Forms.Button();
            this.pnl_TabHeader = new System.Windows.Forms.Panel();
            this.TabControl_Header = new MaterialSkin.Controls.MaterialTabSelector();
            this.RightSidePanel = new MetroFramework.Controls.MetroPanel();
            this.LeftSidePanel = new MetroFramework.Controls.MetroPanel();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.pnlSeperator = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.metroLink1 = new MetroFramework.Controls.MetroLink();
            this.panel2 = new System.Windows.Forms.Panel();
            this.metroDateTime1 = new MetroFramework.Controls.MetroDateTime();
            this.metroDateTime2 = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.BankCheckAccountsPanel.SuspendLayout();
            this.TabControl_Body.SuspendLayout();
            this.tab_InputTaxBIR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.InputTax_dgvInputTaxList)).BeginInit();
            this.pnl_CheckCuttingTotal.SuspendLayout();
            this.CWS_pnlSearchAPVNo.SuspendLayout();
            this.SIMP_pnlTools.SuspendLayout();
            this.pnl_TabHeader.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = null;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // BGWorker
            // 
            this.BGWorker.WorkerReportsProgress = true;
            this.BGWorker.WorkerSupportsCancellation = true;
            this.BGWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_DoWork);
            this.BGWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_ProgressChanged);
            this.BGWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_RunWorkerCompleted);
            // 
            // BankCheckAccountsPanel
            // 
            this.BankCheckAccountsPanel.Controls.Add(this.TabControl_Body);
            this.BankCheckAccountsPanel.Controls.Add(this.pnl_TabHeader);
            this.BankCheckAccountsPanel.Controls.Add(this.RightSidePanel);
            this.BankCheckAccountsPanel.Controls.Add(this.LeftSidePanel);
            this.BankCheckAccountsPanel.Controls.Add(this.HeaderPanel);
            this.BankCheckAccountsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BankCheckAccountsPanel.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BankCheckAccountsPanel.HorizontalScrollbarBarColor = true;
            this.BankCheckAccountsPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.BankCheckAccountsPanel.HorizontalScrollbarSize = 18;
            this.BankCheckAccountsPanel.Location = new System.Drawing.Point(0, 0);
            this.BankCheckAccountsPanel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.BankCheckAccountsPanel.Name = "BankCheckAccountsPanel";
            this.BankCheckAccountsPanel.Size = new System.Drawing.Size(1550, 818);
            this.BankCheckAccountsPanel.TabIndex = 2;
            this.BankCheckAccountsPanel.VerticalScrollbarBarColor = true;
            this.BankCheckAccountsPanel.VerticalScrollbarHighlightOnWheel = false;
            this.BankCheckAccountsPanel.VerticalScrollbarSize = 16;
            // 
            // TabControl_Body
            // 
            this.TabControl_Body.Controls.Add(this.tab_InputTaxBIR);
            this.TabControl_Body.Controls.Add(this.tabPage1);
            this.TabControl_Body.Depth = 0;
            this.TabControl_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Body.Location = new System.Drawing.Point(56, 132);
            this.TabControl_Body.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.TabControl_Body.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Body.Name = "TabControl_Body";
            this.TabControl_Body.SelectedIndex = 0;
            this.TabControl_Body.Size = new System.Drawing.Size(1438, 686);
            this.TabControl_Body.TabIndex = 136;
            // 
            // tab_InputTaxBIR
            // 
            this.tab_InputTaxBIR.Controls.Add(this.InputTax_dgvInputTaxList);
            this.tab_InputTaxBIR.Controls.Add(this.pnl_CheckCuttingTotal);
            this.tab_InputTaxBIR.Controls.Add(this.metroLink4);
            this.tab_InputTaxBIR.Controls.Add(this.CWS_pnlSearchAPVNo);
            this.tab_InputTaxBIR.Controls.Add(this.lbl_Invoice);
            this.tab_InputTaxBIR.Controls.Add(this.SIMP_pnlTools);
            this.tab_InputTaxBIR.Location = new System.Drawing.Point(4, 25);
            this.tab_InputTaxBIR.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.tab_InputTaxBIR.Name = "tab_InputTaxBIR";
            this.tab_InputTaxBIR.Padding = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.tab_InputTaxBIR.Size = new System.Drawing.Size(1430, 657);
            this.tab_InputTaxBIR.TabIndex = 0;
            this.tab_InputTaxBIR.Text = "Input Tax BIR Report";
            this.tab_InputTaxBIR.UseVisualStyleBackColor = true;
            // 
            // InputTax_dgvInputTaxList
            // 
            this.InputTax_dgvInputTaxList.AllowUserToAddRows = false;
            this.InputTax_dgvInputTaxList.AllowUserToDeleteRows = false;
            this.InputTax_dgvInputTaxList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.InputTax_dgvInputTaxList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.InputTax_dgvInputTaxList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.InputTax_dgvInputTaxList.BackgroundColor = System.Drawing.Color.White;
            this.InputTax_dgvInputTaxList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.InputTax_dgvInputTaxList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.InputTax_dgvInputTaxList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.InputTax_dgvInputTaxList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.InputTax_dgvInputTaxList.ColumnHeadersHeight = 30;
            this.InputTax_dgvInputTaxList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.InputTax_dgvInputTaxList.DefaultCellStyle = dataGridViewCellStyle3;
            this.InputTax_dgvInputTaxList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InputTax_dgvInputTaxList.EnableHeadersVisualStyles = false;
            this.InputTax_dgvInputTaxList.Location = new System.Drawing.Point(3, 159);
            this.InputTax_dgvInputTaxList.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.InputTax_dgvInputTaxList.MultiSelect = false;
            this.InputTax_dgvInputTaxList.Name = "InputTax_dgvInputTaxList";
            this.InputTax_dgvInputTaxList.ReadOnly = true;
            this.InputTax_dgvInputTaxList.RowHeadersVisible = false;
            this.InputTax_dgvInputTaxList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.InputTax_dgvInputTaxList.Size = new System.Drawing.Size(1424, 471);
            this.InputTax_dgvInputTaxList.TabIndex = 365;
            this.InputTax_dgvInputTaxList.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.InputTax_dgvInputTaxList_RowsAdded);
            // 
            // pnl_CheckCuttingTotal
            // 
            this.pnl_CheckCuttingTotal.Controls.Add(this.InputTax_lblTotalAmount);
            this.pnl_CheckCuttingTotal.Controls.Add(this.label17);
            this.pnl_CheckCuttingTotal.Controls.Add(this.InputTax_lblTotalRows);
            this.pnl_CheckCuttingTotal.Controls.Add(this.label19);
            this.pnl_CheckCuttingTotal.Controls.Add(this.panel4);
            this.pnl_CheckCuttingTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_CheckCuttingTotal.Location = new System.Drawing.Point(3, 630);
            this.pnl_CheckCuttingTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_CheckCuttingTotal.Name = "pnl_CheckCuttingTotal";
            this.pnl_CheckCuttingTotal.Size = new System.Drawing.Size(1424, 21);
            this.pnl_CheckCuttingTotal.TabIndex = 364;
            // 
            // InputTax_lblTotalAmount
            // 
            this.InputTax_lblTotalAmount.BackColor = System.Drawing.Color.White;
            this.InputTax_lblTotalAmount.Dock = System.Windows.Forms.DockStyle.Left;
            this.InputTax_lblTotalAmount.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InputTax_lblTotalAmount.Location = new System.Drawing.Point(303, 1);
            this.InputTax_lblTotalAmount.Name = "InputTax_lblTotalAmount";
            this.InputTax_lblTotalAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.InputTax_lblTotalAmount.Size = new System.Drawing.Size(357, 20);
            this.InputTax_lblTotalAmount.TabIndex = 129;
            this.InputTax_lblTotalAmount.Text = "0.00";
            this.InputTax_lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label17
            // 
            this.label17.BackColor = System.Drawing.Color.White;
            this.label17.Dock = System.Windows.Forms.DockStyle.Left;
            this.label17.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(193, 1);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(110, 20);
            this.label17.TabIndex = 128;
            this.label17.Text = "Total Amount:";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // InputTax_lblTotalRows
            // 
            this.InputTax_lblTotalRows.BackColor = System.Drawing.Color.White;
            this.InputTax_lblTotalRows.Dock = System.Windows.Forms.DockStyle.Left;
            this.InputTax_lblTotalRows.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InputTax_lblTotalRows.Location = new System.Drawing.Point(87, 1);
            this.InputTax_lblTotalRows.Name = "InputTax_lblTotalRows";
            this.InputTax_lblTotalRows.Size = new System.Drawing.Size(106, 20);
            this.InputTax_lblTotalRows.TabIndex = 131;
            this.InputTax_lblTotalRows.Text = "0";
            this.InputTax_lblTotalRows.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.White;
            this.label19.Dock = System.Windows.Forms.DockStyle.Left;
            this.label19.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(0, 1);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(87, 20);
            this.label19.TabIndex = 130;
            this.label19.Text = "Total Rows :";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1424, 1);
            this.panel4.TabIndex = 121;
            // 
            // metroLink4
            // 
            this.metroLink4.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroLink4.ForeColor = System.Drawing.Color.OrangeRed;
            this.metroLink4.Location = new System.Drawing.Point(3, 134);
            this.metroLink4.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroLink4.Name = "metroLink4";
            this.metroLink4.Size = new System.Drawing.Size(1424, 25);
            this.metroLink4.TabIndex = 362;
            this.metroLink4.Text = "List of details";
            this.metroLink4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink4.UseCustomForeColor = true;
            this.metroLink4.UseSelectable = true;
            // 
            // CWS_pnlSearchAPVNo
            // 
            this.CWS_pnlSearchAPVNo.Controls.Add(this.InputTax_dtpEndDate);
            this.CWS_pnlSearchAPVNo.Controls.Add(this.InputTax_dtpStartDate);
            this.CWS_pnlSearchAPVNo.Controls.Add(this.metroLabel24);
            this.CWS_pnlSearchAPVNo.Controls.Add(this.metroLabel25);
            this.CWS_pnlSearchAPVNo.Dock = System.Windows.Forms.DockStyle.Top;
            this.CWS_pnlSearchAPVNo.Location = new System.Drawing.Point(3, 69);
            this.CWS_pnlSearchAPVNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.CWS_pnlSearchAPVNo.Name = "CWS_pnlSearchAPVNo";
            this.CWS_pnlSearchAPVNo.Size = new System.Drawing.Size(1424, 65);
            this.CWS_pnlSearchAPVNo.TabIndex = 361;
            // 
            // InputTax_dtpEndDate
            // 
            this.InputTax_dtpEndDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.InputTax_dtpEndDate.Location = new System.Drawing.Point(194, 31);
            this.InputTax_dtpEndDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.InputTax_dtpEndDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.InputTax_dtpEndDate.Name = "InputTax_dtpEndDate";
            this.InputTax_dtpEndDate.Size = new System.Drawing.Size(265, 29);
            this.InputTax_dtpEndDate.TabIndex = 346;
            // 
            // InputTax_dtpStartDate
            // 
            this.InputTax_dtpStartDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.InputTax_dtpStartDate.Location = new System.Drawing.Point(194, 4);
            this.InputTax_dtpStartDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.InputTax_dtpStartDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.InputTax_dtpStartDate.Name = "InputTax_dtpStartDate";
            this.InputTax_dtpStartDate.Size = new System.Drawing.Size(265, 29);
            this.InputTax_dtpStartDate.TabIndex = 344;
            // 
            // metroLabel24
            // 
            this.metroLabel24.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel24.Location = new System.Drawing.Point(5, 31);
            this.metroLabel24.Name = "metroLabel24";
            this.metroLabel24.Size = new System.Drawing.Size(190, 29);
            this.metroLabel24.TabIndex = 345;
            this.metroLabel24.Text = "Date End:";
            this.metroLabel24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel24.UseCustomBackColor = true;
            this.metroLabel24.UseCustomForeColor = true;
            // 
            // metroLabel25
            // 
            this.metroLabel25.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel25.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel25.Location = new System.Drawing.Point(5, 4);
            this.metroLabel25.Name = "metroLabel25";
            this.metroLabel25.Size = new System.Drawing.Size(190, 28);
            this.metroLabel25.TabIndex = 343;
            this.metroLabel25.Text = "Date Start:";
            this.metroLabel25.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel25.UseCustomBackColor = true;
            this.metroLabel25.UseCustomForeColor = true;
            // 
            // lbl_Invoice
            // 
            this.lbl_Invoice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Invoice.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Invoice.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_Invoice.Location = new System.Drawing.Point(3, 53);
            this.lbl_Invoice.Name = "lbl_Invoice";
            this.lbl_Invoice.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lbl_Invoice.Size = new System.Drawing.Size(1424, 16);
            this.lbl_Invoice.TabIndex = 360;
            this.lbl_Invoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SIMP_pnlTools
            // 
            this.SIMP_pnlTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.SIMP_pnlTools.Controls.Add(this.InputTax_btnPrint);
            this.SIMP_pnlTools.Controls.Add(this.InputTax_btnLookUp);
            this.SIMP_pnlTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.SIMP_pnlTools.Location = new System.Drawing.Point(3, 6);
            this.SIMP_pnlTools.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.SIMP_pnlTools.Name = "SIMP_pnlTools";
            this.SIMP_pnlTools.Size = new System.Drawing.Size(1424, 47);
            this.SIMP_pnlTools.TabIndex = 321;
            // 
            // InputTax_btnPrint
            // 
            this.InputTax_btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.InputTax_btnPrint.Dock = System.Windows.Forms.DockStyle.Left;
            this.InputTax_btnPrint.FlatAppearance.BorderSize = 0;
            this.InputTax_btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.InputTax_btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.InputTax_btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("InputTax_btnPrint.Image")));
            this.InputTax_btnPrint.Location = new System.Drawing.Point(71, 0);
            this.InputTax_btnPrint.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.InputTax_btnPrint.Name = "InputTax_btnPrint";
            this.InputTax_btnPrint.Size = new System.Drawing.Size(71, 47);
            this.InputTax_btnPrint.TabIndex = 363;
            this.InputTax_btnPrint.UseVisualStyleBackColor = true;
            this.InputTax_btnPrint.Click += new System.EventHandler(this.InputTax_btnPrint_Click);
            // 
            // InputTax_btnLookUp
            // 
            this.InputTax_btnLookUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.InputTax_btnLookUp.Dock = System.Windows.Forms.DockStyle.Left;
            this.InputTax_btnLookUp.FlatAppearance.BorderSize = 0;
            this.InputTax_btnLookUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.InputTax_btnLookUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.InputTax_btnLookUp.Image = ((System.Drawing.Image)(resources.GetObject("InputTax_btnLookUp.Image")));
            this.InputTax_btnLookUp.Location = new System.Drawing.Point(0, 0);
            this.InputTax_btnLookUp.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.InputTax_btnLookUp.Name = "InputTax_btnLookUp";
            this.InputTax_btnLookUp.Size = new System.Drawing.Size(71, 47);
            this.InputTax_btnLookUp.TabIndex = 287;
            this.InputTax_btnLookUp.UseVisualStyleBackColor = true;
            this.InputTax_btnLookUp.Click += new System.EventHandler(this.InputTax_btnLookUp_Click);
            // 
            // pnl_TabHeader
            // 
            this.pnl_TabHeader.Controls.Add(this.TabControl_Header);
            this.pnl_TabHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_TabHeader.Location = new System.Drawing.Point(56, 58);
            this.pnl_TabHeader.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.pnl_TabHeader.Name = "pnl_TabHeader";
            this.pnl_TabHeader.Size = new System.Drawing.Size(1438, 74);
            this.pnl_TabHeader.TabIndex = 135;
            // 
            // TabControl_Header
            // 
            this.TabControl_Header.BaseTabControl = this.TabControl_Body;
            this.TabControl_Header.Depth = 0;
            this.TabControl_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Header.Location = new System.Drawing.Point(0, 0);
            this.TabControl_Header.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.TabControl_Header.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Header.Name = "TabControl_Header";
            this.TabControl_Header.Size = new System.Drawing.Size(1438, 74);
            this.TabControl_Header.TabIndex = 0;
            // 
            // RightSidePanel
            // 
            this.RightSidePanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.RightSidePanel.HorizontalScrollbarBarColor = true;
            this.RightSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.HorizontalScrollbarSize = 18;
            this.RightSidePanel.Location = new System.Drawing.Point(1494, 58);
            this.RightSidePanel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.RightSidePanel.Name = "RightSidePanel";
            this.RightSidePanel.Size = new System.Drawing.Size(56, 760);
            this.RightSidePanel.TabIndex = 133;
            this.RightSidePanel.VerticalScrollbarBarColor = true;
            this.RightSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.VerticalScrollbarSize = 16;
            // 
            // LeftSidePanel
            // 
            this.LeftSidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.LeftSidePanel.HorizontalScrollbarBarColor = true;
            this.LeftSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.HorizontalScrollbarSize = 18;
            this.LeftSidePanel.Location = new System.Drawing.Point(0, 58);
            this.LeftSidePanel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.LeftSidePanel.Name = "LeftSidePanel";
            this.LeftSidePanel.Size = new System.Drawing.Size(56, 760);
            this.LeftSidePanel.TabIndex = 132;
            this.LeftSidePanel.VerticalScrollbarBarColor = true;
            this.LeftSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.VerticalScrollbarSize = 16;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.pnlSeperator);
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Controls.Add(this.btnbk1);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 18;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(1550, 58);
            this.HeaderPanel.TabIndex = 131;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 16;
            // 
            // pnlSeperator
            // 
            this.pnlSeperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSeperator.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlSeperator.HorizontalScrollbarBarColor = true;
            this.pnlSeperator.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlSeperator.HorizontalScrollbarSize = 18;
            this.pnlSeperator.Location = new System.Drawing.Point(3, 6);
            this.pnlSeperator.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.pnlSeperator.Name = "pnlSeperator";
            this.pnlSeperator.Size = new System.Drawing.Size(1541, 9);
            this.pnlSeperator.TabIndex = 4;
            this.pnlSeperator.UseCustomBackColor = true;
            this.pnlSeperator.VerticalScrollbarBarColor = true;
            this.pnlSeperator.VerticalScrollbarHighlightOnWheel = false;
            this.pnlSeperator.VerticalScrollbarSize = 16;
            // 
            // metroLabel1
            // 
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.metroLabel1.Location = new System.Drawing.Point(6, 13);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(89, 33);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "&Input Tax";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // btnbk1
            // 
            this.btnbk1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(1433, 10);
            this.btnbk1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnbk1.Name = "btnbk1";
            this.btnbk1.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btnbk1.NoFocusImage")));
            this.btnbk1.Size = new System.Drawing.Size(114, 50);
            this.btnbk1.TabIndex = 5;
            this.btnbk1.Text = "Back";
            this.btnbk1.UseCustomBackColor = true;
            this.btnbk1.UseSelectable = true;
            this.btnbk1.Click += new System.EventHandler(this.btnbk1_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.metroLink1);
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1430, 657);
            this.tabPage1.TabIndex = 1;
            this.tabPage1.Text = "Purchases Tax Report";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1424, 47);
            this.panel1.TabIndex = 322;
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Dock = System.Windows.Forms.DockStyle.Left;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(71, 0);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(71, 47);
            this.button1.TabIndex = 363;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Dock = System.Windows.Forms.DockStyle.Left;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(0, 0);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(71, 47);
            this.button2.TabIndex = 287;
            this.button2.UseVisualStyleBackColor = true;
            // 
            // metroLink1
            // 
            this.metroLink1.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroLink1.ForeColor = System.Drawing.Color.OrangeRed;
            this.metroLink1.Location = new System.Drawing.Point(3, 131);
            this.metroLink1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroLink1.Name = "metroLink1";
            this.metroLink1.Size = new System.Drawing.Size(1424, 25);
            this.metroLink1.TabIndex = 364;
            this.metroLink1.Text = "List of details";
            this.metroLink1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink1.UseCustomForeColor = true;
            this.metroLink1.UseSelectable = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.metroDateTime1);
            this.panel2.Controls.Add(this.metroDateTime2);
            this.panel2.Controls.Add(this.metroLabel2);
            this.panel2.Controls.Add(this.metroLabel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 66);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1424, 65);
            this.panel2.TabIndex = 363;
            // 
            // metroDateTime1
            // 
            this.metroDateTime1.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.metroDateTime1.Location = new System.Drawing.Point(194, 31);
            this.metroDateTime1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroDateTime1.MinimumSize = new System.Drawing.Size(0, 29);
            this.metroDateTime1.Name = "metroDateTime1";
            this.metroDateTime1.Size = new System.Drawing.Size(265, 29);
            this.metroDateTime1.TabIndex = 346;
            // 
            // metroDateTime2
            // 
            this.metroDateTime2.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.metroDateTime2.Location = new System.Drawing.Point(194, 4);
            this.metroDateTime2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroDateTime2.MinimumSize = new System.Drawing.Size(0, 29);
            this.metroDateTime2.Name = "metroDateTime2";
            this.metroDateTime2.Size = new System.Drawing.Size(265, 29);
            this.metroDateTime2.TabIndex = 344;
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(5, 31);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(190, 29);
            this.metroLabel2.TabIndex = 345;
            this.metroLabel2.Text = "Date End:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(5, 4);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(190, 28);
            this.metroLabel3.TabIndex = 343;
            this.metroLabel3.Text = "Date Start:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.OrangeRed;
            this.label1.Location = new System.Drawing.Point(3, 50);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(1424, 16);
            this.label1.TabIndex = 365;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBIRReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.BankCheckAccountsPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlBIRReports";
            this.Size = new System.Drawing.Size(1550, 818);
            this.Load += new System.EventHandler(this.pnlBIRReports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.BankCheckAccountsPanel.ResumeLayout(false);
            this.TabControl_Body.ResumeLayout(false);
            this.tab_InputTaxBIR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.InputTax_dgvInputTaxList)).EndInit();
            this.pnl_CheckCuttingTotal.ResumeLayout(false);
            this.CWS_pnlSearchAPVNo.ResumeLayout(false);
            this.SIMP_pnlTools.ResumeLayout(false);
            this.pnl_TabHeader.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroLabel metroLabel1;
        private System.Windows.Forms.Panel pnl_TabHeader;
        private MaterialSkin.Controls.MaterialTabSelector TabControl_Header;
        private MaterialSkin.Controls.MaterialTabControl TabControl_Body;
        private System.Windows.Forms.TabPage tab_InputTaxBIR;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private MetroFramework.Controls.MetroPanel RightSidePanel;
        private MetroFramework.Controls.MetroPanel pnlSeperator;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel LeftSidePanel;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private MetroFramework.Controls.MetroPanel BankCheckAccountsPanel;
        private System.Windows.Forms.Panel SIMP_pnlTools;
        private System.Windows.Forms.Button InputTax_btnPrint;
        private System.Windows.Forms.Button InputTax_btnLookUp;
        private System.Windows.Forms.Label lbl_Invoice;
        private System.Windows.Forms.Panel CWS_pnlSearchAPVNo;
        private MetroFramework.Controls.MetroLink metroLink4;
        private System.Windows.Forms.Panel pnl_CheckCuttingTotal;
        private System.Windows.Forms.Label InputTax_lblTotalAmount;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label InputTax_lblTotalRows;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Panel panel4;
        private MetroFramework.Controls.MetroDateTime InputTax_dtpEndDate;
        private MetroFramework.Controls.MetroDateTime InputTax_dtpStartDate;
        private MetroFramework.Controls.MetroLabel metroLabel24;
        private MetroFramework.Controls.MetroLabel metroLabel25;
        private System.Windows.Forms.DataGridView InputTax_dgvInputTaxList;
        private MetroFramework.Controls.MetroLink btnbk1;
        private System.Windows.Forms.TabPage tabPage1;
        private MetroFramework.Controls.MetroLink metroLink1;
        private System.Windows.Forms.Panel panel2;
        private MetroFramework.Controls.MetroDateTime metroDateTime1;
        private MetroFramework.Controls.MetroDateTime metroDateTime2;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
