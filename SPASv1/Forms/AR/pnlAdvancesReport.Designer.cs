namespace SPASv1.Forms.AR
{
    partial class pnlAdvancesReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlAdvancesReport));
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.AdvTabControl = new MaterialSkin.Controls.MaterialTabControl();
            this.Tab_AdvReport = new System.Windows.Forms.TabPage();
            this.pnl_GLDetails = new System.Windows.Forms.Panel();
            this.dgv_GLDetails = new System.Windows.Forms.DataGridView();
            this.Dtl_JN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_Acctng = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_SourceType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_SourceDoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_Territory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_Region = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_Branch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_AccCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_AccName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dtl_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnl_GLDetailsTotal = new System.Windows.Forms.Panel();
            this.lbl_GLTotalRow = new System.Windows.Forms.Label();
            this.lbl_GLTotalAmount = new System.Windows.Forms.Label();
            this.pnl_GLTotalSeparator = new System.Windows.Forms.Panel();
            this.lbl_GLDetails = new System.Windows.Forms.Label();
            this.pnl_GLParameter = new System.Windows.Forms.Panel();
            this.lbl_GLParameter = new System.Windows.Forms.Label();
            this.cmb_Date = new System.Windows.Forms.ComboBox();
            this.border_Date = new MetroFramework.Controls.MetroLabel();
            this.lbl_GLEndDate = new MetroFramework.Controls.MetroLabel();
            this.lbl_GLStartDate = new MetroFramework.Controls.MetroLabel();
            this.lbl_Date = new MetroFramework.Controls.MetroLabel();
            this.date_GLEndDate = new MetroFramework.Controls.MetroDateTime();
            this.date_GLStartDate = new MetroFramework.Controls.MetroDateTime();
            this.pnl_GLOptions = new System.Windows.Forms.Panel();
            this.btn_GLOptRefresh = new System.Windows.Forms.Button();
            this.btn_GLOptPrint = new System.Windows.Forms.Button();
            this.pnl_GLTabSelector = new System.Windows.Forms.Panel();
            this.GLTabSelector = new MaterialSkin.Controls.MaterialTabSelector();
            this.pnl_GLMarginRight = new MetroFramework.Controls.MetroPanel();
            this.pnl_GLMarginLeft = new MetroFramework.Controls.MetroPanel();
            this.pnl_GLHeader = new MetroFramework.Controls.MetroPanel();
            this.pnl_GLHeaderSeperator = new MetroFramework.Controls.MetroPanel();
            this.btn_GLHeaderBack = new MetroFramework.Controls.MetroLink();
            this.lbl_GLHeaderTitle = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.AdvMenuStrip = new MaterialSkin.Controls.MaterialContextMenuStrip();
            this.Context_Excel = new System.Windows.Forms.ToolStripMenuItem();
            this.Context_Pdf = new System.Windows.Forms.ToolStripMenuItem();
            this.AdvTabControl.SuspendLayout();
            this.Tab_AdvReport.SuspendLayout();
            this.pnl_GLDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GLDetails)).BeginInit();
            this.pnl_GLDetailsTotal.SuspendLayout();
            this.pnl_GLParameter.SuspendLayout();
            this.pnl_GLOptions.SuspendLayout();
            this.pnl_GLTabSelector.SuspendLayout();
            this.pnl_GLHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.AdvMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // AdvTabControl
            // 
            this.AdvTabControl.Controls.Add(this.Tab_AdvReport);
            this.AdvTabControl.Depth = 0;
            this.AdvTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AdvTabControl.Location = new System.Drawing.Point(41, 111);
            this.AdvTabControl.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.AdvTabControl.MouseState = MaterialSkin.MouseState.HOVER;
            this.AdvTabControl.Name = "AdvTabControl";
            this.AdvTabControl.SelectedIndex = 0;
            this.AdvTabControl.Size = new System.Drawing.Size(1726, 1007);
            this.AdvTabControl.TabIndex = 8;
            // 
            // Tab_AdvReport
            // 
            this.Tab_AdvReport.Controls.Add(this.pnl_GLDetails);
            this.Tab_AdvReport.Controls.Add(this.pnl_GLParameter);
            this.Tab_AdvReport.Controls.Add(this.pnl_GLOptions);
            this.Tab_AdvReport.Location = new System.Drawing.Point(4, 25);
            this.Tab_AdvReport.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Tab_AdvReport.Name = "Tab_AdvReport";
            this.Tab_AdvReport.Padding = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Tab_AdvReport.Size = new System.Drawing.Size(1718, 978);
            this.Tab_AdvReport.TabIndex = 1;
            this.Tab_AdvReport.Text = "CM & DM Report";
            this.Tab_AdvReport.UseVisualStyleBackColor = true;
            // 
            // pnl_GLDetails
            // 
            this.pnl_GLDetails.Controls.Add(this.dgv_GLDetails);
            this.pnl_GLDetails.Controls.Add(this.pnl_GLDetailsTotal);
            this.pnl_GLDetails.Controls.Add(this.lbl_GLDetails);
            this.pnl_GLDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_GLDetails.Location = new System.Drawing.Point(3, 120);
            this.pnl_GLDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_GLDetails.Name = "pnl_GLDetails";
            this.pnl_GLDetails.Size = new System.Drawing.Size(1712, 853);
            this.pnl_GLDetails.TabIndex = 3;
            // 
            // dgv_GLDetails
            // 
            this.dgv_GLDetails.AllowUserToAddRows = false;
            this.dgv_GLDetails.AllowUserToDeleteRows = false;
            this.dgv_GLDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_GLDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_GLDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_GLDetails.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgv_GLDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_GLDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_GLDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_GLDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_GLDetails.ColumnHeadersHeight = 30;
            this.dgv_GLDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_GLDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Dtl_JN,
            this.Dtl_Date,
            this.Dtl_Acctng,
            this.Dtl_SourceType,
            this.Dtl_SourceDoc,
            this.Dtl_Remarks,
            this.Dtl_Territory,
            this.Dtl_Region,
            this.Dtl_Branch,
            this.Dtl_AccCode,
            this.Dtl_AccName,
            this.Dtl_Amount});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_GLDetails.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_GLDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_GLDetails.EnableHeadersVisualStyles = false;
            this.dgv_GLDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgv_GLDetails.Location = new System.Drawing.Point(0, 28);
            this.dgv_GLDetails.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dgv_GLDetails.Name = "dgv_GLDetails";
            this.dgv_GLDetails.ReadOnly = true;
            this.dgv_GLDetails.RowHeadersVisible = false;
            this.dgv_GLDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_GLDetails.Size = new System.Drawing.Size(1712, 800);
            this.dgv_GLDetails.TabIndex = 2;
            this.dgv_GLDetails.Tag = "DTL";
            // 
            // Dtl_JN
            // 
            this.Dtl_JN.DataPropertyName = "JournalNo";
            this.Dtl_JN.HeaderText = "Journal No";
            this.Dtl_JN.Name = "Dtl_JN";
            this.Dtl_JN.ReadOnly = true;
            this.Dtl_JN.Visible = false;
            // 
            // Dtl_Date
            // 
            this.Dtl_Date.DataPropertyName = "JournalDate";
            this.Dtl_Date.HeaderText = "Journal Date";
            this.Dtl_Date.Name = "Dtl_Date";
            this.Dtl_Date.ReadOnly = true;
            this.Dtl_Date.Visible = false;
            // 
            // Dtl_Acctng
            // 
            this.Dtl_Acctng.DataPropertyName = "AccountingDate";
            this.Dtl_Acctng.HeaderText = "Accounting Date";
            this.Dtl_Acctng.Name = "Dtl_Acctng";
            this.Dtl_Acctng.ReadOnly = true;
            this.Dtl_Acctng.Visible = false;
            // 
            // Dtl_SourceType
            // 
            this.Dtl_SourceType.DataPropertyName = "SourceType";
            this.Dtl_SourceType.HeaderText = "Source Type";
            this.Dtl_SourceType.Name = "Dtl_SourceType";
            this.Dtl_SourceType.ReadOnly = true;
            this.Dtl_SourceType.Visible = false;
            // 
            // Dtl_SourceDoc
            // 
            this.Dtl_SourceDoc.DataPropertyName = "SourceDoc";
            this.Dtl_SourceDoc.HeaderText = "Source Doc";
            this.Dtl_SourceDoc.Name = "Dtl_SourceDoc";
            this.Dtl_SourceDoc.ReadOnly = true;
            this.Dtl_SourceDoc.Visible = false;
            // 
            // Dtl_Remarks
            // 
            this.Dtl_Remarks.DataPropertyName = "Remarks";
            this.Dtl_Remarks.HeaderText = "Remarks";
            this.Dtl_Remarks.Name = "Dtl_Remarks";
            this.Dtl_Remarks.ReadOnly = true;
            this.Dtl_Remarks.Visible = false;
            // 
            // Dtl_Territory
            // 
            this.Dtl_Territory.DataPropertyName = "TerritoryCode";
            this.Dtl_Territory.HeaderText = "Territory Code";
            this.Dtl_Territory.Name = "Dtl_Territory";
            this.Dtl_Territory.ReadOnly = true;
            this.Dtl_Territory.Visible = false;
            // 
            // Dtl_Region
            // 
            this.Dtl_Region.DataPropertyName = "DivisionCode";
            this.Dtl_Region.HeaderText = "Region Code";
            this.Dtl_Region.Name = "Dtl_Region";
            this.Dtl_Region.ReadOnly = true;
            this.Dtl_Region.Visible = false;
            // 
            // Dtl_Branch
            // 
            this.Dtl_Branch.DataPropertyName = "DepartmentCode";
            this.Dtl_Branch.HeaderText = "Branch Code";
            this.Dtl_Branch.Name = "Dtl_Branch";
            this.Dtl_Branch.ReadOnly = true;
            this.Dtl_Branch.Visible = false;
            // 
            // Dtl_AccCode
            // 
            this.Dtl_AccCode.DataPropertyName = "AccountCode";
            this.Dtl_AccCode.HeaderText = "Account Code";
            this.Dtl_AccCode.Name = "Dtl_AccCode";
            this.Dtl_AccCode.ReadOnly = true;
            this.Dtl_AccCode.Visible = false;
            // 
            // Dtl_AccName
            // 
            this.Dtl_AccName.DataPropertyName = "AccountName";
            this.Dtl_AccName.HeaderText = "Account Name";
            this.Dtl_AccName.Name = "Dtl_AccName";
            this.Dtl_AccName.ReadOnly = true;
            this.Dtl_AccName.Visible = false;
            // 
            // Dtl_Amount
            // 
            this.Dtl_Amount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Dtl_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.Dtl_Amount.DefaultCellStyle = dataGridViewCellStyle3;
            this.Dtl_Amount.HeaderText = "Amount";
            this.Dtl_Amount.Name = "Dtl_Amount";
            this.Dtl_Amount.ReadOnly = true;
            this.Dtl_Amount.Visible = false;
            // 
            // pnl_GLDetailsTotal
            // 
            this.pnl_GLDetailsTotal.Controls.Add(this.lbl_GLTotalRow);
            this.pnl_GLDetailsTotal.Controls.Add(this.lbl_GLTotalAmount);
            this.pnl_GLDetailsTotal.Controls.Add(this.pnl_GLTotalSeparator);
            this.pnl_GLDetailsTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_GLDetailsTotal.Location = new System.Drawing.Point(0, 828);
            this.pnl_GLDetailsTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_GLDetailsTotal.Name = "pnl_GLDetailsTotal";
            this.pnl_GLDetailsTotal.Size = new System.Drawing.Size(1712, 25);
            this.pnl_GLDetailsTotal.TabIndex = 3;
            // 
            // lbl_GLTotalRow
            // 
            this.lbl_GLTotalRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_GLTotalRow.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GLTotalRow.ForeColor = System.Drawing.Color.Black;
            this.lbl_GLTotalRow.Location = new System.Drawing.Point(0, 1);
            this.lbl_GLTotalRow.Name = "lbl_GLTotalRow";
            this.lbl_GLTotalRow.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lbl_GLTotalRow.Size = new System.Drawing.Size(923, 24);
            this.lbl_GLTotalRow.TabIndex = 2;
            this.lbl_GLTotalRow.Text = "Total Rows : 0";
            this.lbl_GLTotalRow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_GLTotalAmount
            // 
            this.lbl_GLTotalAmount.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbl_GLTotalAmount.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GLTotalAmount.ForeColor = System.Drawing.Color.Black;
            this.lbl_GLTotalAmount.Location = new System.Drawing.Point(923, 1);
            this.lbl_GLTotalAmount.Name = "lbl_GLTotalAmount";
            this.lbl_GLTotalAmount.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lbl_GLTotalAmount.Size = new System.Drawing.Size(789, 24);
            this.lbl_GLTotalAmount.TabIndex = 3;
            this.lbl_GLTotalAmount.Text = "Total Amount : 0.00";
            this.lbl_GLTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnl_GLTotalSeparator
            // 
            this.pnl_GLTotalSeparator.BackColor = System.Drawing.Color.Black;
            this.pnl_GLTotalSeparator.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_GLTotalSeparator.Location = new System.Drawing.Point(0, 0);
            this.pnl_GLTotalSeparator.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_GLTotalSeparator.Name = "pnl_GLTotalSeparator";
            this.pnl_GLTotalSeparator.Size = new System.Drawing.Size(1712, 1);
            this.pnl_GLTotalSeparator.TabIndex = 1;
            // 
            // lbl_GLDetails
            // 
            this.lbl_GLDetails.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_GLDetails.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GLDetails.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_GLDetails.Location = new System.Drawing.Point(0, 0);
            this.lbl_GLDetails.Name = "lbl_GLDetails";
            this.lbl_GLDetails.Padding = new System.Windows.Forms.Padding(17, 0, 0, 0);
            this.lbl_GLDetails.Size = new System.Drawing.Size(1712, 28);
            this.lbl_GLDetails.TabIndex = 1;
            this.lbl_GLDetails.Text = "Details";
            this.lbl_GLDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_GLParameter
            // 
            this.pnl_GLParameter.Controls.Add(this.lbl_GLParameter);
            this.pnl_GLParameter.Controls.Add(this.cmb_Date);
            this.pnl_GLParameter.Controls.Add(this.border_Date);
            this.pnl_GLParameter.Controls.Add(this.lbl_GLEndDate);
            this.pnl_GLParameter.Controls.Add(this.lbl_GLStartDate);
            this.pnl_GLParameter.Controls.Add(this.lbl_Date);
            this.pnl_GLParameter.Controls.Add(this.date_GLEndDate);
            this.pnl_GLParameter.Controls.Add(this.date_GLStartDate);
            this.pnl_GLParameter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_GLParameter.Location = new System.Drawing.Point(3, 55);
            this.pnl_GLParameter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_GLParameter.Name = "pnl_GLParameter";
            this.pnl_GLParameter.Size = new System.Drawing.Size(1712, 65);
            this.pnl_GLParameter.TabIndex = 2;
            // 
            // lbl_GLParameter
            // 
            this.lbl_GLParameter.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_GLParameter.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GLParameter.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_GLParameter.Location = new System.Drawing.Point(0, 0);
            this.lbl_GLParameter.Name = "lbl_GLParameter";
            this.lbl_GLParameter.Padding = new System.Windows.Forms.Padding(17, 0, 0, 0);
            this.lbl_GLParameter.Size = new System.Drawing.Size(1712, 28);
            this.lbl_GLParameter.TabIndex = 27;
            this.lbl_GLParameter.Text = "Advances Report";
            this.lbl_GLParameter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_Date
            // 
            this.cmb_Date.DropDownWidth = 225;
            this.cmb_Date.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_Date.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Date.FormattingEnabled = true;
            this.cmb_Date.IntegralHeight = false;
            this.cmb_Date.ItemHeight = 17;
            this.cmb_Date.Items.AddRange(new object[] {
            "Advances - Payroll",
            "Advances per Employee (All Status)",
            "Outstanding Advances Date Range",
            "Outstanding Advances as of Date",
            "Posted Advances as of Date",
            "Bank Payments"});
            this.cmb_Date.Location = new System.Drawing.Point(136, 32);
            this.cmb_Date.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmb_Date.MaxDropDownItems = 10;
            this.cmb_Date.Name = "cmb_Date";
            this.cmb_Date.Size = new System.Drawing.Size(250, 25);
            this.cmb_Date.TabIndex = 25;
            // 
            // border_Date
            // 
            this.border_Date.BackColor = System.Drawing.Color.Transparent;
            this.border_Date.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.border_Date.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.border_Date.Location = new System.Drawing.Point(135, 30);
            this.border_Date.Name = "border_Date";
            this.border_Date.Size = new System.Drawing.Size(253, 29);
            this.border_Date.TabIndex = 24;
            this.border_Date.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.border_Date.UseCustomBackColor = true;
            this.border_Date.UseCustomForeColor = true;
            // 
            // lbl_GLEndDate
            // 
            this.lbl_GLEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lbl_GLEndDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_GLEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_GLEndDate.Location = new System.Drawing.Point(766, 30);
            this.lbl_GLEndDate.Name = "lbl_GLEndDate";
            this.lbl_GLEndDate.Size = new System.Drawing.Size(120, 29);
            this.lbl_GLEndDate.TabIndex = 3;
            this.lbl_GLEndDate.Text = "Date To :";
            this.lbl_GLEndDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_GLEndDate.UseCustomBackColor = true;
            this.lbl_GLEndDate.UseCustomForeColor = true;
            // 
            // lbl_GLStartDate
            // 
            this.lbl_GLStartDate.BackColor = System.Drawing.Color.Transparent;
            this.lbl_GLStartDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_GLStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_GLStartDate.Location = new System.Drawing.Point(403, 30);
            this.lbl_GLStartDate.Name = "lbl_GLStartDate";
            this.lbl_GLStartDate.Size = new System.Drawing.Size(120, 29);
            this.lbl_GLStartDate.TabIndex = 2;
            this.lbl_GLStartDate.Text = "Date From :";
            this.lbl_GLStartDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_GLStartDate.UseCustomBackColor = true;
            this.lbl_GLStartDate.UseCustomForeColor = true;
            // 
            // lbl_Date
            // 
            this.lbl_Date.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Date.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Date.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Date.Location = new System.Drawing.Point(16, 30);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(120, 29);
            this.lbl_Date.TabIndex = 23;
            this.lbl_Date.Text = "Report Name :";
            this.lbl_Date.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Date.UseCustomBackColor = true;
            this.lbl_Date.UseCustomForeColor = true;
            // 
            // date_GLEndDate
            // 
            this.date_GLEndDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.date_GLEndDate.Location = new System.Drawing.Point(885, 30);
            this.date_GLEndDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.date_GLEndDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.date_GLEndDate.Name = "date_GLEndDate";
            this.date_GLEndDate.Size = new System.Drawing.Size(228, 29);
            this.date_GLEndDate.TabIndex = 8;
            // 
            // date_GLStartDate
            // 
            this.date_GLStartDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.date_GLStartDate.Location = new System.Drawing.Point(522, 30);
            this.date_GLStartDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.date_GLStartDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.date_GLStartDate.Name = "date_GLStartDate";
            this.date_GLStartDate.Size = new System.Drawing.Size(228, 29);
            this.date_GLStartDate.TabIndex = 7;
            // 
            // pnl_GLOptions
            // 
            this.pnl_GLOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_GLOptions.Controls.Add(this.btn_GLOptRefresh);
            this.pnl_GLOptions.Controls.Add(this.btn_GLOptPrint);
            this.pnl_GLOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_GLOptions.Location = new System.Drawing.Point(3, 5);
            this.pnl_GLOptions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_GLOptions.Name = "pnl_GLOptions";
            this.pnl_GLOptions.Size = new System.Drawing.Size(1712, 50);
            this.pnl_GLOptions.TabIndex = 1;
            // 
            // btn_GLOptRefresh
            // 
            this.btn_GLOptRefresh.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_GLOptRefresh.FlatAppearance.BorderSize = 0;
            this.btn_GLOptRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_GLOptRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GLOptRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btn_GLOptRefresh.Image")));
            this.btn_GLOptRefresh.Location = new System.Drawing.Point(61, 0);
            this.btn_GLOptRefresh.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_GLOptRefresh.Name = "btn_GLOptRefresh";
            this.btn_GLOptRefresh.Size = new System.Drawing.Size(61, 50);
            this.btn_GLOptRefresh.TabIndex = 3;
            this.btn_GLOptRefresh.UseVisualStyleBackColor = true;
            // 
            // btn_GLOptPrint
            // 
            this.btn_GLOptPrint.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_GLOptPrint.FlatAppearance.BorderSize = 0;
            this.btn_GLOptPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_GLOptPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GLOptPrint.Image = ((System.Drawing.Image)(resources.GetObject("btn_GLOptPrint.Image")));
            this.btn_GLOptPrint.Location = new System.Drawing.Point(0, 0);
            this.btn_GLOptPrint.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btn_GLOptPrint.Name = "btn_GLOptPrint";
            this.btn_GLOptPrint.Size = new System.Drawing.Size(61, 50);
            this.btn_GLOptPrint.TabIndex = 2;
            this.btn_GLOptPrint.UseVisualStyleBackColor = true;
            this.btn_GLOptPrint.Click += new System.EventHandler(this.btn_GLOptPrint_Click);
            // 
            // pnl_GLTabSelector
            // 
            this.pnl_GLTabSelector.Controls.Add(this.GLTabSelector);
            this.pnl_GLTabSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_GLTabSelector.Location = new System.Drawing.Point(41, 62);
            this.pnl_GLTabSelector.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_GLTabSelector.Name = "pnl_GLTabSelector";
            this.pnl_GLTabSelector.Size = new System.Drawing.Size(1726, 49);
            this.pnl_GLTabSelector.TabIndex = 7;
            // 
            // GLTabSelector
            // 
            this.GLTabSelector.BaseTabControl = this.AdvTabControl;
            this.GLTabSelector.Depth = 0;
            this.GLTabSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GLTabSelector.Location = new System.Drawing.Point(0, 0);
            this.GLTabSelector.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.GLTabSelector.MouseState = MaterialSkin.MouseState.HOVER;
            this.GLTabSelector.Name = "GLTabSelector";
            this.GLTabSelector.Size = new System.Drawing.Size(1726, 49);
            this.GLTabSelector.TabIndex = 1;
            this.GLTabSelector.Text = "materialTabSelector1";
            // 
            // pnl_GLMarginRight
            // 
            this.pnl_GLMarginRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnl_GLMarginRight.HorizontalScrollbarBarColor = true;
            this.pnl_GLMarginRight.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_GLMarginRight.HorizontalScrollbarSize = 15;
            this.pnl_GLMarginRight.Location = new System.Drawing.Point(1767, 62);
            this.pnl_GLMarginRight.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_GLMarginRight.Name = "pnl_GLMarginRight";
            this.pnl_GLMarginRight.Size = new System.Drawing.Size(41, 1056);
            this.pnl_GLMarginRight.TabIndex = 6;
            this.pnl_GLMarginRight.VerticalScrollbarBarColor = true;
            this.pnl_GLMarginRight.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_GLMarginRight.VerticalScrollbarSize = 14;
            // 
            // pnl_GLMarginLeft
            // 
            this.pnl_GLMarginLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_GLMarginLeft.HorizontalScrollbarBarColor = true;
            this.pnl_GLMarginLeft.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_GLMarginLeft.HorizontalScrollbarSize = 15;
            this.pnl_GLMarginLeft.Location = new System.Drawing.Point(0, 62);
            this.pnl_GLMarginLeft.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_GLMarginLeft.Name = "pnl_GLMarginLeft";
            this.pnl_GLMarginLeft.Size = new System.Drawing.Size(41, 1056);
            this.pnl_GLMarginLeft.TabIndex = 5;
            this.pnl_GLMarginLeft.VerticalScrollbarBarColor = true;
            this.pnl_GLMarginLeft.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_GLMarginLeft.VerticalScrollbarSize = 14;
            // 
            // pnl_GLHeader
            // 
            this.pnl_GLHeader.BackColor = System.Drawing.Color.White;
            this.pnl_GLHeader.Controls.Add(this.pnl_GLHeaderSeperator);
            this.pnl_GLHeader.Controls.Add(this.btn_GLHeaderBack);
            this.pnl_GLHeader.Controls.Add(this.lbl_GLHeaderTitle);
            this.pnl_GLHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_GLHeader.HorizontalScrollbarBarColor = true;
            this.pnl_GLHeader.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_GLHeader.HorizontalScrollbarSize = 15;
            this.pnl_GLHeader.Location = new System.Drawing.Point(0, 0);
            this.pnl_GLHeader.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_GLHeader.Name = "pnl_GLHeader";
            this.pnl_GLHeader.Size = new System.Drawing.Size(1808, 62);
            this.pnl_GLHeader.TabIndex = 4;
            this.pnl_GLHeader.UseCustomBackColor = true;
            this.pnl_GLHeader.VerticalScrollbarBarColor = true;
            this.pnl_GLHeader.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_GLHeader.VerticalScrollbarSize = 14;
            // 
            // pnl_GLHeaderSeperator
            // 
            this.pnl_GLHeaderSeperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_GLHeaderSeperator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnl_GLHeaderSeperator.HorizontalScrollbarBarColor = true;
            this.pnl_GLHeaderSeperator.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_GLHeaderSeperator.HorizontalScrollbarSize = 15;
            this.pnl_GLHeaderSeperator.Location = new System.Drawing.Point(3, 5);
            this.pnl_GLHeaderSeperator.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_GLHeaderSeperator.Name = "pnl_GLHeaderSeperator";
            this.pnl_GLHeaderSeperator.Size = new System.Drawing.Size(1800, 7);
            this.pnl_GLHeaderSeperator.TabIndex = 1;
            this.pnl_GLHeaderSeperator.UseCustomBackColor = true;
            this.pnl_GLHeaderSeperator.VerticalScrollbarBarColor = true;
            this.pnl_GLHeaderSeperator.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_GLHeaderSeperator.VerticalScrollbarSize = 14;
            // 
            // btn_GLHeaderBack
            // 
            this.btn_GLHeaderBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_GLHeaderBack.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btn_GLHeaderBack.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btn_GLHeaderBack.Image = ((System.Drawing.Image)(resources.GetObject("btn_GLHeaderBack.Image")));
            this.btn_GLHeaderBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_GLHeaderBack.ImageSize = 40;
            this.btn_GLHeaderBack.Location = new System.Drawing.Point(1671, 9);
            this.btn_GLHeaderBack.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_GLHeaderBack.Name = "btn_GLHeaderBack";
            this.btn_GLHeaderBack.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btn_GLHeaderBack.NoFocusImage")));
            this.btn_GLHeaderBack.Size = new System.Drawing.Size(133, 64);
            this.btn_GLHeaderBack.TabIndex = 3;
            this.btn_GLHeaderBack.Text = "Back";
            this.btn_GLHeaderBack.UseCustomBackColor = true;
            this.btn_GLHeaderBack.UseSelectable = true;
            this.btn_GLHeaderBack.Click += new System.EventHandler(this.btn_GLHeaderBack_Click);
            // 
            // lbl_GLHeaderTitle
            // 
            this.lbl_GLHeaderTitle.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lbl_GLHeaderTitle.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lbl_GLHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.lbl_GLHeaderTitle.Location = new System.Drawing.Point(24, 9);
            this.lbl_GLHeaderTitle.Name = "lbl_GLHeaderTitle";
            this.lbl_GLHeaderTitle.Size = new System.Drawing.Size(296, 53);
            this.lbl_GLHeaderTitle.TabIndex = 2;
            this.lbl_GLHeaderTitle.Text = "CM AND DM REPORTS";
            this.lbl_GLHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_GLHeaderTitle.UseCustomBackColor = true;
            this.lbl_GLHeaderTitle.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // AdvMenuStrip
            // 
            this.AdvMenuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.AdvMenuStrip.Depth = 0;
            this.AdvMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Context_Excel,
            this.Context_Pdf});
            this.AdvMenuStrip.MouseState = MaterialSkin.MouseState.HOVER;
            this.AdvMenuStrip.Name = "CRTDetailsMenuStrip";
            this.AdvMenuStrip.Size = new System.Drawing.Size(146, 48);
            // 
            // Context_Excel
            // 
            this.Context_Excel.Name = "Context_Excel";
            this.Context_Excel.Size = new System.Drawing.Size(145, 22);
            this.Context_Excel.Text = "Export to XLS";
            this.Context_Excel.Click += new System.EventHandler(this.Context_Excel_Click);
            // 
            // Context_Pdf
            // 
            this.Context_Pdf.Name = "Context_Pdf";
            this.Context_Pdf.Size = new System.Drawing.Size(145, 22);
            this.Context_Pdf.Text = "Export to PDF";
            this.Context_Pdf.Click += new System.EventHandler(this.Context_Pdf_Click);
            // 
            // pnlAdvancesReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.AdvTabControl);
            this.Controls.Add(this.pnl_GLTabSelector);
            this.Controls.Add(this.pnl_GLMarginRight);
            this.Controls.Add(this.pnl_GLMarginLeft);
            this.Controls.Add(this.pnl_GLHeader);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlAdvancesReport";
            this.Size = new System.Drawing.Size(1808, 1118);
            this.Tag = "CM & DM REPORTS";
            this.AdvTabControl.ResumeLayout(false);
            this.Tab_AdvReport.ResumeLayout(false);
            this.pnl_GLDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GLDetails)).EndInit();
            this.pnl_GLDetailsTotal.ResumeLayout(false);
            this.pnl_GLParameter.ResumeLayout(false);
            this.pnl_GLOptions.ResumeLayout(false);
            this.pnl_GLTabSelector.ResumeLayout(false);
            this.pnl_GLHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.AdvMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnl_GLMarginRight;
        private MetroFramework.Controls.MetroPanel pnl_GLMarginLeft;
        private MetroFramework.Controls.MetroPanel pnl_GLHeader;
        private MetroFramework.Controls.MetroPanel pnl_GLHeaderSeperator;
        private MetroFramework.Controls.MetroLink btn_GLHeaderBack;
        private MetroFramework.Controls.MetroLabel lbl_GLHeaderTitle;
        private System.Windows.Forms.Panel pnl_GLTabSelector;
        private MaterialSkin.Controls.MaterialTabSelector GLTabSelector;
        private MaterialSkin.Controls.MaterialTabControl AdvTabControl;
        private System.Windows.Forms.TabPage Tab_AdvReport;
        private System.Windows.Forms.Panel pnl_GLDetails;
        private System.Windows.Forms.DataGridView dgv_GLDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_JN;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_Acctng;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_SourceType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_SourceDoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_Remarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_Territory;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_Region;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_Branch;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_AccCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_AccName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dtl_Amount;
        private System.Windows.Forms.Panel pnl_GLDetailsTotal;
        private System.Windows.Forms.Label lbl_GLTotalRow;
        private System.Windows.Forms.Label lbl_GLTotalAmount;
        private System.Windows.Forms.Panel pnl_GLTotalSeparator;
        private System.Windows.Forms.Label lbl_GLDetails;
        private System.Windows.Forms.Panel pnl_GLParameter;
        private System.Windows.Forms.Label lbl_GLParameter;
        private System.Windows.Forms.ComboBox cmb_Date;
        private MetroFramework.Controls.MetroLabel border_Date;
        private MetroFramework.Controls.MetroLabel lbl_GLEndDate;
        private MetroFramework.Controls.MetroLabel lbl_GLStartDate;
        private MetroFramework.Controls.MetroLabel lbl_Date;
        private MetroFramework.Controls.MetroDateTime date_GLEndDate;
        private MetroFramework.Controls.MetroDateTime date_GLStartDate;
        private System.Windows.Forms.Panel pnl_GLOptions;
        private System.Windows.Forms.Button btn_GLOptRefresh;
        private System.Windows.Forms.Button btn_GLOptPrint;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private MaterialSkin.Controls.MaterialContextMenuStrip AdvMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem Context_Excel;
        private System.Windows.Forms.ToolStripMenuItem Context_Pdf;
    }
}
