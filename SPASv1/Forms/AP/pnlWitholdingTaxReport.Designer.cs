namespace SPASv1.Forms.AP
{
    partial class pnlWitholdingTaxReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlWitholdingTaxReport));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.metroToolTip1 = new MetroFramework.Components.MetroToolTip();
            this.TaxListing_btnPrint = new System.Windows.Forms.Button();
            this.TaxListing_btnClear = new System.Windows.Forms.Button();
            this.TaxListing_btnLookUp = new System.Windows.Forms.Button();
            this.styleManager1 = new DevComponents.DotNetBar.StyleManager(this.components);
            this.BGW_LookUp = new System.ComponentModel.BackgroundWorker();
            this.pnlWitholdingTaxMainPanel = new MetroFramework.Controls.MetroPanel();
            this.TabControl_Body = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_TaxListing = new System.Windows.Forms.TabPage();
            this.pnl_DgvWitHoldingTaxList = new System.Windows.Forms.Panel();
            this.TaxListing_DgvTaxInvoiceList = new System.Windows.Forms.DataGridView();
            this.TransactionFieldPanel = new System.Windows.Forms.Panel();
            this.TaxListing_cmbUsers = new System.Windows.Forms.ComboBox();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.TaxListing_dtpStartDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.TaxListing_dtpEndDate = new MetroFramework.Controls.MetroDateTime();
            this.TaxListing_CmbClassIDList = new System.Windows.Forms.ComboBox();
            this.border_cmbClassification = new MetroFramework.Controls.MetroLabel();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.metroLink2 = new MetroFramework.Controls.MetroLink();
            this.metroLink1 = new MetroFramework.Controls.MetroLink();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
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
            this.metroLink3 = new MetroFramework.Controls.MetroLink();
            this.pnlWitholdingTaxMainPanel.SuspendLayout();
            this.TabControl_Body.SuspendLayout();
            this.tab_TaxListing.SuspendLayout();
            this.pnl_DgvWitHoldingTaxList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TaxListing_DgvTaxInvoiceList)).BeginInit();
            this.TransactionFieldPanel.SuspendLayout();
            this.pnl_CheckCuttingReportTools.SuspendLayout();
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
            // TaxListing_btnPrint
            // 
            this.TaxListing_btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TaxListing_btnPrint.Dock = System.Windows.Forms.DockStyle.Left;
            this.TaxListing_btnPrint.FlatAppearance.BorderSize = 0;
            this.TaxListing_btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.TaxListing_btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TaxListing_btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("TaxListing_btnPrint.Image")));
            this.TaxListing_btnPrint.Location = new System.Drawing.Point(122, 0);
            this.TaxListing_btnPrint.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TaxListing_btnPrint.Name = "TaxListing_btnPrint";
            this.TaxListing_btnPrint.Size = new System.Drawing.Size(61, 60);
            this.TaxListing_btnPrint.TabIndex = 285;
            this.metroToolTip1.SetToolTip(this.TaxListing_btnPrint, "Print");
            this.TaxListing_btnPrint.UseVisualStyleBackColor = true;
            this.TaxListing_btnPrint.Click += new System.EventHandler(this.TaxListing_btnPrint_Click);
            // 
            // TaxListing_btnClear
            // 
            this.TaxListing_btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TaxListing_btnClear.Dock = System.Windows.Forms.DockStyle.Left;
            this.TaxListing_btnClear.FlatAppearance.BorderSize = 0;
            this.TaxListing_btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.TaxListing_btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TaxListing_btnClear.Image = ((System.Drawing.Image)(resources.GetObject("TaxListing_btnClear.Image")));
            this.TaxListing_btnClear.Location = new System.Drawing.Point(61, 0);
            this.TaxListing_btnClear.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TaxListing_btnClear.Name = "TaxListing_btnClear";
            this.TaxListing_btnClear.Size = new System.Drawing.Size(61, 60);
            this.TaxListing_btnClear.TabIndex = 284;
            this.metroToolTip1.SetToolTip(this.TaxListing_btnClear, "Clear");
            this.TaxListing_btnClear.UseVisualStyleBackColor = true;
            this.TaxListing_btnClear.Click += new System.EventHandler(this.TaxListing_btnClear_Click);
            // 
            // TaxListing_btnLookUp
            // 
            this.TaxListing_btnLookUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TaxListing_btnLookUp.Dock = System.Windows.Forms.DockStyle.Left;
            this.TaxListing_btnLookUp.FlatAppearance.BorderSize = 0;
            this.TaxListing_btnLookUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.TaxListing_btnLookUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TaxListing_btnLookUp.Image = ((System.Drawing.Image)(resources.GetObject("TaxListing_btnLookUp.Image")));
            this.TaxListing_btnLookUp.Location = new System.Drawing.Point(0, 0);
            this.TaxListing_btnLookUp.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TaxListing_btnLookUp.Name = "TaxListing_btnLookUp";
            this.TaxListing_btnLookUp.Size = new System.Drawing.Size(61, 60);
            this.TaxListing_btnLookUp.TabIndex = 280;
            this.metroToolTip1.SetToolTip(this.TaxListing_btnLookUp, "Search");
            this.TaxListing_btnLookUp.UseVisualStyleBackColor = true;
            this.TaxListing_btnLookUp.Click += new System.EventHandler(this.TaxListing_btnLookUp_Click);
            // 
            // styleManager1
            // 
            this.styleManager1.ManagerColorTint = System.Drawing.Color.White;
            this.styleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Metro;
            this.styleManager1.MetroColorParameters = new DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.White, System.Drawing.Color.Orange);
            // 
            // BGW_LookUp
            // 
            this.BGW_LookUp.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGW_LookUp_DoWork);
            this.BGW_LookUp.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGW_LookUp_RunWorkerCompleted);
            // 
            // pnlWitholdingTaxMainPanel
            // 
            this.pnlWitholdingTaxMainPanel.Controls.Add(this.TabControl_Body);
            this.pnlWitholdingTaxMainPanel.Controls.Add(this.pnl_TabHeader);
            this.pnlWitholdingTaxMainPanel.Controls.Add(this.RightSidePanel);
            this.pnlWitholdingTaxMainPanel.Controls.Add(this.LeftSidePanel);
            this.pnlWitholdingTaxMainPanel.Controls.Add(this.HeaderPanel);
            this.pnlWitholdingTaxMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWitholdingTaxMainPanel.HorizontalScrollbarBarColor = true;
            this.pnlWitholdingTaxMainPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlWitholdingTaxMainPanel.HorizontalScrollbarSize = 15;
            this.pnlWitholdingTaxMainPanel.Location = new System.Drawing.Point(0, 0);
            this.pnlWitholdingTaxMainPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnlWitholdingTaxMainPanel.Name = "pnlWitholdingTaxMainPanel";
            this.pnlWitholdingTaxMainPanel.Size = new System.Drawing.Size(1550, 818);
            this.pnlWitholdingTaxMainPanel.TabIndex = 1;
            this.pnlWitholdingTaxMainPanel.VerticalScrollbarBarColor = true;
            this.pnlWitholdingTaxMainPanel.VerticalScrollbarHighlightOnWheel = false;
            this.pnlWitholdingTaxMainPanel.VerticalScrollbarSize = 14;
            // 
            // TabControl_Body
            // 
            this.TabControl_Body.Controls.Add(this.tab_TaxListing);
            this.TabControl_Body.Depth = 0;
            this.TabControl_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl_Body.Location = new System.Drawing.Point(48, 136);
            this.TabControl_Body.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TabControl_Body.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabControl_Body.Name = "TabControl_Body";
            this.TabControl_Body.SelectedIndex = 0;
            this.TabControl_Body.Size = new System.Drawing.Size(1454, 682);
            this.TabControl_Body.TabIndex = 135;
            // 
            // tab_TaxListing
            // 
            this.tab_TaxListing.Controls.Add(this.pnl_DgvWitHoldingTaxList);
            this.tab_TaxListing.Controls.Add(this.TransactionFieldPanel);
            this.tab_TaxListing.Controls.Add(this.pnl_CheckCuttingReportTools);
            this.tab_TaxListing.Location = new System.Drawing.Point(4, 25);
            this.tab_TaxListing.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.tab_TaxListing.Name = "tab_TaxListing";
            this.tab_TaxListing.Padding = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.tab_TaxListing.Size = new System.Drawing.Size(1446, 653);
            this.tab_TaxListing.TabIndex = 0;
            this.tab_TaxListing.Text = "Tax Listing";
            this.tab_TaxListing.UseVisualStyleBackColor = true;
            // 
            // pnl_DgvWitHoldingTaxList
            // 
            this.pnl_DgvWitHoldingTaxList.Controls.Add(this.TaxListing_DgvTaxInvoiceList);
            this.pnl_DgvWitHoldingTaxList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_DgvWitHoldingTaxList.Location = new System.Drawing.Point(3, 184);
            this.pnl_DgvWitHoldingTaxList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_DgvWitHoldingTaxList.Name = "pnl_DgvWitHoldingTaxList";
            this.pnl_DgvWitHoldingTaxList.Size = new System.Drawing.Size(1440, 464);
            this.pnl_DgvWitHoldingTaxList.TabIndex = 316;
            // 
            // TaxListing_DgvTaxInvoiceList
            // 
            this.TaxListing_DgvTaxInvoiceList.AllowUserToAddRows = false;
            this.TaxListing_DgvTaxInvoiceList.AllowUserToDeleteRows = false;
            this.TaxListing_DgvTaxInvoiceList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.TaxListing_DgvTaxInvoiceList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.TaxListing_DgvTaxInvoiceList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TaxListing_DgvTaxInvoiceList.BackgroundColor = System.Drawing.Color.White;
            this.TaxListing_DgvTaxInvoiceList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TaxListing_DgvTaxInvoiceList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.TaxListing_DgvTaxInvoiceList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TaxListing_DgvTaxInvoiceList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.TaxListing_DgvTaxInvoiceList.ColumnHeadersHeight = 30;
            this.TaxListing_DgvTaxInvoiceList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TaxListing_DgvTaxInvoiceList.DefaultCellStyle = dataGridViewCellStyle3;
            this.TaxListing_DgvTaxInvoiceList.Dock = System.Windows.Forms.DockStyle.Top;
            this.TaxListing_DgvTaxInvoiceList.EnableHeadersVisualStyles = false;
            this.TaxListing_DgvTaxInvoiceList.Location = new System.Drawing.Point(0, 0);
            this.TaxListing_DgvTaxInvoiceList.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TaxListing_DgvTaxInvoiceList.Name = "TaxListing_DgvTaxInvoiceList";
            this.TaxListing_DgvTaxInvoiceList.ReadOnly = true;
            this.TaxListing_DgvTaxInvoiceList.RowHeadersVisible = false;
            this.TaxListing_DgvTaxInvoiceList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.TaxListing_DgvTaxInvoiceList.Size = new System.Drawing.Size(1440, 427);
            this.TaxListing_DgvTaxInvoiceList.TabIndex = 79;
            this.TaxListing_DgvTaxInvoiceList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.TaxListing_DgvTaxInvoiceList_CellContentClick);
            this.TaxListing_DgvTaxInvoiceList.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.TaxListing_DgvTaxInvoiceList_CellValueChanged);
            this.TaxListing_DgvTaxInvoiceList.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.TaxListing_DgvTaxInvoiceList_RowsAdded);
            this.TaxListing_DgvTaxInvoiceList.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.TaxListing_DgvTaxInvoiceList_RowsRemoved);
            // 
            // TransactionFieldPanel
            // 
            this.TransactionFieldPanel.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.TransactionFieldPanel.Controls.Add(this.TaxListing_cmbUsers);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel4);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel6);
            this.TransactionFieldPanel.Controls.Add(this.TaxListing_dtpStartDate);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel2);
            this.TransactionFieldPanel.Controls.Add(this.TaxListing_dtpEndDate);
            this.TransactionFieldPanel.Controls.Add(this.TaxListing_CmbClassIDList);
            this.TransactionFieldPanel.Controls.Add(this.border_cmbClassification);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel5);
            this.TransactionFieldPanel.Controls.Add(this.metroLink2);
            this.TransactionFieldPanel.Controls.Add(this.metroLink1);
            this.TransactionFieldPanel.Controls.Add(this.metroLabel3);
            this.TransactionFieldPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TransactionFieldPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TransactionFieldPanel.Location = new System.Drawing.Point(3, 65);
            this.TransactionFieldPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.TransactionFieldPanel.Name = "TransactionFieldPanel";
            this.TransactionFieldPanel.Size = new System.Drawing.Size(1440, 119);
            this.TransactionFieldPanel.TabIndex = 209;
            // 
            // TaxListing_cmbUsers
            // 
            this.TaxListing_cmbUsers.DropDownWidth = 225;
            this.TaxListing_cmbUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TaxListing_cmbUsers.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TaxListing_cmbUsers.FormattingEnabled = true;
            this.TaxListing_cmbUsers.IntegralHeight = false;
            this.TaxListing_cmbUsers.ItemHeight = 17;
            this.TaxListing_cmbUsers.Location = new System.Drawing.Point(597, 79);
            this.TaxListing_cmbUsers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TaxListing_cmbUsers.MaxDropDownItems = 10;
            this.TaxListing_cmbUsers.Name = "TaxListing_cmbUsers";
            this.TaxListing_cmbUsers.Size = new System.Drawing.Size(285, 25);
            this.TaxListing_cmbUsers.TabIndex = 60045;
            // 
            // metroLabel4
            // 
            this.metroLabel4.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel4.Enabled = false;
            this.metroLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel4.Location = new System.Drawing.Point(595, 76);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(290, 29);
            this.metroLabel4.TabIndex = 60044;
            this.metroLabel4.Text = " ";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            // 
            // metroLabel6
            // 
            this.metroLabel6.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel6.Location = new System.Drawing.Point(473, 76);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(123, 29);
            this.metroLabel6.TabIndex = 60043;
            this.metroLabel6.Text = "User:";
            this.metroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel6.UseCustomBackColor = true;
            this.metroLabel6.UseCustomForeColor = true;
            // 
            // TaxListing_dtpStartDate
            // 
            this.TaxListing_dtpStartDate.Location = new System.Drawing.Point(140, 48);
            this.TaxListing_dtpStartDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TaxListing_dtpStartDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.TaxListing_dtpStartDate.Name = "TaxListing_dtpStartDate";
            this.TaxListing_dtpStartDate.Size = new System.Drawing.Size(290, 29);
            this.TaxListing_dtpStartDate.TabIndex = 60036;
            this.TaxListing_dtpStartDate.Value = new System.DateTime(2020, 4, 10, 0, 0, 0, 0);
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(18, 48);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(123, 29);
            this.metroLabel2.TabIndex = 297;
            this.metroLabel2.Text = "Start Date:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // TaxListing_dtpEndDate
            // 
            this.TaxListing_dtpEndDate.Location = new System.Drawing.Point(140, 76);
            this.TaxListing_dtpEndDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TaxListing_dtpEndDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.TaxListing_dtpEndDate.Name = "TaxListing_dtpEndDate";
            this.TaxListing_dtpEndDate.Size = new System.Drawing.Size(290, 29);
            this.TaxListing_dtpEndDate.TabIndex = 60037;
            this.TaxListing_dtpEndDate.Value = new System.DateTime(2020, 4, 10, 0, 0, 0, 0);
            // 
            // TaxListing_CmbClassIDList
            // 
            this.TaxListing_CmbClassIDList.DropDownWidth = 225;
            this.TaxListing_CmbClassIDList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TaxListing_CmbClassIDList.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TaxListing_CmbClassIDList.FormattingEnabled = true;
            this.TaxListing_CmbClassIDList.IntegralHeight = false;
            this.TaxListing_CmbClassIDList.ItemHeight = 17;
            this.TaxListing_CmbClassIDList.Location = new System.Drawing.Point(597, 51);
            this.TaxListing_CmbClassIDList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TaxListing_CmbClassIDList.MaxDropDownItems = 10;
            this.TaxListing_CmbClassIDList.Name = "TaxListing_CmbClassIDList";
            this.TaxListing_CmbClassIDList.Size = new System.Drawing.Size(285, 25);
            this.TaxListing_CmbClassIDList.TabIndex = 60041;
            // 
            // border_cmbClassification
            // 
            this.border_cmbClassification.BackColor = System.Drawing.Color.Transparent;
            this.border_cmbClassification.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.border_cmbClassification.Enabled = false;
            this.border_cmbClassification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.border_cmbClassification.Location = new System.Drawing.Point(595, 48);
            this.border_cmbClassification.Name = "border_cmbClassification";
            this.border_cmbClassification.Size = new System.Drawing.Size(290, 29);
            this.border_cmbClassification.TabIndex = 60042;
            this.border_cmbClassification.Text = " ";
            this.border_cmbClassification.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.border_cmbClassification.UseCustomBackColor = true;
            this.border_cmbClassification.UseCustomForeColor = true;
            // 
            // metroLabel5
            // 
            this.metroLabel5.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel5.Location = new System.Drawing.Point(473, 48);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(123, 29);
            this.metroLabel5.TabIndex = 290;
            this.metroLabel5.Text = "Class ID:";
            this.metroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel5.UseCustomBackColor = true;
            this.metroLabel5.UseCustomForeColor = true;
            // 
            // metroLink2
            // 
            this.metroLink2.ForeColor = System.Drawing.Color.OrangeRed;
            this.metroLink2.Location = new System.Drawing.Point(473, 9);
            this.metroLink2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroLink2.Name = "metroLink2";
            this.metroLink2.Size = new System.Drawing.Size(190, 34);
            this.metroLink2.TabIndex = 298;
            this.metroLink2.Text = "Transaction Criteria";
            this.metroLink2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink2.UseCustomForeColor = true;
            this.metroLink2.UseSelectable = true;
            // 
            // metroLink1
            // 
            this.metroLink1.ForeColor = System.Drawing.Color.OrangeRed;
            this.metroLink1.Location = new System.Drawing.Point(17, 9);
            this.metroLink1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroLink1.Name = "metroLink1";
            this.metroLink1.Size = new System.Drawing.Size(190, 34);
            this.metroLink1.TabIndex = 293;
            this.metroLink1.Text = "Transaction Date";
            this.metroLink1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink1.UseCustomForeColor = true;
            this.metroLink1.UseSelectable = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(18, 76);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(123, 29);
            this.metroLabel3.TabIndex = 288;
            this.metroLabel3.Text = "End Date:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // pnl_CheckCuttingReportTools
            // 
            this.pnl_CheckCuttingReportTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_CheckCuttingReportTools.Controls.Add(this.TaxListing_btnPrint);
            this.pnl_CheckCuttingReportTools.Controls.Add(this.TaxListing_btnClear);
            this.pnl_CheckCuttingReportTools.Controls.Add(this.TaxListing_btnLookUp);
            this.pnl_CheckCuttingReportTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_CheckCuttingReportTools.Location = new System.Drawing.Point(3, 5);
            this.pnl_CheckCuttingReportTools.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_CheckCuttingReportTools.Name = "pnl_CheckCuttingReportTools";
            this.pnl_CheckCuttingReportTools.Size = new System.Drawing.Size(1440, 60);
            this.pnl_CheckCuttingReportTools.TabIndex = 315;
            // 
            // pnl_TabHeader
            // 
            this.pnl_TabHeader.Controls.Add(this.TabControl_Header);
            this.pnl_TabHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_TabHeader.Location = new System.Drawing.Point(48, 76);
            this.pnl_TabHeader.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_TabHeader.Name = "pnl_TabHeader";
            this.pnl_TabHeader.Size = new System.Drawing.Size(1454, 60);
            this.pnl_TabHeader.TabIndex = 134;
            // 
            // TabControl_Header
            // 
            this.TabControl_Header.BaseTabControl = this.TabControl_Body;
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
            this.RightSidePanel.Location = new System.Drawing.Point(1502, 76);
            this.RightSidePanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.RightSidePanel.Name = "RightSidePanel";
            this.RightSidePanel.Size = new System.Drawing.Size(48, 742);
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
            this.LeftSidePanel.Size = new System.Drawing.Size(48, 742);
            this.LeftSidePanel.TabIndex = 132;
            this.LeftSidePanel.VerticalScrollbarBarColor = true;
            this.LeftSidePanel.VerticalScrollbarHighlightOnWheel = false;
            this.LeftSidePanel.VerticalScrollbarSize = 14;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.metroLink3);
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
            this.HeaderPanel.Size = new System.Drawing.Size(1550, 76);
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
            this.metroPanel3.Size = new System.Drawing.Size(1494, 7);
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
            this.btnbk1.Location = new System.Drawing.Point(1365, 9);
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
            this.metroLabel1.Text = "&WITHOLDING TAX 2307";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // metroLink3
            // 
            this.metroLink3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.metroLink3.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.metroLink3.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.metroLink3.Image = ((System.Drawing.Image)(resources.GetObject("metroLink3.Image")));
            this.metroLink3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLink3.ImageSize = 40;
            this.metroLink3.Location = new System.Drawing.Point(1184, 12);
            this.metroLink3.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroLink3.Name = "metroLink3";
            this.metroLink3.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("metroLink3.NoFocusImage")));
            this.metroLink3.Size = new System.Drawing.Size(175, 64);
            this.metroLink3.TabIndex = 5;
            this.metroLink3.Text = "Minimize";
            this.metroLink3.UseCustomBackColor = true;
            this.metroLink3.UseSelectable = true;
            this.metroLink3.Click += new System.EventHandler(this.metroLink3_Click);
            // 
            // pnlWitholdingTaxReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlWitholdingTaxMainPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlWitholdingTaxReport";
            this.Size = new System.Drawing.Size(1550, 818);
            this.pnlWitholdingTaxMainPanel.ResumeLayout(false);
            this.TabControl_Body.ResumeLayout(false);
            this.tab_TaxListing.ResumeLayout(false);
            this.pnl_DgvWitHoldingTaxList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TaxListing_DgvTaxInvoiceList)).EndInit();
            this.TransactionFieldPanel.ResumeLayout(false);
            this.pnl_CheckCuttingReportTools.ResumeLayout(false);
            this.pnl_TabHeader.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_CheckCuttingReportTools;
        private System.Windows.Forms.Button TaxListing_btnPrint;
        private MetroFramework.Components.MetroToolTip metroToolTip1;
        private System.Windows.Forms.Button TaxListing_btnClear;
        private System.Windows.Forms.Button TaxListing_btnLookUp;
        private MaterialSkin.Controls.MaterialTabSelector TabControl_Header;
        private MaterialSkin.Controls.MaterialTabControl TabControl_Body;
        private System.Windows.Forms.TabPage tab_TaxListing;
        private System.Windows.Forms.Panel TransactionFieldPanel;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private MetroFramework.Controls.MetroLink metroLink1;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private System.Windows.Forms.Panel pnl_TabHeader;
        private MetroFramework.Controls.MetroPanel RightSidePanel;
        private MetroFramework.Controls.MetroPanel metroPanel3;
        private MetroFramework.Controls.MetroPanel LeftSidePanel;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private DevComponents.DotNetBar.StyleManager styleManager1;
        private MetroFramework.Controls.MetroPanel pnlWitholdingTaxMainPanel;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private MetroFramework.Controls.MetroLink metroLink2;
        private MetroFramework.Controls.MetroDateTime TaxListing_dtpEndDate;
        private MetroFramework.Controls.MetroDateTime TaxListing_dtpStartDate;
        private System.Windows.Forms.ComboBox TaxListing_CmbClassIDList;
        private MetroFramework.Controls.MetroLabel border_cmbClassification;
        private System.Windows.Forms.Panel pnl_DgvWitHoldingTaxList;
        private System.ComponentModel.BackgroundWorker BGW_LookUp;
        private System.Windows.Forms.DataGridView TaxListing_DgvTaxInvoiceList;
        private System.Windows.Forms.ComboBox TaxListing_cmbUsers;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private MetroFramework.Controls.MetroLink metroLink3;
    }
}
