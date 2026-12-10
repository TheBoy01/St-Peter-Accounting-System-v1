namespace SPASv1.Forms.AP
{
    partial class pnlMISP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlMISP));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.MISPMainPanel = new MetroFramework.Controls.MetroPanel();
            this.MISP_TabControl_Body = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_MultipleInvoice = new System.Windows.Forms.TabPage();
            this.MISP_pnlLoadingBody = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.MISP_lblStatus = new System.Windows.Forms.Label();
            this.MISP_LoadingProgress = new DevComponents.DotNetBar.Controls.CircularProgress();
            this.MISP_MultipleInvoicePanel = new System.Windows.Forms.Panel();
            this.MISP_pnlDetailsInfos = new System.Windows.Forms.Panel();
            this.MISP_txtPaymentNumber = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.MISP_cmbFOP = new MetroFramework.Controls.MetroComboBox();
            this.MISP_dtpCheckDate = new MetroFramework.Controls.MetroDateTime();
            this.MISP_txtCheckName = new MetroFramework.Controls.MetroTextBox();
            this.MISP_txtTotalAmount = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel22 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.MISP_pnlInvoiceGrid = new System.Windows.Forms.Panel();
            this.MISP_dgvInvoiceList = new System.Windows.Forms.DataGridView();
            this.MISP_pnlSearchVendor = new System.Windows.Forms.Panel();
            this.MISP_txtVendorID = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel9 = new MetroFramework.Controls.MetroLabel();
            this.lbl_Invoice = new System.Windows.Forms.Label();
            this.MISP_btnCompute = new System.Windows.Forms.Button();
            this.MISP_pnlTools = new System.Windows.Forms.Panel();
            this.MISP_btnPrint = new System.Windows.Forms.Button();
            this.MISP_btnSave = new System.Windows.Forms.Button();
            this.MISP_btnRefresh = new System.Windows.Forms.Button();
            this.pnl_TabHeader = new System.Windows.Forms.Panel();
            this.TabControl_Header = new MaterialSkin.Controls.MaterialTabSelector();
            this.RightSidePanel = new MetroFramework.Controls.MetroPanel();
            this.LeftSidePanel = new MetroFramework.Controls.MetroPanel();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.metroPanel3 = new MetroFramework.Controls.MetroPanel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.MISPMainPanel.SuspendLayout();
            this.MISP_TabControl_Body.SuspendLayout();
            this.tab_MultipleInvoice.SuspendLayout();
            this.MISP_pnlLoadingBody.SuspendLayout();
            this.MISP_MultipleInvoicePanel.SuspendLayout();
            this.MISP_pnlDetailsInfos.SuspendLayout();
            this.MISP_pnlInvoiceGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MISP_dgvInvoiceList)).BeginInit();
            this.MISP_pnlSearchVendor.SuspendLayout();
            this.MISP_pnlTools.SuspendLayout();
            this.pnl_TabHeader.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // BGWorker
            // 
            this.BGWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_DoWork);
            this.BGWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_RunWorkerCompleted);
            // 
            // MISPMainPanel
            // 
            this.MISPMainPanel.Controls.Add(this.MISP_TabControl_Body);
            this.MISPMainPanel.Controls.Add(this.pnl_TabHeader);
            this.MISPMainPanel.Controls.Add(this.RightSidePanel);
            this.MISPMainPanel.Controls.Add(this.LeftSidePanel);
            this.MISPMainPanel.Controls.Add(this.HeaderPanel);
            this.MISPMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MISPMainPanel.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MISPMainPanel.HorizontalScrollbarBarColor = true;
            this.MISPMainPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.MISPMainPanel.HorizontalScrollbarSize = 15;
            this.MISPMainPanel.Location = new System.Drawing.Point(0, 0);
            this.MISPMainPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISPMainPanel.Name = "MISPMainPanel";
            this.MISPMainPanel.Size = new System.Drawing.Size(1329, 665);
            this.MISPMainPanel.TabIndex = 2;
            this.MISPMainPanel.VerticalScrollbarBarColor = true;
            this.MISPMainPanel.VerticalScrollbarHighlightOnWheel = false;
            this.MISPMainPanel.VerticalScrollbarSize = 14;
            // 
            // MISP_TabControl_Body
            // 
            this.MISP_TabControl_Body.Controls.Add(this.tab_MultipleInvoice);
            this.MISP_TabControl_Body.Depth = 0;
            this.MISP_TabControl_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MISP_TabControl_Body.Location = new System.Drawing.Point(48, 136);
            this.MISP_TabControl_Body.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_TabControl_Body.MouseState = MaterialSkin.MouseState.HOVER;
            this.MISP_TabControl_Body.Name = "MISP_TabControl_Body";
            this.MISP_TabControl_Body.SelectedIndex = 0;
            this.MISP_TabControl_Body.Size = new System.Drawing.Size(1233, 529);
            this.MISP_TabControl_Body.TabIndex = 136;
            // 
            // tab_MultipleInvoice
            // 
            this.tab_MultipleInvoice.Controls.Add(this.MISP_pnlLoadingBody);
            this.tab_MultipleInvoice.Controls.Add(this.MISP_MultipleInvoicePanel);
            this.tab_MultipleInvoice.Location = new System.Drawing.Point(4, 25);
            this.tab_MultipleInvoice.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.tab_MultipleInvoice.Name = "tab_MultipleInvoice";
            this.tab_MultipleInvoice.Padding = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.tab_MultipleInvoice.Size = new System.Drawing.Size(1225, 500);
            this.tab_MultipleInvoice.TabIndex = 0;
            this.tab_MultipleInvoice.Text = "Multiple APV";
            this.tab_MultipleInvoice.UseVisualStyleBackColor = true;
            // 
            // MISP_pnlLoadingBody
            // 
            this.MISP_pnlLoadingBody.BackColor = System.Drawing.Color.White;
            this.MISP_pnlLoadingBody.Controls.Add(this.label5);
            this.MISP_pnlLoadingBody.Controls.Add(this.button1);
            this.MISP_pnlLoadingBody.Controls.Add(this.MISP_lblStatus);
            this.MISP_pnlLoadingBody.Controls.Add(this.MISP_LoadingProgress);
            this.MISP_pnlLoadingBody.Location = new System.Drawing.Point(515, 191);
            this.MISP_pnlLoadingBody.Margin = new System.Windows.Forms.Padding(4);
            this.MISP_pnlLoadingBody.Name = "MISP_pnlLoadingBody";
            this.MISP_pnlLoadingBody.Size = new System.Drawing.Size(298, 153);
            this.MISP_pnlLoadingBody.TabIndex = 60044;
            this.MISP_pnlLoadingBody.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(107, 129);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 289;
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(263, 0);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(35, 35);
            this.button1.TabIndex = 288;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            // 
            // MISP_lblStatus
            // 
            this.MISP_lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.MISP_lblStatus.Location = new System.Drawing.Point(0, 103);
            this.MISP_lblStatus.Name = "MISP_lblStatus";
            this.MISP_lblStatus.Size = new System.Drawing.Size(298, 50);
            this.MISP_lblStatus.TabIndex = 2;
            this.MISP_lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // MISP_LoadingProgress
            // 
            // 
            // 
            // 
            this.MISP_LoadingProgress.BackgroundStyle.Class = "";
            this.MISP_LoadingProgress.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.MISP_LoadingProgress.Location = new System.Drawing.Point(78, 6);
            this.MISP_LoadingProgress.Name = "MISP_LoadingProgress";
            this.MISP_LoadingProgress.ProgressBarType = DevComponents.DotNetBar.eCircularProgressType.Dot;
            this.MISP_LoadingProgress.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.MISP_LoadingProgress.Size = new System.Drawing.Size(138, 84);
            this.MISP_LoadingProgress.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP;
            this.MISP_LoadingProgress.TabIndex = 1;
            // 
            // MISP_MultipleInvoicePanel
            // 
            this.MISP_MultipleInvoicePanel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.MISP_MultipleInvoicePanel.Controls.Add(this.MISP_pnlDetailsInfos);
            this.MISP_MultipleInvoicePanel.Controls.Add(this.MISP_pnlInvoiceGrid);
            this.MISP_MultipleInvoicePanel.Controls.Add(this.MISP_pnlSearchVendor);
            this.MISP_MultipleInvoicePanel.Controls.Add(this.MISP_pnlTools);
            this.MISP_MultipleInvoicePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MISP_MultipleInvoicePanel.Location = new System.Drawing.Point(3, 5);
            this.MISP_MultipleInvoicePanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_MultipleInvoicePanel.Name = "MISP_MultipleInvoicePanel";
            this.MISP_MultipleInvoicePanel.Size = new System.Drawing.Size(1219, 490);
            this.MISP_MultipleInvoicePanel.TabIndex = 268;
            // 
            // MISP_pnlDetailsInfos
            // 
            this.MISP_pnlDetailsInfos.Controls.Add(this.MISP_txtPaymentNumber);
            this.MISP_pnlDetailsInfos.Controls.Add(this.metroLabel4);
            this.MISP_pnlDetailsInfos.Controls.Add(this.MISP_cmbFOP);
            this.MISP_pnlDetailsInfos.Controls.Add(this.MISP_dtpCheckDate);
            this.MISP_pnlDetailsInfos.Controls.Add(this.MISP_txtCheckName);
            this.MISP_pnlDetailsInfos.Controls.Add(this.MISP_txtTotalAmount);
            this.MISP_pnlDetailsInfos.Controls.Add(this.metroLabel3);
            this.MISP_pnlDetailsInfos.Controls.Add(this.metroLabel2);
            this.MISP_pnlDetailsInfos.Controls.Add(this.metroLabel22);
            this.MISP_pnlDetailsInfos.Controls.Add(this.metroLabel6);
            this.MISP_pnlDetailsInfos.Dock = System.Windows.Forms.DockStyle.Top;
            this.MISP_pnlDetailsInfos.Location = new System.Drawing.Point(0, 220);
            this.MISP_pnlDetailsInfos.Name = "MISP_pnlDetailsInfos";
            this.MISP_pnlDetailsInfos.Size = new System.Drawing.Size(1219, 178);
            this.MISP_pnlDetailsInfos.TabIndex = 60040;
            // 
            // MISP_txtPaymentNumber
            // 
            this.MISP_txtPaymentNumber.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.MISP_txtPaymentNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.MISP_txtPaymentNumber.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MISP_txtPaymentNumber.CustomButton.Image = null;
            this.MISP_txtPaymentNumber.CustomButton.Location = new System.Drawing.Point(222, 1);
            this.MISP_txtPaymentNumber.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtPaymentNumber.CustomButton.Name = "";
            this.MISP_txtPaymentNumber.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.MISP_txtPaymentNumber.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.MISP_txtPaymentNumber.CustomButton.TabIndex = 1;
            this.MISP_txtPaymentNumber.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.MISP_txtPaymentNumber.CustomButton.UseSelectable = true;
            this.MISP_txtPaymentNumber.CustomButton.Visible = false;
            this.MISP_txtPaymentNumber.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.MISP_txtPaymentNumber.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.MISP_txtPaymentNumber.Lines = new string[0];
            this.MISP_txtPaymentNumber.Location = new System.Drawing.Point(201, 6);
            this.MISP_txtPaymentNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtPaymentNumber.MaxLength = 32767;
            this.MISP_txtPaymentNumber.Name = "MISP_txtPaymentNumber";
            this.MISP_txtPaymentNumber.PasswordChar = '\0';
            this.MISP_txtPaymentNumber.ReadOnly = true;
            this.MISP_txtPaymentNumber.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.MISP_txtPaymentNumber.SelectedText = "";
            this.MISP_txtPaymentNumber.SelectionLength = 0;
            this.MISP_txtPaymentNumber.SelectionStart = 0;
            this.MISP_txtPaymentNumber.ShortcutsEnabled = true;
            this.MISP_txtPaymentNumber.Size = new System.Drawing.Size(250, 29);
            this.MISP_txtPaymentNumber.TabIndex = 60046;
            this.MISP_txtPaymentNumber.UseCustomBackColor = true;
            this.MISP_txtPaymentNumber.UseSelectable = true;
            this.MISP_txtPaymentNumber.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.MISP_txtPaymentNumber.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel4
            // 
            this.metroLabel4.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel4.Location = new System.Drawing.Point(12, 6);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(194, 29);
            this.metroLabel4.TabIndex = 60045;
            this.metroLabel4.Text = "Payment Number:";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            // 
            // MISP_cmbFOP
            // 
            this.MISP_cmbFOP.DropDownHeight = 107;
            this.MISP_cmbFOP.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.MISP_cmbFOP.FormattingEnabled = true;
            this.MISP_cmbFOP.IntegralHeight = false;
            this.MISP_cmbFOP.ItemHeight = 23;
            this.MISP_cmbFOP.Location = new System.Drawing.Point(201, 99);
            this.MISP_cmbFOP.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_cmbFOP.Name = "MISP_cmbFOP";
            this.MISP_cmbFOP.Size = new System.Drawing.Size(249, 29);
            this.MISP_cmbFOP.TabIndex = 359;
            this.MISP_cmbFOP.UseSelectable = true;
            // 
            // MISP_dtpCheckDate
            // 
            this.MISP_dtpCheckDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.MISP_dtpCheckDate.Location = new System.Drawing.Point(201, 127);
            this.MISP_dtpCheckDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_dtpCheckDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.MISP_dtpCheckDate.Name = "MISP_dtpCheckDate";
            this.MISP_dtpCheckDate.Size = new System.Drawing.Size(249, 29);
            this.MISP_dtpCheckDate.TabIndex = 361;
            // 
            // MISP_txtCheckName
            // 
            this.MISP_txtCheckName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.MISP_txtCheckName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.MISP_txtCheckName.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MISP_txtCheckName.CustomButton.Image = null;
            this.MISP_txtCheckName.CustomButton.Location = new System.Drawing.Point(222, 1);
            this.MISP_txtCheckName.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtCheckName.CustomButton.Name = "";
            this.MISP_txtCheckName.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.MISP_txtCheckName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.MISP_txtCheckName.CustomButton.TabIndex = 1;
            this.MISP_txtCheckName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.MISP_txtCheckName.CustomButton.UseSelectable = true;
            this.MISP_txtCheckName.CustomButton.Visible = false;
            this.MISP_txtCheckName.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.MISP_txtCheckName.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.MISP_txtCheckName.Lines = new string[0];
            this.MISP_txtCheckName.Location = new System.Drawing.Point(201, 71);
            this.MISP_txtCheckName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtCheckName.MaxLength = 25;
            this.MISP_txtCheckName.Name = "MISP_txtCheckName";
            this.MISP_txtCheckName.PasswordChar = '\0';
            this.MISP_txtCheckName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.MISP_txtCheckName.SelectedText = "";
            this.MISP_txtCheckName.SelectionLength = 0;
            this.MISP_txtCheckName.SelectionStart = 0;
            this.MISP_txtCheckName.ShortcutsEnabled = true;
            this.MISP_txtCheckName.ShowClearButton = true;
            this.MISP_txtCheckName.Size = new System.Drawing.Size(250, 29);
            this.MISP_txtCheckName.TabIndex = 350;
            this.MISP_txtCheckName.UseCustomBackColor = true;
            this.MISP_txtCheckName.UseSelectable = true;
            this.MISP_txtCheckName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.MISP_txtCheckName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // MISP_txtTotalAmount
            // 
            this.MISP_txtTotalAmount.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.MISP_txtTotalAmount.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.MISP_txtTotalAmount.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MISP_txtTotalAmount.CustomButton.Image = null;
            this.MISP_txtTotalAmount.CustomButton.Location = new System.Drawing.Point(222, 1);
            this.MISP_txtTotalAmount.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtTotalAmount.CustomButton.Name = "";
            this.MISP_txtTotalAmount.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.MISP_txtTotalAmount.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.MISP_txtTotalAmount.CustomButton.TabIndex = 1;
            this.MISP_txtTotalAmount.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.MISP_txtTotalAmount.CustomButton.UseSelectable = true;
            this.MISP_txtTotalAmount.CustomButton.Visible = false;
            this.MISP_txtTotalAmount.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.MISP_txtTotalAmount.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.MISP_txtTotalAmount.Lines = new string[0];
            this.MISP_txtTotalAmount.Location = new System.Drawing.Point(201, 34);
            this.MISP_txtTotalAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtTotalAmount.MaxLength = 32767;
            this.MISP_txtTotalAmount.Name = "MISP_txtTotalAmount";
            this.MISP_txtTotalAmount.PasswordChar = '\0';
            this.MISP_txtTotalAmount.ReadOnly = true;
            this.MISP_txtTotalAmount.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.MISP_txtTotalAmount.SelectedText = "";
            this.MISP_txtTotalAmount.SelectionLength = 0;
            this.MISP_txtTotalAmount.SelectionStart = 0;
            this.MISP_txtTotalAmount.ShortcutsEnabled = true;
            this.MISP_txtTotalAmount.Size = new System.Drawing.Size(250, 29);
            this.MISP_txtTotalAmount.TabIndex = 352;
            this.MISP_txtTotalAmount.UseCustomBackColor = true;
            this.MISP_txtTotalAmount.UseSelectable = true;
            this.MISP_txtTotalAmount.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.MISP_txtTotalAmount.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(12, 34);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(194, 29);
            this.metroLabel3.TabIndex = 351;
            this.metroLabel3.Text = "Payment Total Amount:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(12, 71);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(194, 29);
            this.metroLabel2.TabIndex = 349;
            this.metroLabel2.Text = "Check Name:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // metroLabel22
            // 
            this.metroLabel22.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel22.Location = new System.Drawing.Point(12, 99);
            this.metroLabel22.Name = "metroLabel22";
            this.metroLabel22.Size = new System.Drawing.Size(190, 29);
            this.metroLabel22.TabIndex = 358;
            this.metroLabel22.Text = "Form of Payment:";
            this.metroLabel22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel22.UseCustomBackColor = true;
            this.metroLabel22.UseCustomForeColor = true;
            // 
            // metroLabel6
            // 
            this.metroLabel6.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel6.Location = new System.Drawing.Point(12, 127);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(194, 29);
            this.metroLabel6.TabIndex = 360;
            this.metroLabel6.Text = "Check Date Start:";
            this.metroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel6.UseCustomBackColor = true;
            this.metroLabel6.UseCustomForeColor = true;
            // 
            // MISP_pnlInvoiceGrid
            // 
            this.MISP_pnlInvoiceGrid.Controls.Add(this.MISP_dgvInvoiceList);
            this.MISP_pnlInvoiceGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.MISP_pnlInvoiceGrid.Location = new System.Drawing.Point(0, 120);
            this.MISP_pnlInvoiceGrid.Name = "MISP_pnlInvoiceGrid";
            this.MISP_pnlInvoiceGrid.Size = new System.Drawing.Size(1219, 100);
            this.MISP_pnlInvoiceGrid.TabIndex = 60039;
            // 
            // MISP_dgvInvoiceList
            // 
            this.MISP_dgvInvoiceList.AllowUserToAddRows = false;
            this.MISP_dgvInvoiceList.AllowUserToDeleteRows = false;
            this.MISP_dgvInvoiceList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.MISP_dgvInvoiceList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.MISP_dgvInvoiceList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.MISP_dgvInvoiceList.BackgroundColor = System.Drawing.Color.White;
            this.MISP_dgvInvoiceList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.MISP_dgvInvoiceList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.MISP_dgvInvoiceList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.MISP_dgvInvoiceList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.MISP_dgvInvoiceList.ColumnHeadersHeight = 30;
            this.MISP_dgvInvoiceList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.MISP_dgvInvoiceList.DefaultCellStyle = dataGridViewCellStyle3;
            this.MISP_dgvInvoiceList.Dock = System.Windows.Forms.DockStyle.Top;
            this.MISP_dgvInvoiceList.EnableHeadersVisualStyles = false;
            this.MISP_dgvInvoiceList.Location = new System.Drawing.Point(0, 0);
            this.MISP_dgvInvoiceList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_dgvInvoiceList.Name = "MISP_dgvInvoiceList";
            this.MISP_dgvInvoiceList.ReadOnly = true;
            this.MISP_dgvInvoiceList.RowHeadersVisible = false;
            this.MISP_dgvInvoiceList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.MISP_dgvInvoiceList.Size = new System.Drawing.Size(1219, 247);
            this.MISP_dgvInvoiceList.TabIndex = 79;
            this.MISP_dgvInvoiceList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.MISP_dgvInvoiceList_CellContentClick);
            this.MISP_dgvInvoiceList.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.MISP_dgvInvoiceList_RowsAdded);
            this.MISP_dgvInvoiceList.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.MISP_dgvInvoiceList_RowsRemoved);
            // 
            // MISP_pnlSearchVendor
            // 
            this.MISP_pnlSearchVendor.Controls.Add(this.MISP_txtVendorID);
            this.MISP_pnlSearchVendor.Controls.Add(this.metroLabel9);
            this.MISP_pnlSearchVendor.Controls.Add(this.lbl_Invoice);
            this.MISP_pnlSearchVendor.Controls.Add(this.MISP_btnCompute);
            this.MISP_pnlSearchVendor.Dock = System.Windows.Forms.DockStyle.Top;
            this.MISP_pnlSearchVendor.Location = new System.Drawing.Point(0, 60);
            this.MISP_pnlSearchVendor.Name = "MISP_pnlSearchVendor";
            this.MISP_pnlSearchVendor.Size = new System.Drawing.Size(1219, 60);
            this.MISP_pnlSearchVendor.TabIndex = 60038;
            // 
            // MISP_txtVendorID
            // 
            this.MISP_txtVendorID.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.MISP_txtVendorID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.MISP_txtVendorID.CustomButton.Image = null;
            this.MISP_txtVendorID.CustomButton.Location = new System.Drawing.Point(222, 1);
            this.MISP_txtVendorID.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtVendorID.CustomButton.Name = "";
            this.MISP_txtVendorID.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.MISP_txtVendorID.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.MISP_txtVendorID.CustomButton.TabIndex = 1;
            this.MISP_txtVendorID.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.MISP_txtVendorID.CustomButton.UseSelectable = true;
            this.MISP_txtVendorID.CustomButton.Visible = false;
            this.MISP_txtVendorID.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.MISP_txtVendorID.Lines = new string[0];
            this.MISP_txtVendorID.Location = new System.Drawing.Point(201, 27);
            this.MISP_txtVendorID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MISP_txtVendorID.MaxLength = 32767;
            this.MISP_txtVendorID.Name = "MISP_txtVendorID";
            this.MISP_txtVendorID.PasswordChar = '\0';
            this.MISP_txtVendorID.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.MISP_txtVendorID.SelectedText = "";
            this.MISP_txtVendorID.SelectionLength = 0;
            this.MISP_txtVendorID.SelectionStart = 0;
            this.MISP_txtVendorID.ShortcutsEnabled = true;
            this.MISP_txtVendorID.Size = new System.Drawing.Size(250, 29);
            this.MISP_txtVendorID.TabIndex = 360;
            this.MISP_txtVendorID.Tag = "SearchByVendorID";
            this.MISP_txtVendorID.UseCustomBackColor = true;
            this.MISP_txtVendorID.UseSelectable = true;
            this.MISP_txtVendorID.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.MISP_txtVendorID.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.MISP_txtVendorID.Enter += new System.EventHandler(this.MISP_txtVendorID_Enter);
            this.MISP_txtVendorID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SIMP_txtSearchAPVNo_KeyDown);
            this.MISP_txtVendorID.Leave += new System.EventHandler(this.MISP_txtVendorID_Leave);
            // 
            // metroLabel9
            // 
            this.metroLabel9.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel9.Location = new System.Drawing.Point(12, 27);
            this.metroLabel9.Name = "metroLabel9";
            this.metroLabel9.Size = new System.Drawing.Size(190, 29);
            this.metroLabel9.TabIndex = 361;
            this.metroLabel9.Text = "Vendor ID:";
            this.metroLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel9.UseCustomBackColor = true;
            this.metroLabel9.UseCustomForeColor = true;
            // 
            // lbl_Invoice
            // 
            this.lbl_Invoice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Invoice.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Invoice.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_Invoice.Location = new System.Drawing.Point(0, 0);
            this.lbl_Invoice.Name = "lbl_Invoice";
            this.lbl_Invoice.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Invoice.Size = new System.Drawing.Size(1219, 27);
            this.lbl_Invoice.TabIndex = 359;
            this.lbl_Invoice.Text = "Search Vendor ID";
            this.lbl_Invoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MISP_btnCompute
            // 
            this.MISP_btnCompute.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MISP_btnCompute.FlatAppearance.BorderSize = 0;
            this.MISP_btnCompute.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.MISP_btnCompute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MISP_btnCompute.Image = ((System.Drawing.Image)(resources.GetObject("MISP_btnCompute.Image")));
            this.MISP_btnCompute.Location = new System.Drawing.Point(452, 21);
            this.MISP_btnCompute.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_btnCompute.Name = "MISP_btnCompute";
            this.MISP_btnCompute.Size = new System.Drawing.Size(48, 43);
            this.MISP_btnCompute.TabIndex = 363;
            this.MISP_btnCompute.UseVisualStyleBackColor = true;
            this.MISP_btnCompute.Visible = false;
            this.MISP_btnCompute.Click += new System.EventHandler(this.MISP_btnCompute_Click);
            // 
            // MISP_pnlTools
            // 
            this.MISP_pnlTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.MISP_pnlTools.Controls.Add(this.MISP_btnPrint);
            this.MISP_pnlTools.Controls.Add(this.MISP_btnSave);
            this.MISP_pnlTools.Controls.Add(this.MISP_btnRefresh);
            this.MISP_pnlTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.MISP_pnlTools.Location = new System.Drawing.Point(0, 0);
            this.MISP_pnlTools.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_pnlTools.Name = "MISP_pnlTools";
            this.MISP_pnlTools.Size = new System.Drawing.Size(1219, 60);
            this.MISP_pnlTools.TabIndex = 320;
            // 
            // MISP_btnPrint
            // 
            this.MISP_btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MISP_btnPrint.Dock = System.Windows.Forms.DockStyle.Left;
            this.MISP_btnPrint.FlatAppearance.BorderSize = 0;
            this.MISP_btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.MISP_btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MISP_btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("MISP_btnPrint.Image")));
            this.MISP_btnPrint.Location = new System.Drawing.Point(122, 0);
            this.MISP_btnPrint.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_btnPrint.Name = "MISP_btnPrint";
            this.MISP_btnPrint.Size = new System.Drawing.Size(61, 60);
            this.MISP_btnPrint.TabIndex = 364;
            this.MISP_btnPrint.UseVisualStyleBackColor = true;
            this.MISP_btnPrint.Visible = false;
            this.MISP_btnPrint.Click += new System.EventHandler(this.MISP_btnPrint_Click);
            // 
            // MISP_btnSave
            // 
            this.MISP_btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MISP_btnSave.Dock = System.Windows.Forms.DockStyle.Left;
            this.MISP_btnSave.FlatAppearance.BorderSize = 0;
            this.MISP_btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.MISP_btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MISP_btnSave.Image = ((System.Drawing.Image)(resources.GetObject("MISP_btnSave.Image")));
            this.MISP_btnSave.Location = new System.Drawing.Point(61, 0);
            this.MISP_btnSave.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_btnSave.Name = "MISP_btnSave";
            this.MISP_btnSave.Size = new System.Drawing.Size(61, 60);
            this.MISP_btnSave.TabIndex = 289;
            this.MISP_btnSave.UseVisualStyleBackColor = true;
            this.MISP_btnSave.Visible = false;
            this.MISP_btnSave.Click += new System.EventHandler(this.MISP_btnSave_Click);
            // 
            // MISP_btnRefresh
            // 
            this.MISP_btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MISP_btnRefresh.Dock = System.Windows.Forms.DockStyle.Left;
            this.MISP_btnRefresh.FlatAppearance.BorderSize = 0;
            this.MISP_btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.MISP_btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MISP_btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("MISP_btnRefresh.Image")));
            this.MISP_btnRefresh.Location = new System.Drawing.Point(0, 0);
            this.MISP_btnRefresh.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MISP_btnRefresh.Name = "MISP_btnRefresh";
            this.MISP_btnRefresh.Size = new System.Drawing.Size(61, 60);
            this.MISP_btnRefresh.TabIndex = 287;
            this.MISP_btnRefresh.UseVisualStyleBackColor = true;
            this.MISP_btnRefresh.Click += new System.EventHandler(this.MISP_btnRefresh_Click);
            // 
            // pnl_TabHeader
            // 
            this.pnl_TabHeader.Controls.Add(this.TabControl_Header);
            this.pnl_TabHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_TabHeader.Location = new System.Drawing.Point(48, 76);
            this.pnl_TabHeader.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_TabHeader.Name = "pnl_TabHeader";
            this.pnl_TabHeader.Size = new System.Drawing.Size(1233, 60);
            this.pnl_TabHeader.TabIndex = 135;
            // 
            // TabControl_Header
            // 
            this.TabControl_Header.BaseTabControl = this.MISP_TabControl_Body;
            this.TabControl_Header.Depth = 0;
            this.TabControl_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Header.Location = new System.Drawing.Point(0, 0);
            this.TabControl_Header.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TabControl_Header.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Header.Name = "TabControl_Header";
            this.TabControl_Header.Size = new System.Drawing.Size(1233, 60);
            this.TabControl_Header.TabIndex = 0;
            // 
            // RightSidePanel
            // 
            this.RightSidePanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.RightSidePanel.HorizontalScrollbarBarColor = true;
            this.RightSidePanel.HorizontalScrollbarHighlightOnWheel = false;
            this.RightSidePanel.HorizontalScrollbarSize = 15;
            this.RightSidePanel.Location = new System.Drawing.Point(1281, 76);
            this.RightSidePanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.RightSidePanel.Name = "RightSidePanel";
            this.RightSidePanel.Size = new System.Drawing.Size(48, 589);
            this.RightSidePanel.TabIndex = 133;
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
            this.LeftSidePanel.Location = new System.Drawing.Point(0, 76);
            this.LeftSidePanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.LeftSidePanel.Name = "LeftSidePanel";
            this.LeftSidePanel.Size = new System.Drawing.Size(48, 589);
            this.LeftSidePanel.TabIndex = 132;
            this.LeftSidePanel.VerticalScrollbarBarColor = true;
            this.LeftSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.VerticalScrollbarSize = 14;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.metroPanel3);
            this.HeaderPanel.Controls.Add(this.btnbk1);
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 15;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(1329, 76);
            this.HeaderPanel.TabIndex = 131;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 14;
            // 
            // metroPanel3
            // 
            this.metroPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.metroPanel3.BackColor = System.Drawing.Color.DarkOrange;
            this.metroPanel3.HorizontalScrollbarBarColor = true;
            this.metroPanel3.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel3.HorizontalScrollbarSize = 15;
            this.metroPanel3.Location = new System.Drawing.Point(3, 5);
            this.metroPanel3.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroPanel3.Name = "metroPanel3";
            this.metroPanel3.Size = new System.Drawing.Size(1321, 7);
            this.metroPanel3.TabIndex = 4;
            this.metroPanel3.UseCustomBackColor = true;
            this.metroPanel3.VerticalScrollbarBarColor = true;
            this.metroPanel3.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel3.VerticalScrollbarSize = 14;
            // 
            // btnbk1
            // 
            this.btnbk1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(1192, 9);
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
            this.metroLabel1.Size = new System.Drawing.Size(511, 64);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "&MULTIPLE APV - SINGLE PAYMENT";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // pnlMISP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.MISPMainPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlMISP";
            this.Size = new System.Drawing.Size(1329, 665);
            this.Load += new System.EventHandler(this.pnlMISP_Load);
            this.MISPMainPanel.ResumeLayout(false);
            this.MISP_TabControl_Body.ResumeLayout(false);
            this.tab_MultipleInvoice.ResumeLayout(false);
            this.MISP_pnlLoadingBody.ResumeLayout(false);
            this.MISP_pnlLoadingBody.PerformLayout();
            this.MISP_MultipleInvoicePanel.ResumeLayout(false);
            this.MISP_pnlDetailsInfos.ResumeLayout(false);
            this.MISP_pnlInvoiceGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MISP_dgvInvoiceList)).EndInit();
            this.MISP_pnlSearchVendor.ResumeLayout(false);
            this.MISP_pnlTools.ResumeLayout(false);
            this.pnl_TabHeader.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel metroPanel3;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroPanel LeftSidePanel;
        private MetroFramework.Controls.MetroPanel RightSidePanel;
        private MetroFramework.Controls.MetroPanel MISPMainPanel;
        private MaterialSkin.Controls.MaterialTabControl MISP_TabControl_Body;
        private System.Windows.Forms.TabPage tab_MultipleInvoice;
        private System.Windows.Forms.Panel MISP_MultipleInvoicePanel;
        private System.Windows.Forms.Panel MISP_pnlTools;
        private System.Windows.Forms.Button MISP_btnSave;
        private System.Windows.Forms.Button MISP_btnRefresh;
        private System.Windows.Forms.Panel pnl_TabHeader;
        private MaterialSkin.Controls.MaterialTabSelector TabControl_Header;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Panel MISP_pnlSearchVendor;
        private MetroFramework.Controls.MetroTextBox MISP_txtVendorID;
        private MetroFramework.Controls.MetroLabel metroLabel9;
        private System.Windows.Forms.Panel MISP_pnlDetailsInfos;
        private MetroFramework.Controls.MetroTextBox MISP_txtTotalAmount;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroTextBox MISP_txtCheckName;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroComboBox MISP_cmbFOP;
        private MetroFramework.Controls.MetroLabel metroLabel22;
        private MetroFramework.Controls.MetroDateTime MISP_dtpCheckDate;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private System.Windows.Forms.Button MISP_btnPrint;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private System.Windows.Forms.Panel MISP_pnlLoadingBody;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label MISP_lblStatus;
        private DevComponents.DotNetBar.Controls.CircularProgress MISP_LoadingProgress;
        private System.Windows.Forms.Panel MISP_pnlInvoiceGrid;
        private System.Windows.Forms.DataGridView MISP_dgvInvoiceList;
        private System.Windows.Forms.Label lbl_Invoice;
        private System.Windows.Forms.Button MISP_btnCompute;
        private MetroFramework.Controls.MetroTextBox MISP_txtPaymentNumber;
        private MetroFramework.Controls.MetroLabel metroLabel4;


    }
}
