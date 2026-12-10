namespace SPASv1.Forms.AP
{
    partial class pnlCheckCuttingReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlCheckCuttingReport));
            this.styleManager1 = new DevComponents.DotNetBar.StyleManager(this.components);
            this.metroToolTip1 = new MetroFramework.Components.MetroToolTip();
            this.btn_CCPrint = new System.Windows.Forms.Button();
            this.btn_CCClear = new System.Windows.Forms.Button();
            this.btn_CCLookUp = new System.Windows.Forms.Button();
            this.pnlCheckCuttingMainPanel = new MetroFramework.Controls.MetroPanel();
            this.TabControl_Body = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_CheckCuttingReport = new System.Windows.Forms.TabPage();
            this.TransactionFieldPanel = new System.Windows.Forms.Panel();
            this.txtDepartment = new MetroFramework.Controls.MetroTextBox();
            this.txtRequesterName = new MetroFramework.Controls.MetroTextBox();
            this.cmbBatchToGenerate = new MetroFramework.Controls.MetroComboBox();
            this.cmbFormOfPayment = new MetroFramework.Controls.MetroComboBox();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.metroLink1 = new MetroFramework.Controls.MetroLink();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.pnl_CheckCuttingReportTools = new System.Windows.Forms.Panel();
            this.pnl_TabHeader = new System.Windows.Forms.Panel();
            this.TabControl_Header = new MaterialSkin.Controls.MaterialTabSelector();
            this.RightSidePanel = new MetroFramework.Controls.MetroPanel();
            this.LeftSidePanel = new MetroFramework.Controls.MetroPanel();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.metroPanel3 = new MetroFramework.Controls.MetroPanel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pnlCheckCuttingMainPanel.SuspendLayout();
            this.TabControl_Body.SuspendLayout();
            this.tab_CheckCuttingReport.SuspendLayout();
            this.TransactionFieldPanel.SuspendLayout();
            this.pnl_CheckCuttingReportTools.SuspendLayout();
            this.pnl_TabHeader.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // styleManager1
            // 
            this.styleManager1.ManagerColorTint = System.Drawing.Color.White;
            this.styleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Metro;
            this.styleManager1.MetroColorParameters = new DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.White, System.Drawing.Color.Orange);
            // 
            // metroToolTip1
            // 
            this.metroToolTip1.Style = MetroFramework.MetroColorStyle.Orange;
            this.metroToolTip1.StyleManager = null;
            this.metroToolTip1.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // btn_CCPrint
            // 
            this.btn_CCPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_CCPrint.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CCPrint.FlatAppearance.BorderSize = 0;
            this.btn_CCPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CCPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CCPrint.Image = ((System.Drawing.Image)(resources.GetObject("btn_CCPrint.Image")));
            this.btn_CCPrint.Location = new System.Drawing.Point(104, 0);
            this.btn_CCPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_CCPrint.Name = "btn_CCPrint";
            this.btn_CCPrint.Size = new System.Drawing.Size(52, 49);
            this.btn_CCPrint.TabIndex = 285;
            this.metroToolTip1.SetToolTip(this.btn_CCPrint, "Print");
            this.btn_CCPrint.UseVisualStyleBackColor = true;
            this.btn_CCPrint.Click += new System.EventHandler(this.btn_CCPrint_Click);
            // 
            // btn_CCClear
            // 
            this.btn_CCClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_CCClear.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CCClear.FlatAppearance.BorderSize = 0;
            this.btn_CCClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CCClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CCClear.Image = ((System.Drawing.Image)(resources.GetObject("btn_CCClear.Image")));
            this.btn_CCClear.Location = new System.Drawing.Point(52, 0);
            this.btn_CCClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_CCClear.Name = "btn_CCClear";
            this.btn_CCClear.Size = new System.Drawing.Size(52, 49);
            this.btn_CCClear.TabIndex = 284;
            this.metroToolTip1.SetToolTip(this.btn_CCClear, "Clear");
            this.btn_CCClear.UseVisualStyleBackColor = true;
            // 
            // btn_CCLookUp
            // 
            this.btn_CCLookUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_CCLookUp.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CCLookUp.FlatAppearance.BorderSize = 0;
            this.btn_CCLookUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CCLookUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CCLookUp.Image = ((System.Drawing.Image)(resources.GetObject("btn_CCLookUp.Image")));
            this.btn_CCLookUp.Location = new System.Drawing.Point(0, 0);
            this.btn_CCLookUp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_CCLookUp.Name = "btn_CCLookUp";
            this.btn_CCLookUp.Size = new System.Drawing.Size(52, 49);
            this.btn_CCLookUp.TabIndex = 280;
            this.metroToolTip1.SetToolTip(this.btn_CCLookUp, "Search");
            this.btn_CCLookUp.UseVisualStyleBackColor = true;
            this.btn_CCLookUp.Click += new System.EventHandler(this.btn_CCLookUp_Click);
            // 
            // pnlCheckCuttingMainPanel
            // 
            this.pnlCheckCuttingMainPanel.Controls.Add(this.TabControl_Body);
            this.pnlCheckCuttingMainPanel.Controls.Add(this.pnl_TabHeader);
            this.pnlCheckCuttingMainPanel.Controls.Add(this.RightSidePanel);
            this.pnlCheckCuttingMainPanel.Controls.Add(this.LeftSidePanel);
            this.pnlCheckCuttingMainPanel.Controls.Add(this.HeaderPanel);
            this.pnlCheckCuttingMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCheckCuttingMainPanel.HorizontalScrollbarBarColor = true;
            this.pnlCheckCuttingMainPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlCheckCuttingMainPanel.HorizontalScrollbarSize = 12;
            this.pnlCheckCuttingMainPanel.Location = new System.Drawing.Point(0, 0);
            this.pnlCheckCuttingMainPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlCheckCuttingMainPanel.Name = "pnlCheckCuttingMainPanel";
            this.pnlCheckCuttingMainPanel.Size = new System.Drawing.Size(1329, 665);
            this.pnlCheckCuttingMainPanel.TabIndex = 0;
            this.pnlCheckCuttingMainPanel.VerticalScrollbarBarColor = true;
            this.pnlCheckCuttingMainPanel.VerticalScrollbarHighlightOnWheel = false;
            this.pnlCheckCuttingMainPanel.VerticalScrollbarSize = 12;
            // 
            // TabControl_Body
            // 
            this.TabControl_Body.Controls.Add(this.tab_CheckCuttingReport);
            this.TabControl_Body.Depth = 0;
            this.TabControl_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Body.Location = new System.Drawing.Point(41, 111);
            this.TabControl_Body.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TabControl_Body.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Body.Name = "TabControl_Body";
            this.TabControl_Body.SelectedIndex = 0;
            this.TabControl_Body.Size = new System.Drawing.Size(1247, 554);
            this.TabControl_Body.TabIndex = 135;
            // 
            // tab_CheckCuttingReport
            // 
            this.tab_CheckCuttingReport.Controls.Add(this.TransactionFieldPanel);
            this.tab_CheckCuttingReport.Controls.Add(this.pnl_CheckCuttingReportTools);
            this.tab_CheckCuttingReport.Location = new System.Drawing.Point(4, 25);
            this.tab_CheckCuttingReport.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_CheckCuttingReport.Name = "tab_CheckCuttingReport";
            this.tab_CheckCuttingReport.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tab_CheckCuttingReport.Size = new System.Drawing.Size(1239, 525);
            this.tab_CheckCuttingReport.TabIndex = 0;
            this.tab_CheckCuttingReport.Text = "Check Cutting Report";
            this.tab_CheckCuttingReport.UseVisualStyleBackColor = true;
            // 
            // TransactionFieldPanel
            // 
            this.TransactionFieldPanel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.TransactionFieldPanel.Controls.Add(this.txtDepartment);
            this.TransactionFieldPanel.Controls.Add(this.txtRequesterName);
            this.TransactionFieldPanel.Controls.Add(this.cmbBatchToGenerate);
            this.TransactionFieldPanel.Controls.Add(this.cmbFormOfPayment);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel5);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel4);
            this.TransactionFieldPanel.Controls.Add(this.metroLink1);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel3);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel2);
            this.TransactionFieldPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TransactionFieldPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TransactionFieldPanel.Location = new System.Drawing.Point(3, 53);
            this.TransactionFieldPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TransactionFieldPanel.Name = "TransactionFieldPanel";
            this.TransactionFieldPanel.Size = new System.Drawing.Size(1233, 175);
            this.TransactionFieldPanel.TabIndex = 209;
            // 
            // txtDepartment
            // 
            // 
            // 
            // 
            this.txtDepartment.CustomButton.Image = null;
            this.txtDepartment.CustomButton.Location = new System.Drawing.Point(395, 2);
            this.txtDepartment.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDepartment.CustomButton.Name = "";
            this.txtDepartment.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtDepartment.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDepartment.CustomButton.TabIndex = 1;
            this.txtDepartment.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDepartment.CustomButton.UseSelectable = true;
            this.txtDepartment.CustomButton.Visible = false;
            this.txtDepartment.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtDepartment.Lines = new string[0];
            this.txtDepartment.Location = new System.Drawing.Point(219, 122);
            this.txtDepartment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDepartment.MaxLength = 32767;
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.PasswordChar = '\0';
            this.txtDepartment.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDepartment.SelectedText = "";
            this.txtDepartment.SelectionLength = 0;
            this.txtDepartment.SelectionStart = 0;
            this.txtDepartment.ShortcutsEnabled = true;
            this.txtDepartment.ShowClearButton = true;
            this.txtDepartment.Size = new System.Drawing.Size(421, 28);
            this.txtDepartment.TabIndex = 292;
            this.txtDepartment.UseSelectable = true;
            this.txtDepartment.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDepartment.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtRequesterName
            // 
            // 
            // 
            // 
            this.txtRequesterName.CustomButton.Image = null;
            this.txtRequesterName.CustomButton.Location = new System.Drawing.Point(395, 2);
            this.txtRequesterName.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRequesterName.CustomButton.Name = "";
            this.txtRequesterName.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtRequesterName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtRequesterName.CustomButton.TabIndex = 1;
            this.txtRequesterName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtRequesterName.CustomButton.UseSelectable = true;
            this.txtRequesterName.CustomButton.Visible = false;
            this.txtRequesterName.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtRequesterName.Lines = new string[0];
            this.txtRequesterName.Location = new System.Drawing.Point(219, 95);
            this.txtRequesterName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRequesterName.MaxLength = 32767;
            this.txtRequesterName.Name = "txtRequesterName";
            this.txtRequesterName.PasswordChar = '\0';
            this.txtRequesterName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRequesterName.SelectedText = "";
            this.txtRequesterName.SelectionLength = 0;
            this.txtRequesterName.SelectionStart = 0;
            this.txtRequesterName.ShortcutsEnabled = true;
            this.txtRequesterName.ShowClearButton = true;
            this.txtRequesterName.Size = new System.Drawing.Size(421, 28);
            this.txtRequesterName.TabIndex = 291;
            this.txtRequesterName.UseSelectable = true;
            this.txtRequesterName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtRequesterName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // cmbBatchToGenerate
            // 
            this.cmbBatchToGenerate.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.cmbBatchToGenerate.FormattingEnabled = true;
            this.cmbBatchToGenerate.ItemHeight = 23;
            this.cmbBatchToGenerate.Items.AddRange(new object[] {
            "FINANCE AND ACCOUNTING"});
            this.cmbBatchToGenerate.Location = new System.Drawing.Point(219, 67);
            this.cmbBatchToGenerate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbBatchToGenerate.Name = "cmbBatchToGenerate";
            this.cmbBatchToGenerate.Size = new System.Drawing.Size(420, 29);
            this.cmbBatchToGenerate.TabIndex = 294;
            this.cmbBatchToGenerate.UseSelectable = true;
            // 
            // cmbFormOfPayment
            // 
            this.cmbFormOfPayment.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.cmbFormOfPayment.FormattingEnabled = true;
            this.cmbFormOfPayment.ItemHeight = 23;
            this.cmbFormOfPayment.Items.AddRange(new object[] {
            "FINANCE AND ACCOUNTING"});
            this.cmbFormOfPayment.Location = new System.Drawing.Point(219, 39);
            this.cmbFormOfPayment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbFormOfPayment.Name = "cmbFormOfPayment";
            this.cmbFormOfPayment.Size = new System.Drawing.Size(420, 29);
            this.cmbFormOfPayment.TabIndex = 295;
            this.cmbFormOfPayment.UseSelectable = true;
            // 
            // metroLabel5
            // 
            this.metroLabel5.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel5.Location = new System.Drawing.Point(15, 122);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(206, 28);
            this.metroLabel5.TabIndex = 290;
            this.metroLabel5.Text = "Requester Name:";
            this.metroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel5.UseCustomBackColor = true;
            this.metroLabel5.UseCustomForeColor = true;
            // 
            // metroLabel4
            // 
            this.metroLabel4.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel4.Location = new System.Drawing.Point(15, 95);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(206, 28);
            this.metroLabel4.TabIndex = 289;
            this.metroLabel4.Text = "Reference:";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            // 
            // metroLink1
            // 
            this.metroLink1.ForeColor = System.Drawing.Color.OrangeRed;
            this.metroLink1.Location = new System.Drawing.Point(15, 7);
            this.metroLink1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.metroLink1.Name = "metroLink1";
            this.metroLink1.Size = new System.Drawing.Size(163, 28);
            this.metroLink1.TabIndex = 293;
            this.metroLink1.Text = "Select Transaction";
            this.metroLink1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink1.UseCustomForeColor = true;
            this.metroLink1.UseSelectable = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(15, 67);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(206, 29);
            this.metroLabel3.TabIndex = 288;
            this.metroLabel3.Text = "Batch Number to Generate:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(15, 39);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(206, 29);
            this.metroLabel2.TabIndex = 297;
            this.metroLabel2.Text = "Form Of Payment:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // pnl_CheckCuttingReportTools
            // 
            this.pnl_CheckCuttingReportTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_CheckCuttingReportTools.Controls.Add(this.btn_CCPrint);
            this.pnl_CheckCuttingReportTools.Controls.Add(this.btn_CCClear);
            this.pnl_CheckCuttingReportTools.Controls.Add(this.btn_CCLookUp);
            this.pnl_CheckCuttingReportTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_CheckCuttingReportTools.Location = new System.Drawing.Point(3, 4);
            this.pnl_CheckCuttingReportTools.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_CheckCuttingReportTools.Name = "pnl_CheckCuttingReportTools";
            this.pnl_CheckCuttingReportTools.Size = new System.Drawing.Size(1233, 49);
            this.pnl_CheckCuttingReportTools.TabIndex = 315;
            // 
            // pnl_TabHeader
            // 
            this.pnl_TabHeader.Controls.Add(this.TabControl_Header);
            this.pnl_TabHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_TabHeader.Location = new System.Drawing.Point(41, 62);
            this.pnl_TabHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_TabHeader.Name = "pnl_TabHeader";
            this.pnl_TabHeader.Size = new System.Drawing.Size(1247, 49);
            this.pnl_TabHeader.TabIndex = 134;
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
            this.TabControl_Header.Text = "materialTabSelector1";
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
            this.HeaderPanel.Controls.Add(this.metroPanel3);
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
            // metroPanel3
            // 
            this.metroPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.metroPanel3.BackColor = System.Drawing.Color.DarkOrange;
            this.metroPanel3.HorizontalScrollbarBarColor = true;
            this.metroPanel3.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel3.HorizontalScrollbarSize = 12;
            this.metroPanel3.Location = new System.Drawing.Point(3, 4);
            this.metroPanel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.metroPanel3.Name = "metroPanel3";
            this.metroPanel3.Size = new System.Drawing.Size(1281, 6);
            this.metroPanel3.TabIndex = 4;
            this.metroPanel3.UseCustomBackColor = true;
            this.metroPanel3.VerticalScrollbarBarColor = true;
            this.metroPanel3.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel3.VerticalScrollbarSize = 12;
            // 
            // btnbk1
            // 
            this.btnbk1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(1170, 7);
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
            this.metroLabel1.Text = "&CHECK REPORT";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // pnlCheckCuttingReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlCheckCuttingMainPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlCheckCuttingReport";
            this.Size = new System.Drawing.Size(1329, 665);
            this.pnlCheckCuttingMainPanel.ResumeLayout(false);
            this.TabControl_Body.ResumeLayout(false);
            this.tab_CheckCuttingReport.ResumeLayout(false);
            this.TransactionFieldPanel.ResumeLayout(false);
            this.pnl_CheckCuttingReportTools.ResumeLayout(false);
            this.pnl_TabHeader.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel RightSidePanel;
        private MetroFramework.Controls.MetroPanel pnlCheckCuttingMainPanel;
        private MetroFramework.Controls.MetroPanel LeftSidePanel;
        private System.Windows.Forms.Panel pnl_TabHeader;
        private MaterialSkin.Controls.MaterialTabSelector TabControl_Header;
        private MaterialSkin.Controls.MaterialTabControl TabControl_Body;
        private System.Windows.Forms.TabPage tab_CheckCuttingReport;
        private System.Windows.Forms.Panel TransactionFieldPanel;
        private MetroFramework.Controls.MetroTextBox txtRequesterName;
        private MetroFramework.Controls.MetroComboBox cmbBatchToGenerate;
        private MetroFramework.Controls.MetroComboBox cmbFormOfPayment;
        private MetroFramework.Controls.MetroTextBox txtDepartment;
        private MetroFramework.Controls.MetroLink metroLink1;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private DevComponents.DotNetBar.StyleManager styleManager1;
        private MetroFramework.Components.MetroToolTip metroToolTip1;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel metroPanel3;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private System.Windows.Forms.Panel pnl_CheckCuttingReportTools;
        private System.Windows.Forms.Button btn_CCPrint;
        private System.Windows.Forms.Button btn_CCClear;
        private System.Windows.Forms.Button btn_CCLookUp;

    }
}
