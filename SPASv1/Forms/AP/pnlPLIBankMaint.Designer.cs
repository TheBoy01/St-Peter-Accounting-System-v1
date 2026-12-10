namespace SPASv1.Forms.AP
{
    partial class pnlPLIBankMaintMainPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlPLIBankMaintMainPanel));
            this.metroToolTip1 = new MetroFramework.Components.MetroToolTip();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.BankCheckAccountsPanel = new MetroFramework.Controls.MetroPanel();
            this.TabControl_Body = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_PLIBankMaintenance = new System.Windows.Forms.TabPage();
            this.PLIBankMaintenancePanel = new System.Windows.Forms.Panel();
            this.metroLabel9 = new MetroFramework.Controls.MetroLabel();
            this.BankMaintenance_txtBookletSize = new System.Windows.Forms.NumericUpDown();
            this.metroLink1 = new MetroFramework.Controls.MetroLink();
            this.BankMaintenance_cmbFundType = new MetroFramework.Controls.MetroComboBox();
            this.BankMaintenance_txtLastUsedCheckNo = new MetroFramework.Controls.MetroTextBox();
            this.BankMaintenance_txtAcctCode = new MetroFramework.Controls.MetroTextBox();
            this.BankMaintenance_cmbPaymentType = new MetroFramework.Controls.MetroComboBox();
            this.BankMaintenance_cmbBranchCode = new MetroFramework.Controls.MetroComboBox();
            this.BankMaintenance_cmbBankAcctType = new MetroFramework.Controls.MetroComboBox();
            this.BankMaintenance_cmbCurrency = new MetroFramework.Controls.MetroComboBox();
            this.BankMaintenance_cmbBank = new MetroFramework.Controls.MetroComboBox();
            this.BankMaintenance_txtAccountNo = new MetroFramework.Controls.MetroTextBox();
            this.pnl_PLIBankMaintTools = new System.Windows.Forms.Panel();
            this.btn_PLIBankMaintClear = new System.Windows.Forms.Button();
            this.btn_PLIBankMaintLookUp = new System.Windows.Forms.Button();
            this.btn_PLIBankMaintRefresh = new System.Windows.Forms.Button();
            this.btn_PLIBankMaintSave = new System.Windows.Forms.Button();
            this.btn_PLIBankMaintDelete = new System.Windows.Forms.Button();
            this.btn_PLIBankMaintEdit = new System.Windows.Forms.Button();
            this.btn_PLIBankMaintAdd = new System.Windows.Forms.Button();
            this.metroLabel12 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel11 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel7 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel8 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.pnl_TabHeader = new System.Windows.Forms.Panel();
            this.TabControl_Header = new MaterialSkin.Controls.MaterialTabSelector();
            this.RightSidePanel = new MetroFramework.Controls.MetroPanel();
            this.LeftSidePanel = new MetroFramework.Controls.MetroPanel();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.pnlSeperator = new MetroFramework.Controls.MetroPanel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.BankCheckAccountsPanel.SuspendLayout();
            this.TabControl_Body.SuspendLayout();
            this.tab_PLIBankMaintenance.SuspendLayout();
            this.PLIBankMaintenancePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BankMaintenance_txtBookletSize)).BeginInit();
            this.pnl_PLIBankMaintTools.SuspendLayout();
            this.pnl_TabHeader.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // metroToolTip1
            // 
            this.metroToolTip1.Style = MetroFramework.MetroColorStyle.Orange;
            this.metroToolTip1.StyleManager = null;
            this.metroToolTip1.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // BGWorker
            // 
            this.BGWorker.WorkerReportsProgress = true;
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
            this.BankCheckAccountsPanel.HorizontalScrollbarBarColor = true;
            this.BankCheckAccountsPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.BankCheckAccountsPanel.HorizontalScrollbarSize = 12;
            this.BankCheckAccountsPanel.Location = new System.Drawing.Point(0, 0);
            this.BankCheckAccountsPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankCheckAccountsPanel.Name = "BankCheckAccountsPanel";
            this.BankCheckAccountsPanel.Size = new System.Drawing.Size(1329, 665);
            this.BankCheckAccountsPanel.TabIndex = 0;
            this.BankCheckAccountsPanel.VerticalScrollbarBarColor = true;
            this.BankCheckAccountsPanel.VerticalScrollbarHighlightOnWheel = false;
            this.BankCheckAccountsPanel.VerticalScrollbarSize = 12;
            // 
            // TabControl_Body
            // 
            this.TabControl_Body.Controls.Add(this.tab_PLIBankMaintenance);
            this.TabControl_Body.Depth = 0;
            this.TabControl_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Body.Location = new System.Drawing.Point(41, 111);
            this.TabControl_Body.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TabControl_Body.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Body.Name = "TabControl_Body";
            this.TabControl_Body.SelectedIndex = 0;
            this.TabControl_Body.Size = new System.Drawing.Size(1247, 554);
            this.TabControl_Body.TabIndex = 136;
            // 
            // tab_PLIBankMaintenance
            // 
            this.tab_PLIBankMaintenance.Controls.Add(this.PLIBankMaintenancePanel);
            this.tab_PLIBankMaintenance.Location = new System.Drawing.Point(4, 25);
            this.tab_PLIBankMaintenance.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_PLIBankMaintenance.Name = "tab_PLIBankMaintenance";
            this.tab_PLIBankMaintenance.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_PLIBankMaintenance.Size = new System.Drawing.Size(1239, 525);
            this.tab_PLIBankMaintenance.TabIndex = 0;
            this.tab_PLIBankMaintenance.Text = "Bank Maintenance";
            this.tab_PLIBankMaintenance.UseVisualStyleBackColor = true;
            // 
            // PLIBankMaintenancePanel
            // 
            this.PLIBankMaintenancePanel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel9);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_txtBookletSize);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLink1);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_cmbFundType);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_txtLastUsedCheckNo);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_txtAcctCode);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_cmbPaymentType);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_cmbBranchCode);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_cmbBankAcctType);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_cmbCurrency);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_cmbBank);
            this.PLIBankMaintenancePanel.Controls.Add(this.BankMaintenance_txtAccountNo);
            this.PLIBankMaintenancePanel.Controls.Add(this.pnl_PLIBankMaintTools);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel12);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel11);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel7);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel8);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel6);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel5);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel4);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel3);
            this.PLIBankMaintenancePanel.Controls.Add(this.metroLabel2);
            this.PLIBankMaintenancePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PLIBankMaintenancePanel.Location = new System.Drawing.Point(3, 4);
            this.PLIBankMaintenancePanel.Name = "PLIBankMaintenancePanel";
            this.PLIBankMaintenancePanel.Size = new System.Drawing.Size(1233, 517);
            this.PLIBankMaintenancePanel.TabIndex = 268;
            // 
            // metroLabel9
            // 
            this.metroLabel9.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel9.Location = new System.Drawing.Point(519, 209);
            this.metroLabel9.Name = "metroLabel9";
            this.metroLabel9.Size = new System.Drawing.Size(163, 27);
            this.metroLabel9.TabIndex = 322;
            this.metroLabel9.Text = "Booklet Size";
            this.metroLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel9.UseCustomBackColor = true;
            this.metroLabel9.UseCustomForeColor = true;
            // 
            // BankMaintenance_txtBookletSize
            // 
            this.BankMaintenance_txtBookletSize.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BankMaintenance_txtBookletSize.Location = new System.Drawing.Point(681, 209);
            this.BankMaintenance_txtBookletSize.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.BankMaintenance_txtBookletSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.BankMaintenance_txtBookletSize.Name = "BankMaintenance_txtBookletSize";
            this.BankMaintenance_txtBookletSize.Size = new System.Drawing.Size(229, 27);
            this.BankMaintenance_txtBookletSize.TabIndex = 323;
            this.BankMaintenance_txtBookletSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // metroLink1
            // 
            this.metroLink1.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroLink1.ForeColor = System.Drawing.Color.OrangeRed;
            this.metroLink1.Location = new System.Drawing.Point(0, 49);
            this.metroLink1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.metroLink1.Name = "metroLink1";
            this.metroLink1.Size = new System.Drawing.Size(1233, 28);
            this.metroLink1.TabIndex = 321;
            this.metroLink1.Text = "Bank Entry Fields";
            this.metroLink1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink1.UseCustomForeColor = true;
            this.metroLink1.UseSelectable = true;
            // 
            // BankMaintenance_cmbFundType
            // 
            this.BankMaintenance_cmbFundType.DropDownHeight = 107;
            this.BankMaintenance_cmbFundType.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.BankMaintenance_cmbFundType.FormattingEnabled = true;
            this.BankMaintenance_cmbFundType.IntegralHeight = false;
            this.BankMaintenance_cmbFundType.ItemHeight = 23;
            this.BankMaintenance_cmbFundType.Location = new System.Drawing.Point(681, 181);
            this.BankMaintenance_cmbFundType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_cmbFundType.Name = "BankMaintenance_cmbFundType";
            this.BankMaintenance_cmbFundType.Size = new System.Drawing.Size(228, 29);
            this.BankMaintenance_cmbFundType.TabIndex = 288;
            this.BankMaintenance_cmbFundType.UseSelectable = true;
            // 
            // BankMaintenance_txtLastUsedCheckNo
            // 
            // 
            // 
            // 
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Image = null;
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Location = new System.Drawing.Point(203, 2);
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Name = "";
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.TabIndex = 1;
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.UseSelectable = true;
            this.BankMaintenance_txtLastUsedCheckNo.CustomButton.Visible = false;
            this.BankMaintenance_txtLastUsedCheckNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.BankMaintenance_txtLastUsedCheckNo.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.BankMaintenance_txtLastUsedCheckNo.Lines = new string[0];
            this.BankMaintenance_txtLastUsedCheckNo.Location = new System.Drawing.Point(681, 154);
            this.BankMaintenance_txtLastUsedCheckNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_txtLastUsedCheckNo.MaxLength = 32767;
            this.BankMaintenance_txtLastUsedCheckNo.Name = "BankMaintenance_txtLastUsedCheckNo";
            this.BankMaintenance_txtLastUsedCheckNo.PasswordChar = '\0';
            this.BankMaintenance_txtLastUsedCheckNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.BankMaintenance_txtLastUsedCheckNo.SelectedText = "";
            this.BankMaintenance_txtLastUsedCheckNo.SelectionLength = 0;
            this.BankMaintenance_txtLastUsedCheckNo.SelectionStart = 0;
            this.BankMaintenance_txtLastUsedCheckNo.ShortcutsEnabled = true;
            this.BankMaintenance_txtLastUsedCheckNo.Size = new System.Drawing.Size(229, 28);
            this.BankMaintenance_txtLastUsedCheckNo.TabIndex = 290;
            this.BankMaintenance_txtLastUsedCheckNo.UseSelectable = true;
            this.BankMaintenance_txtLastUsedCheckNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.BankMaintenance_txtLastUsedCheckNo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // BankMaintenance_txtAcctCode
            // 
            // 
            // 
            // 
            this.BankMaintenance_txtAcctCode.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BankMaintenance_txtAcctCode.CustomButton.Image = null;
            this.BankMaintenance_txtAcctCode.CustomButton.Location = new System.Drawing.Point(203, 2);
            this.BankMaintenance_txtAcctCode.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_txtAcctCode.CustomButton.Name = "";
            this.BankMaintenance_txtAcctCode.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.BankMaintenance_txtAcctCode.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.BankMaintenance_txtAcctCode.CustomButton.TabIndex = 1;
            this.BankMaintenance_txtAcctCode.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.BankMaintenance_txtAcctCode.CustomButton.UseSelectable = true;
            this.BankMaintenance_txtAcctCode.CustomButton.Visible = false;
            this.BankMaintenance_txtAcctCode.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.BankMaintenance_txtAcctCode.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.BankMaintenance_txtAcctCode.Lines = new string[0];
            this.BankMaintenance_txtAcctCode.Location = new System.Drawing.Point(681, 127);
            this.BankMaintenance_txtAcctCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_txtAcctCode.MaxLength = 32767;
            this.BankMaintenance_txtAcctCode.Name = "BankMaintenance_txtAcctCode";
            this.BankMaintenance_txtAcctCode.PasswordChar = '\0';
            this.BankMaintenance_txtAcctCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.BankMaintenance_txtAcctCode.SelectedText = "";
            this.BankMaintenance_txtAcctCode.SelectionLength = 0;
            this.BankMaintenance_txtAcctCode.SelectionStart = 0;
            this.BankMaintenance_txtAcctCode.ShortcutsEnabled = true;
            this.BankMaintenance_txtAcctCode.Size = new System.Drawing.Size(229, 28);
            this.BankMaintenance_txtAcctCode.TabIndex = 289;
            this.BankMaintenance_txtAcctCode.UseSelectable = true;
            this.BankMaintenance_txtAcctCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.BankMaintenance_txtAcctCode.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // BankMaintenance_cmbPaymentType
            // 
            this.BankMaintenance_cmbPaymentType.DropDownHeight = 107;
            this.BankMaintenance_cmbPaymentType.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.BankMaintenance_cmbPaymentType.FormattingEnabled = true;
            this.BankMaintenance_cmbPaymentType.IntegralHeight = false;
            this.BankMaintenance_cmbPaymentType.ItemHeight = 23;
            this.BankMaintenance_cmbPaymentType.Location = new System.Drawing.Point(681, 99);
            this.BankMaintenance_cmbPaymentType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_cmbPaymentType.Name = "BankMaintenance_cmbPaymentType";
            this.BankMaintenance_cmbPaymentType.Size = new System.Drawing.Size(228, 29);
            this.BankMaintenance_cmbPaymentType.TabIndex = 286;
            this.BankMaintenance_cmbPaymentType.UseSelectable = true;
            // 
            // BankMaintenance_cmbBranchCode
            // 
            this.BankMaintenance_cmbBranchCode.DropDownHeight = 107;
            this.BankMaintenance_cmbBranchCode.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.BankMaintenance_cmbBranchCode.FormattingEnabled = true;
            this.BankMaintenance_cmbBranchCode.IntegralHeight = false;
            this.BankMaintenance_cmbBranchCode.ItemHeight = 23;
            this.BankMaintenance_cmbBranchCode.Location = new System.Drawing.Point(167, 210);
            this.BankMaintenance_cmbBranchCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_cmbBranchCode.Name = "BankMaintenance_cmbBranchCode";
            this.BankMaintenance_cmbBranchCode.Size = new System.Drawing.Size(283, 29);
            this.BankMaintenance_cmbBranchCode.TabIndex = 279;
            this.BankMaintenance_cmbBranchCode.UseSelectable = true;
            // 
            // BankMaintenance_cmbBankAcctType
            // 
            this.BankMaintenance_cmbBankAcctType.DropDownHeight = 107;
            this.BankMaintenance_cmbBankAcctType.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.BankMaintenance_cmbBankAcctType.FormattingEnabled = true;
            this.BankMaintenance_cmbBankAcctType.IntegralHeight = false;
            this.BankMaintenance_cmbBankAcctType.ItemHeight = 23;
            this.BankMaintenance_cmbBankAcctType.Location = new System.Drawing.Point(167, 182);
            this.BankMaintenance_cmbBankAcctType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_cmbBankAcctType.Name = "BankMaintenance_cmbBankAcctType";
            this.BankMaintenance_cmbBankAcctType.Size = new System.Drawing.Size(283, 29);
            this.BankMaintenance_cmbBankAcctType.TabIndex = 278;
            this.BankMaintenance_cmbBankAcctType.UseSelectable = true;
            this.BankMaintenance_cmbBankAcctType.SelectionChangeCommitted += new System.EventHandler(this.BankMaintenance_cmbBankAcctType_SelectionChangeCommitted);
            // 
            // BankMaintenance_cmbCurrency
            // 
            this.BankMaintenance_cmbCurrency.DropDownHeight = 107;
            this.BankMaintenance_cmbCurrency.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.BankMaintenance_cmbCurrency.FormattingEnabled = true;
            this.BankMaintenance_cmbCurrency.IntegralHeight = false;
            this.BankMaintenance_cmbCurrency.ItemHeight = 23;
            this.BankMaintenance_cmbCurrency.Items.AddRange(new object[] {
            "PHP"});
            this.BankMaintenance_cmbCurrency.Location = new System.Drawing.Point(167, 154);
            this.BankMaintenance_cmbCurrency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_cmbCurrency.Name = "BankMaintenance_cmbCurrency";
            this.BankMaintenance_cmbCurrency.Size = new System.Drawing.Size(283, 29);
            this.BankMaintenance_cmbCurrency.TabIndex = 277;
            this.BankMaintenance_cmbCurrency.UseSelectable = true;
            // 
            // BankMaintenance_cmbBank
            // 
            this.BankMaintenance_cmbBank.DropDownHeight = 107;
            this.BankMaintenance_cmbBank.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.BankMaintenance_cmbBank.FormattingEnabled = true;
            this.BankMaintenance_cmbBank.IntegralHeight = false;
            this.BankMaintenance_cmbBank.ItemHeight = 23;
            this.BankMaintenance_cmbBank.Location = new System.Drawing.Point(167, 126);
            this.BankMaintenance_cmbBank.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_cmbBank.Name = "BankMaintenance_cmbBank";
            this.BankMaintenance_cmbBank.Size = new System.Drawing.Size(283, 29);
            this.BankMaintenance_cmbBank.TabIndex = 282;
            this.BankMaintenance_cmbBank.UseSelectable = true;
            this.BankMaintenance_cmbBank.SelectionChangeCommitted += new System.EventHandler(this.BankMaintenance_cmbBank_SelectionChangeCommitted);
            // 
            // BankMaintenance_txtAccountNo
            // 
            // 
            // 
            // 
            this.BankMaintenance_txtAccountNo.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BankMaintenance_txtAccountNo.CustomButton.Image = null;
            this.BankMaintenance_txtAccountNo.CustomButton.Location = new System.Drawing.Point(258, 2);
            this.BankMaintenance_txtAccountNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_txtAccountNo.CustomButton.Name = "";
            this.BankMaintenance_txtAccountNo.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.BankMaintenance_txtAccountNo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.BankMaintenance_txtAccountNo.CustomButton.TabIndex = 1;
            this.BankMaintenance_txtAccountNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.BankMaintenance_txtAccountNo.CustomButton.UseSelectable = true;
            this.BankMaintenance_txtAccountNo.CustomButton.Visible = false;
            this.BankMaintenance_txtAccountNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.BankMaintenance_txtAccountNo.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.BankMaintenance_txtAccountNo.Lines = new string[0];
            this.BankMaintenance_txtAccountNo.Location = new System.Drawing.Point(167, 99);
            this.BankMaintenance_txtAccountNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BankMaintenance_txtAccountNo.MaxLength = 32767;
            this.BankMaintenance_txtAccountNo.Name = "BankMaintenance_txtAccountNo";
            this.BankMaintenance_txtAccountNo.PasswordChar = '\0';
            this.BankMaintenance_txtAccountNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.BankMaintenance_txtAccountNo.SelectedText = "";
            this.BankMaintenance_txtAccountNo.SelectionLength = 0;
            this.BankMaintenance_txtAccountNo.SelectionStart = 0;
            this.BankMaintenance_txtAccountNo.ShortcutsEnabled = true;
            this.BankMaintenance_txtAccountNo.Size = new System.Drawing.Size(284, 28);
            this.BankMaintenance_txtAccountNo.TabIndex = 274;
            this.BankMaintenance_txtAccountNo.UseSelectable = true;
            this.BankMaintenance_txtAccountNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.BankMaintenance_txtAccountNo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.BankMaintenance_txtAccountNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.BankMaintenance_txtAccountNo_KeyDown);
            // 
            // pnl_PLIBankMaintTools
            // 
            this.pnl_PLIBankMaintTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_PLIBankMaintTools.Controls.Add(this.btn_PLIBankMaintClear);
            this.pnl_PLIBankMaintTools.Controls.Add(this.btn_PLIBankMaintLookUp);
            this.pnl_PLIBankMaintTools.Controls.Add(this.btn_PLIBankMaintRefresh);
            this.pnl_PLIBankMaintTools.Controls.Add(this.btn_PLIBankMaintSave);
            this.pnl_PLIBankMaintTools.Controls.Add(this.btn_PLIBankMaintDelete);
            this.pnl_PLIBankMaintTools.Controls.Add(this.btn_PLIBankMaintEdit);
            this.pnl_PLIBankMaintTools.Controls.Add(this.btn_PLIBankMaintAdd);
            this.pnl_PLIBankMaintTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_PLIBankMaintTools.Location = new System.Drawing.Point(0, 0);
            this.pnl_PLIBankMaintTools.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_PLIBankMaintTools.Name = "pnl_PLIBankMaintTools";
            this.pnl_PLIBankMaintTools.Size = new System.Drawing.Size(1233, 49);
            this.pnl_PLIBankMaintTools.TabIndex = 320;
            // 
            // btn_PLIBankMaintClear
            // 
            this.btn_PLIBankMaintClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PLIBankMaintClear.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_PLIBankMaintClear.FlatAppearance.BorderSize = 0;
            this.btn_PLIBankMaintClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_PLIBankMaintClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_PLIBankMaintClear.Image = ((System.Drawing.Image)(resources.GetObject("btn_PLIBankMaintClear.Image")));
            this.btn_PLIBankMaintClear.Location = new System.Drawing.Point(312, 0);
            this.btn_PLIBankMaintClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_PLIBankMaintClear.Name = "btn_PLIBankMaintClear";
            this.btn_PLIBankMaintClear.Size = new System.Drawing.Size(52, 49);
            this.btn_PLIBankMaintClear.TabIndex = 284;
            this.metroToolTip1.SetToolTip(this.btn_PLIBankMaintClear, "Clear");
            this.btn_PLIBankMaintClear.UseVisualStyleBackColor = true;
            this.btn_PLIBankMaintClear.Click += new System.EventHandler(this.btn_PLIBankMaintClear_Click);
            // 
            // btn_PLIBankMaintLookUp
            // 
            this.btn_PLIBankMaintLookUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PLIBankMaintLookUp.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_PLIBankMaintLookUp.FlatAppearance.BorderSize = 0;
            this.btn_PLIBankMaintLookUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_PLIBankMaintLookUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_PLIBankMaintLookUp.Image = ((System.Drawing.Image)(resources.GetObject("btn_PLIBankMaintLookUp.Image")));
            this.btn_PLIBankMaintLookUp.Location = new System.Drawing.Point(260, 0);
            this.btn_PLIBankMaintLookUp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_PLIBankMaintLookUp.Name = "btn_PLIBankMaintLookUp";
            this.btn_PLIBankMaintLookUp.Size = new System.Drawing.Size(52, 49);
            this.btn_PLIBankMaintLookUp.TabIndex = 280;
            this.metroToolTip1.SetToolTip(this.btn_PLIBankMaintLookUp, "Search");
            this.btn_PLIBankMaintLookUp.UseVisualStyleBackColor = true;
            this.btn_PLIBankMaintLookUp.Click += new System.EventHandler(this.btn_PLIBankMaintLookUp_Click);
            // 
            // btn_PLIBankMaintRefresh
            // 
            this.btn_PLIBankMaintRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PLIBankMaintRefresh.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_PLIBankMaintRefresh.FlatAppearance.BorderSize = 0;
            this.btn_PLIBankMaintRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_PLIBankMaintRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_PLIBankMaintRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btn_PLIBankMaintRefresh.Image")));
            this.btn_PLIBankMaintRefresh.Location = new System.Drawing.Point(208, 0);
            this.btn_PLIBankMaintRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_PLIBankMaintRefresh.Name = "btn_PLIBankMaintRefresh";
            this.btn_PLIBankMaintRefresh.Size = new System.Drawing.Size(52, 49);
            this.btn_PLIBankMaintRefresh.TabIndex = 287;
            this.metroToolTip1.SetToolTip(this.btn_PLIBankMaintRefresh, "Refresh");
            this.btn_PLIBankMaintRefresh.UseVisualStyleBackColor = true;
            this.btn_PLIBankMaintRefresh.Click += new System.EventHandler(this.btn_PLIBankMaintRefresh_Click);
            // 
            // btn_PLIBankMaintSave
            // 
            this.btn_PLIBankMaintSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PLIBankMaintSave.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_PLIBankMaintSave.FlatAppearance.BorderSize = 0;
            this.btn_PLIBankMaintSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_PLIBankMaintSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_PLIBankMaintSave.Image = ((System.Drawing.Image)(resources.GetObject("btn_PLIBankMaintSave.Image")));
            this.btn_PLIBankMaintSave.Location = new System.Drawing.Point(156, 0);
            this.btn_PLIBankMaintSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_PLIBankMaintSave.Name = "btn_PLIBankMaintSave";
            this.btn_PLIBankMaintSave.Size = new System.Drawing.Size(52, 49);
            this.btn_PLIBankMaintSave.TabIndex = 286;
            this.metroToolTip1.SetToolTip(this.btn_PLIBankMaintSave, "Save");
            this.btn_PLIBankMaintSave.UseVisualStyleBackColor = true;
            this.btn_PLIBankMaintSave.Click += new System.EventHandler(this.btn_PLIBankMaintSave_Click);
            // 
            // btn_PLIBankMaintDelete
            // 
            this.btn_PLIBankMaintDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PLIBankMaintDelete.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_PLIBankMaintDelete.FlatAppearance.BorderSize = 0;
            this.btn_PLIBankMaintDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_PLIBankMaintDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_PLIBankMaintDelete.Image = ((System.Drawing.Image)(resources.GetObject("btn_PLIBankMaintDelete.Image")));
            this.btn_PLIBankMaintDelete.Location = new System.Drawing.Point(104, 0);
            this.btn_PLIBankMaintDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_PLIBankMaintDelete.Name = "btn_PLIBankMaintDelete";
            this.btn_PLIBankMaintDelete.Size = new System.Drawing.Size(52, 49);
            this.btn_PLIBankMaintDelete.TabIndex = 283;
            this.metroToolTip1.SetToolTip(this.btn_PLIBankMaintDelete, "Delete");
            this.btn_PLIBankMaintDelete.UseVisualStyleBackColor = true;
            this.btn_PLIBankMaintDelete.Click += new System.EventHandler(this.btn_PLIBankMaintDelete_Click);
            // 
            // btn_PLIBankMaintEdit
            // 
            this.btn_PLIBankMaintEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PLIBankMaintEdit.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_PLIBankMaintEdit.FlatAppearance.BorderSize = 0;
            this.btn_PLIBankMaintEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_PLIBankMaintEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_PLIBankMaintEdit.Image = ((System.Drawing.Image)(resources.GetObject("btn_PLIBankMaintEdit.Image")));
            this.btn_PLIBankMaintEdit.Location = new System.Drawing.Point(52, 0);
            this.btn_PLIBankMaintEdit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_PLIBankMaintEdit.Name = "btn_PLIBankMaintEdit";
            this.btn_PLIBankMaintEdit.Size = new System.Drawing.Size(52, 49);
            this.btn_PLIBankMaintEdit.TabIndex = 282;
            this.metroToolTip1.SetToolTip(this.btn_PLIBankMaintEdit, "Edit");
            this.btn_PLIBankMaintEdit.UseVisualStyleBackColor = true;
            this.btn_PLIBankMaintEdit.Click += new System.EventHandler(this.btn_PLIBankMaintEdit_Click);
            // 
            // btn_PLIBankMaintAdd
            // 
            this.btn_PLIBankMaintAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PLIBankMaintAdd.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_PLIBankMaintAdd.FlatAppearance.BorderSize = 0;
            this.btn_PLIBankMaintAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_PLIBankMaintAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_PLIBankMaintAdd.Image = ((System.Drawing.Image)(resources.GetObject("btn_PLIBankMaintAdd.Image")));
            this.btn_PLIBankMaintAdd.Location = new System.Drawing.Point(0, 0);
            this.btn_PLIBankMaintAdd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_PLIBankMaintAdd.Name = "btn_PLIBankMaintAdd";
            this.btn_PLIBankMaintAdd.Size = new System.Drawing.Size(52, 49);
            this.btn_PLIBankMaintAdd.TabIndex = 281;
            this.metroToolTip1.SetToolTip(this.btn_PLIBankMaintAdd, "New");
            this.btn_PLIBankMaintAdd.UseVisualStyleBackColor = true;
            this.btn_PLIBankMaintAdd.Click += new System.EventHandler(this.btn_PLIBankMaintAdd_Click);
            // 
            // metroLabel12
            // 
            this.metroLabel12.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel12.Location = new System.Drawing.Point(519, 181);
            this.metroLabel12.Name = "metroLabel12";
            this.metroLabel12.Size = new System.Drawing.Size(163, 29);
            this.metroLabel12.TabIndex = 285;
            this.metroLabel12.Text = "Fund Transfer Type:";
            this.metroLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel12.UseCustomBackColor = true;
            this.metroLabel12.UseCustomForeColor = true;
            // 
            // metroLabel11
            // 
            this.metroLabel11.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel11.Location = new System.Drawing.Point(519, 154);
            this.metroLabel11.Name = "metroLabel11";
            this.metroLabel11.Size = new System.Drawing.Size(163, 28);
            this.metroLabel11.TabIndex = 284;
            this.metroLabel11.Text = "Last Used Check No.:";
            this.metroLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel11.UseCustomBackColor = true;
            this.metroLabel11.UseCustomForeColor = true;
            // 
            // metroLabel7
            // 
            this.metroLabel7.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel7.Location = new System.Drawing.Point(519, 127);
            this.metroLabel7.Name = "metroLabel7";
            this.metroLabel7.Size = new System.Drawing.Size(163, 28);
            this.metroLabel7.TabIndex = 276;
            this.metroLabel7.Text = "Account Code:";
            this.metroLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel7.UseCustomBackColor = true;
            this.metroLabel7.UseCustomForeColor = true;
            // 
            // metroLabel8
            // 
            this.metroLabel8.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel8.Location = new System.Drawing.Point(519, 99);
            this.metroLabel8.Name = "metroLabel8";
            this.metroLabel8.Size = new System.Drawing.Size(163, 29);
            this.metroLabel8.TabIndex = 275;
            this.metroLabel8.Text = "Payment Type:";
            this.metroLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel8.UseCustomBackColor = true;
            this.metroLabel8.UseCustomForeColor = true;
            // 
            // metroLabel6
            // 
            this.metroLabel6.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel6.Location = new System.Drawing.Point(5, 210);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(163, 29);
            this.metroLabel6.TabIndex = 273;
            this.metroLabel6.Text = "Branch Code:";
            this.metroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel6.UseCustomBackColor = true;
            this.metroLabel6.UseCustomForeColor = true;
            // 
            // metroLabel5
            // 
            this.metroLabel5.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel5.Location = new System.Drawing.Point(5, 182);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(163, 29);
            this.metroLabel5.TabIndex = 272;
            this.metroLabel5.Text = "Bank Account Type:";
            this.metroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel5.UseCustomBackColor = true;
            this.metroLabel5.UseCustomForeColor = true;
            // 
            // metroLabel4
            // 
            this.metroLabel4.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel4.Location = new System.Drawing.Point(5, 154);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(163, 29);
            this.metroLabel4.TabIndex = 271;
            this.metroLabel4.Text = "Currency:";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(5, 126);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(163, 29);
            this.metroLabel3.TabIndex = 270;
            this.metroLabel3.Text = "Bank:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(5, 99);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(163, 28);
            this.metroLabel2.TabIndex = 269;
            this.metroLabel2.Text = "Account Number:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // pnl_TabHeader
            // 
            this.pnl_TabHeader.Controls.Add(this.TabControl_Header);
            this.pnl_TabHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_TabHeader.Location = new System.Drawing.Point(41, 62);
            this.pnl_TabHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_TabHeader.Name = "pnl_TabHeader";
            this.pnl_TabHeader.Size = new System.Drawing.Size(1247, 49);
            this.pnl_TabHeader.TabIndex = 135;
            // 
            // TabControl_Header
            // 
            this.TabControl_Header.BaseTabControl = this.TabControl_Body;
            this.TabControl_Header.Depth = 0;
            this.TabControl_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Header.Location = new System.Drawing.Point(0, 0);
            this.TabControl_Header.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TabControl_Header.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Header.Name = "TabControl_Header";
            this.TabControl_Header.Size = new System.Drawing.Size(1247, 49);
            this.TabControl_Header.TabIndex = 0;
            // 
            // RightSidePanel
            // 
            this.RightSidePanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.RightSidePanel.HorizontalScrollbarBarColor = true;
            this.RightSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.HorizontalScrollbarSize = 12;
            this.RightSidePanel.Location = new System.Drawing.Point(1288, 62);
            this.RightSidePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.RightSidePanel.Name = "RightSidePanel";
            this.RightSidePanel.Size = new System.Drawing.Size(41, 603);
            this.RightSidePanel.TabIndex = 133;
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
            this.LeftSidePanel.Location = new System.Drawing.Point(0, 62);
            this.LeftSidePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.LeftSidePanel.Name = "LeftSidePanel";
            this.LeftSidePanel.Size = new System.Drawing.Size(41, 603);
            this.LeftSidePanel.TabIndex = 132;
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
            this.HeaderPanel.Size = new System.Drawing.Size(1329, 62);
            this.HeaderPanel.TabIndex = 131;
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
            this.pnlSeperator.Location = new System.Drawing.Point(3, 4);
            this.pnlSeperator.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlSeperator.Name = "pnlSeperator";
            this.pnlSeperator.Size = new System.Drawing.Size(1322, 6);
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
            this.btnbk1.Location = new System.Drawing.Point(1211, 7);
            this.btnbk1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnbk1.Name = "btnbk1";
            this.btnbk1.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btnbk1.NoFocusImage")));
            this.btnbk1.Size = new System.Drawing.Size(114, 52);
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
            this.metroLabel1.Location = new System.Drawing.Point(21, 7);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(254, 52);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "&BANK MAINTENANCE";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // pnlPLIBankMaintMainPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.BankCheckAccountsPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlPLIBankMaintMainPanel";
            this.Size = new System.Drawing.Size(1329, 665);
            this.Load += new System.EventHandler(this.pnlPLIBankMaintMainPanel_Load);
            this.BankCheckAccountsPanel.ResumeLayout(false);
            this.TabControl_Body.ResumeLayout(false);
            this.tab_PLIBankMaintenance.ResumeLayout(false);
            this.PLIBankMaintenancePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.BankMaintenance_txtBookletSize)).EndInit();
            this.pnl_PLIBankMaintTools.ResumeLayout(false);
            this.pnl_TabHeader.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel BankCheckAccountsPanel;
        private MetroFramework.Controls.MetroPanel RightSidePanel;
        private MetroFramework.Controls.MetroPanel LeftSidePanel;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel pnlSeperator;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Components.MetroToolTip metroToolTip1;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Panel PLIBankMaintenancePanel;
        private MetroFramework.Controls.MetroComboBox BankMaintenance_cmbFundType;
        private MetroFramework.Controls.MetroTextBox BankMaintenance_txtLastUsedCheckNo;
        private MetroFramework.Controls.MetroTextBox BankMaintenance_txtAcctCode;
        private MetroFramework.Controls.MetroComboBox BankMaintenance_cmbPaymentType;
        private MetroFramework.Controls.MetroLabel metroLabel12;
        private MetroFramework.Controls.MetroLabel metroLabel11;
        private MetroFramework.Controls.MetroComboBox BankMaintenance_cmbBranchCode;
        private MetroFramework.Controls.MetroComboBox BankMaintenance_cmbBankAcctType;
        private MetroFramework.Controls.MetroComboBox BankMaintenance_cmbCurrency;
        private MetroFramework.Controls.MetroComboBox BankMaintenance_cmbBank;
        private MetroFramework.Controls.MetroLabel metroLabel7;
        private MetroFramework.Controls.MetroLabel metroLabel8;
        private MetroFramework.Controls.MetroTextBox BankMaintenance_txtAccountNo;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private System.Windows.Forms.Panel pnl_TabHeader;
        private MaterialSkin.Controls.MaterialTabSelector TabControl_Header;
        private MaterialSkin.Controls.MaterialTabControl TabControl_Body;
        private System.Windows.Forms.TabPage tab_PLIBankMaintenance;
        private System.Windows.Forms.Panel pnl_PLIBankMaintTools;
        private System.Windows.Forms.Button btn_PLIBankMaintRefresh;
        private System.Windows.Forms.Button btn_PLIBankMaintSave;
        private System.Windows.Forms.Button btn_PLIBankMaintClear;
        private System.Windows.Forms.Button btn_PLIBankMaintDelete;
        private System.Windows.Forms.Button btn_PLIBankMaintEdit;
        private System.Windows.Forms.Button btn_PLIBankMaintAdd;
        private System.Windows.Forms.Button btn_PLIBankMaintLookUp;
        private MetroFramework.Controls.MetroLink metroLink1;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private MetroFramework.Controls.MetroLabel metroLabel9;
        private System.Windows.Forms.NumericUpDown BankMaintenance_txtBookletSize;

    }
}
