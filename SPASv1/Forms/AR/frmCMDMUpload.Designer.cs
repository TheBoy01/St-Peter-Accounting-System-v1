namespace SPASv1.Forms.AR
{
    partial class frmCMDMUpload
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCMDMUpload));
            this.pnl_UploadBody = new System.Windows.Forms.Panel();
            this.CMDMUploadTabControl = new MaterialSkin.Controls.MaterialTabControl();
            this.Tab_Header = new System.Windows.Forms.TabPage();
            this.dgv_Header = new System.Windows.Forms.DataGridView();
            this.hdr_Selection = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.hdr_CMDMNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_TrxDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_ReferenceNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_EmpCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_EmpName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.hdr_Branch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_Advances = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.hdr_Settlement = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.hdr_Match = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.hdr_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hdr_HF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UploadMenuStrip = new MaterialSkin.Controls.MaterialContextMenuStrip();
            this.Context_AddRow = new System.Windows.Forms.ToolStripMenuItem();
            this.Context_DeleteRow = new System.Windows.Forms.ToolStripMenuItem();
            this.Context_ViewCMDM = new System.Windows.Forms.ToolStripMenuItem();
            this.pnl_HdrTotals = new System.Windows.Forms.Panel();
            this.lbl_HdrTotalRows = new System.Windows.Forms.Label();
            this.pnl_HdrSeparator = new System.Windows.Forms.Panel();
            this.Tab_Entry = new System.Windows.Forms.TabPage();
            this.dgv_Entry = new System.Windows.Forms.DataGridView();
            this.entry_Selection = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.entry_CMDMNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.entry_ReferenceNo = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.entry_AccCode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.entry_AccDesc = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.entry_BranchCode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.entry_Debit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.entry_Credit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnl_EntryTotals = new System.Windows.Forms.Panel();
            this.lbl_EntryTotal = new System.Windows.Forms.Label();
            this.lbl_EntryDebit = new System.Windows.Forms.Label();
            this.lbl_EntryCredit = new System.Windows.Forms.Label();
            this.lbl_EntryTotalRows = new System.Windows.Forms.Label();
            this.pnl_EntrySeparator = new System.Windows.Forms.Panel();
            this.CMDMUploadTabSelector = new MaterialSkin.Controls.MaterialTabSelector();
            this.pnl_CMDMUploadOptions = new System.Windows.Forms.Panel();
            this.btn_UploadOptRefresh = new System.Windows.Forms.Button();
            this.btn_UploadOptSave = new System.Windows.Forms.Button();
            this.btn_UploadOptOpenFile = new System.Windows.Forms.Button();
            this.pnl_UploadTitle = new System.Windows.Forms.Panel();
            this.btn_Close = new System.Windows.Forms.Button();
            this.lbl_UploadTitle = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pnl_UploadSearch = new System.Windows.Forms.Panel();
            this.cmb_UploadSearchFilter = new System.Windows.Forms.ComboBox();
            this.border_UploadSearchFilter = new MetroFramework.Controls.MetroLabel();
            this.txt_UploadSearchFilter = new MetroFramework.Controls.MetroTextBox();
            this.lbl_UploadSearch = new System.Windows.Forms.Label();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pnl_UploadBody.SuspendLayout();
            this.CMDMUploadTabControl.SuspendLayout();
            this.Tab_Header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Header)).BeginInit();
            this.UploadMenuStrip.SuspendLayout();
            this.pnl_HdrTotals.SuspendLayout();
            this.Tab_Entry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Entry)).BeginInit();
            this.pnl_EntryTotals.SuspendLayout();
            this.pnl_CMDMUploadOptions.SuspendLayout();
            this.pnl_UploadTitle.SuspendLayout();
            this.pnl_UploadSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_UploadBody
            // 
            this.pnl_UploadBody.Controls.Add(this.CMDMUploadTabControl);
            this.pnl_UploadBody.Controls.Add(this.pnl_UploadSearch);
            this.pnl_UploadBody.Controls.Add(this.CMDMUploadTabSelector);
            this.pnl_UploadBody.Controls.Add(this.pnl_CMDMUploadOptions);
            this.pnl_UploadBody.Controls.Add(this.pnl_UploadTitle);
            this.pnl_UploadBody.Location = new System.Drawing.Point(2, 2);
            this.pnl_UploadBody.Name = "pnl_UploadBody";
            this.pnl_UploadBody.Size = new System.Drawing.Size(1230, 510);
            this.pnl_UploadBody.TabIndex = 1;
            // 
            // CMDMUploadTabControl
            // 
            this.CMDMUploadTabControl.Controls.Add(this.Tab_Header);
            this.CMDMUploadTabControl.Controls.Add(this.Tab_Entry);
            this.CMDMUploadTabControl.Depth = 0;
            this.CMDMUploadTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CMDMUploadTabControl.Location = new System.Drawing.Point(0, 179);
            this.CMDMUploadTabControl.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.CMDMUploadTabControl.MouseState = MaterialSkin.MouseState.HOVER;
            this.CMDMUploadTabControl.Name = "CMDMUploadTabControl";
            this.CMDMUploadTabControl.SelectedIndex = 0;
            this.CMDMUploadTabControl.Size = new System.Drawing.Size(1230, 331);
            this.CMDMUploadTabControl.TabIndex = 4;
            this.CMDMUploadTabControl.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.CMDMUploadTabControl_Selecting);
            // 
            // Tab_Header
            // 
            this.Tab_Header.Controls.Add(this.dgv_Header);
            this.Tab_Header.Controls.Add(this.pnl_HdrTotals);
            this.Tab_Header.Location = new System.Drawing.Point(4, 22);
            this.Tab_Header.Name = "Tab_Header";
            this.Tab_Header.Size = new System.Drawing.Size(1222, 305);
            this.Tab_Header.TabIndex = 0;
            this.Tab_Header.Text = "Header";
            this.Tab_Header.UseVisualStyleBackColor = true;
            // 
            // dgv_Header
            // 
            this.dgv_Header.AllowUserToDeleteRows = false;
            this.dgv_Header.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_Header.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Header.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgv_Header.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Header.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_Header.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Header.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_Header.ColumnHeadersHeight = 40;
            this.dgv_Header.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Header.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.hdr_Selection,
            this.hdr_CMDMNo,
            this.hdr_TrxDate,
            this.hdr_Type,
            this.hdr_ReferenceNo,
            this.hdr_EmpCode,
            this.hdr_EmpName,
            this.hdr_Branch,
            this.hdr_Remarks,
            this.hdr_Advances,
            this.hdr_Settlement,
            this.hdr_Match,
            this.hdr_Amount,
            this.hdr_HF});
            this.dgv_Header.ContextMenuStrip = this.UploadMenuStrip;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Header.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Header.EnableHeadersVisualStyles = false;
            this.dgv_Header.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgv_Header.Location = new System.Drawing.Point(0, 0);
            this.dgv_Header.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_Header.Name = "dgv_Header";
            this.dgv_Header.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Header.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_Header.RowHeadersWidth = 40;
            this.dgv_Header.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgv_Header.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Header.Size = new System.Drawing.Size(1222, 281);
            this.dgv_Header.TabIndex = 1;
            this.dgv_Header.Tag = "HEADER";
            this.dgv_Header.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgv_Header_CellBeginEdit);
            this.dgv_Header.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv_Header.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgv_Header.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEnter);
            this.dgv_Header.CellValidated += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellValidated);
            this.dgv_Header.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_Header_DataError);
            this.dgv_Header.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_EditingControlShowing);
            this.dgv_Header.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgv_RowPostPaint);
            this.dgv_Header.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgv_RowsAdded);
            this.dgv_Header.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgv_RowsRemoved);
            // 
            // hdr_Selection
            // 
            this.hdr_Selection.HeaderText = " ";
            this.hdr_Selection.MinimumWidth = 50;
            this.hdr_Selection.Name = "hdr_Selection";
            this.hdr_Selection.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.hdr_Selection.Width = 50;
            // 
            // hdr_CMDMNo
            // 
            this.hdr_CMDMNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.hdr_CMDMNo.DataPropertyName = "CMDMNo";
            this.hdr_CMDMNo.HeaderText = "CMDM No";
            this.hdr_CMDMNo.Name = "hdr_CMDMNo";
            this.hdr_CMDMNo.Width = 81;
            // 
            // hdr_TrxDate
            // 
            this.hdr_TrxDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.hdr_TrxDate.DataPropertyName = "TransactionDate";
            this.hdr_TrxDate.HeaderText = "Transaction Date";
            this.hdr_TrxDate.Name = "hdr_TrxDate";
            this.hdr_TrxDate.Width = 112;
            // 
            // hdr_Type
            // 
            this.hdr_Type.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.hdr_Type.DataPropertyName = "CMDMType";
            this.hdr_Type.HeaderText = "Type";
            this.hdr_Type.Name = "hdr_Type";
            this.hdr_Type.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.hdr_Type.Width = 57;
            // 
            // hdr_ReferenceNo
            // 
            this.hdr_ReferenceNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_ReferenceNo.DataPropertyName = "ReferenceNo";
            this.hdr_ReferenceNo.HeaderText = "Reference No";
            this.hdr_ReferenceNo.Name = "hdr_ReferenceNo";
            // 
            // hdr_EmpCode
            // 
            this.hdr_EmpCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_EmpCode.DataPropertyName = "CustomerID";
            this.hdr_EmpCode.HeaderText = "Employee Code";
            this.hdr_EmpCode.Name = "hdr_EmpCode";
            this.hdr_EmpCode.ReadOnly = true;
            // 
            // hdr_EmpName
            // 
            this.hdr_EmpName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_EmpName.DataPropertyName = "CustomerID";
            this.hdr_EmpName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hdr_EmpName.HeaderText = "Employee Name";
            this.hdr_EmpName.Name = "hdr_EmpName";
            this.hdr_EmpName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.hdr_EmpName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // hdr_Branch
            // 
            this.hdr_Branch.DataPropertyName = "BranchCode";
            this.hdr_Branch.HeaderText = "Branch Code";
            this.hdr_Branch.Name = "hdr_Branch";
            // 
            // hdr_Remarks
            // 
            this.hdr_Remarks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_Remarks.DataPropertyName = "Remarks";
            this.hdr_Remarks.HeaderText = "Remarks";
            this.hdr_Remarks.Name = "hdr_Remarks";
            // 
            // hdr_Advances
            // 
            this.hdr_Advances.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_Advances.DataPropertyName = "AdvancesType";
            this.hdr_Advances.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hdr_Advances.HeaderText = "Advances Type";
            this.hdr_Advances.Name = "hdr_Advances";
            this.hdr_Advances.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.hdr_Advances.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // hdr_Settlement
            // 
            this.hdr_Settlement.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_Settlement.DataPropertyName = "Settlement";
            this.hdr_Settlement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hdr_Settlement.HeaderText = "Settlement Option";
            this.hdr_Settlement.Name = "hdr_Settlement";
            this.hdr_Settlement.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.hdr_Settlement.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // hdr_Match
            // 
            this.hdr_Match.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_Match.DataPropertyName = "Match";
            this.hdr_Match.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hdr_Match.HeaderText = "Match";
            this.hdr_Match.MaxDropDownItems = 10;
            this.hdr_Match.Name = "hdr_Match";
            // 
            // hdr_Amount
            // 
            this.hdr_Amount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.hdr_Amount.DefaultCellStyle = dataGridViewCellStyle3;
            this.hdr_Amount.HeaderText = "Amount";
            this.hdr_Amount.Name = "hdr_Amount";
            // 
            // hdr_HF
            // 
            this.hdr_HF.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hdr_HF.DataPropertyName = "HandlingFee";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.NullValue = null;
            this.hdr_HF.DefaultCellStyle = dataGridViewCellStyle4;
            this.hdr_HF.HeaderText = "Handling Fee";
            this.hdr_HF.Name = "hdr_HF";
            // 
            // UploadMenuStrip
            // 
            this.UploadMenuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.UploadMenuStrip.Depth = 0;
            this.UploadMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Context_AddRow,
            this.Context_DeleteRow,
            this.Context_ViewCMDM});
            this.UploadMenuStrip.MouseState = MaterialSkin.MouseState.HOVER;
            this.UploadMenuStrip.Name = "CRTDetailsMenuStrip";
            this.UploadMenuStrip.Size = new System.Drawing.Size(138, 70);
            this.UploadMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.UploadMenuStrip_Opening);
            // 
            // Context_AddRow
            // 
            this.Context_AddRow.Name = "Context_AddRow";
            this.Context_AddRow.Size = new System.Drawing.Size(137, 22);
            this.Context_AddRow.Text = "Add";
            this.Context_AddRow.Click += new System.EventHandler(this.Context_AddRow_Click);
            // 
            // Context_DeleteRow
            // 
            this.Context_DeleteRow.Name = "Context_DeleteRow";
            this.Context_DeleteRow.Size = new System.Drawing.Size(137, 22);
            this.Context_DeleteRow.Text = "Delete";
            this.Context_DeleteRow.Click += new System.EventHandler(this.Context_DeleteRow_Click);
            // 
            // Context_ViewCMDM
            // 
            this.Context_ViewCMDM.Name = "Context_ViewCMDM";
            this.Context_ViewCMDM.Size = new System.Drawing.Size(137, 22);
            this.Context_ViewCMDM.Text = "View Details";
            this.Context_ViewCMDM.Click += new System.EventHandler(this.Context_ViewCMDM_Click);
            // 
            // pnl_HdrTotals
            // 
            this.pnl_HdrTotals.Controls.Add(this.lbl_HdrTotalRows);
            this.pnl_HdrTotals.Controls.Add(this.pnl_HdrSeparator);
            this.pnl_HdrTotals.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_HdrTotals.Location = new System.Drawing.Point(0, 281);
            this.pnl_HdrTotals.Name = "pnl_HdrTotals";
            this.pnl_HdrTotals.Size = new System.Drawing.Size(1222, 24);
            this.pnl_HdrTotals.TabIndex = 2;
            // 
            // lbl_HdrTotalRows
            // 
            this.lbl_HdrTotalRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_HdrTotalRows.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_HdrTotalRows.ForeColor = System.Drawing.Color.Black;
            this.lbl_HdrTotalRows.Location = new System.Drawing.Point(0, 1);
            this.lbl_HdrTotalRows.Name = "lbl_HdrTotalRows";
            this.lbl_HdrTotalRows.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_HdrTotalRows.Size = new System.Drawing.Size(1222, 23);
            this.lbl_HdrTotalRows.TabIndex = 2;
            this.lbl_HdrTotalRows.Text = "Total Rows : 0";
            this.lbl_HdrTotalRows.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_HdrSeparator
            // 
            this.pnl_HdrSeparator.BackColor = System.Drawing.Color.Black;
            this.pnl_HdrSeparator.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HdrSeparator.Location = new System.Drawing.Point(0, 0);
            this.pnl_HdrSeparator.Name = "pnl_HdrSeparator";
            this.pnl_HdrSeparator.Size = new System.Drawing.Size(1222, 1);
            this.pnl_HdrSeparator.TabIndex = 1;
            // 
            // Tab_Entry
            // 
            this.Tab_Entry.Controls.Add(this.dgv_Entry);
            this.Tab_Entry.Controls.Add(this.pnl_EntryTotals);
            this.Tab_Entry.Location = new System.Drawing.Point(4, 22);
            this.Tab_Entry.Name = "Tab_Entry";
            this.Tab_Entry.Size = new System.Drawing.Size(1222, 305);
            this.Tab_Entry.TabIndex = 1;
            this.Tab_Entry.Text = "Entry";
            this.Tab_Entry.UseVisualStyleBackColor = true;
            // 
            // dgv_Entry
            // 
            this.dgv_Entry.AllowUserToDeleteRows = false;
            this.dgv_Entry.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_Entry.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgv_Entry.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgv_Entry.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Entry.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_Entry.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Entry.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgv_Entry.ColumnHeadersHeight = 30;
            this.dgv_Entry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Entry.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.entry_Selection,
            this.entry_CMDMNo,
            this.entry_ReferenceNo,
            this.entry_AccCode,
            this.entry_AccDesc,
            this.entry_BranchCode,
            this.entry_Debit,
            this.entry_Credit});
            this.dgv_Entry.ContextMenuStrip = this.UploadMenuStrip;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Entry.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgv_Entry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Entry.EnableHeadersVisualStyles = false;
            this.dgv_Entry.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgv_Entry.Location = new System.Drawing.Point(0, 0);
            this.dgv_Entry.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_Entry.Name = "dgv_Entry";
            this.dgv_Entry.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Entry.RowHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgv_Entry.RowHeadersWidth = 40;
            this.dgv_Entry.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgv_Entry.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Entry.Size = new System.Drawing.Size(1222, 281);
            this.dgv_Entry.TabIndex = 1;
            this.dgv_Entry.Tag = "ENTRY";
            this.dgv_Entry.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv_Entry.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEnter);
            this.dgv_Entry.CellValidated += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellValidated);
            this.dgv_Entry.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_EditingControlShowing);
            this.dgv_Entry.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgv_RowPostPaint);
            this.dgv_Entry.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgv_RowsAdded);
            this.dgv_Entry.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgv_RowsRemoved);
            // 
            // entry_Selection
            // 
            this.entry_Selection.HeaderText = " ";
            this.entry_Selection.MinimumWidth = 50;
            this.entry_Selection.Name = "entry_Selection";
            this.entry_Selection.ReadOnly = true;
            this.entry_Selection.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.entry_Selection.Width = 50;
            // 
            // entry_CMDMNo
            // 
            this.entry_CMDMNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.entry_CMDMNo.DataPropertyName = "CMDMNo";
            this.entry_CMDMNo.HeaderText = "CMDM No";
            this.entry_CMDMNo.Name = "entry_CMDMNo";
            this.entry_CMDMNo.ReadOnly = true;
            // 
            // entry_ReferenceNo
            // 
            this.entry_ReferenceNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.entry_ReferenceNo.DataPropertyName = "ReferenceNo";
            this.entry_ReferenceNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.entry_ReferenceNo.HeaderText = "Reference No";
            this.entry_ReferenceNo.Name = "entry_ReferenceNo";
            this.entry_ReferenceNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.entry_ReferenceNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // entry_AccCode
            // 
            this.entry_AccCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.entry_AccCode.DataPropertyName = "AccountCode";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.entry_AccCode.DefaultCellStyle = dataGridViewCellStyle9;
            this.entry_AccCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.entry_AccCode.HeaderText = "COA";
            this.entry_AccCode.Name = "entry_AccCode";
            this.entry_AccCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.entry_AccCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // entry_AccDesc
            // 
            this.entry_AccDesc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.entry_AccDesc.DataPropertyName = "AccountCode";
            this.entry_AccDesc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.entry_AccDesc.HeaderText = "Description";
            this.entry_AccDesc.Name = "entry_AccDesc";
            this.entry_AccDesc.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.entry_AccDesc.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // entry_BranchCode
            // 
            this.entry_BranchCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.entry_BranchCode.DataPropertyName = "BranchCode";
            this.entry_BranchCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.entry_BranchCode.HeaderText = "Branch Code";
            this.entry_BranchCode.Name = "entry_BranchCode";
            // 
            // entry_Debit
            // 
            this.entry_Debit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.entry_Debit.DataPropertyName = "Debit";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle10.Format = "N2";
            this.entry_Debit.DefaultCellStyle = dataGridViewCellStyle10;
            this.entry_Debit.HeaderText = "Debit";
            this.entry_Debit.Name = "entry_Debit";
            // 
            // entry_Credit
            // 
            this.entry_Credit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.entry_Credit.DataPropertyName = "Credit";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle11.Format = "N2";
            this.entry_Credit.DefaultCellStyle = dataGridViewCellStyle11;
            this.entry_Credit.HeaderText = "Credit";
            this.entry_Credit.Name = "entry_Credit";
            // 
            // pnl_EntryTotals
            // 
            this.pnl_EntryTotals.BackColor = System.Drawing.Color.White;
            this.pnl_EntryTotals.Controls.Add(this.lbl_EntryTotal);
            this.pnl_EntryTotals.Controls.Add(this.lbl_EntryDebit);
            this.pnl_EntryTotals.Controls.Add(this.lbl_EntryCredit);
            this.pnl_EntryTotals.Controls.Add(this.lbl_EntryTotalRows);
            this.pnl_EntryTotals.Controls.Add(this.pnl_EntrySeparator);
            this.pnl_EntryTotals.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_EntryTotals.Location = new System.Drawing.Point(0, 281);
            this.pnl_EntryTotals.Name = "pnl_EntryTotals";
            this.pnl_EntryTotals.Size = new System.Drawing.Size(1222, 24);
            this.pnl_EntryTotals.TabIndex = 2;
            // 
            // lbl_EntryTotal
            // 
            this.lbl_EntryTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbl_EntryTotal.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EntryTotal.ForeColor = System.Drawing.Color.Black;
            this.lbl_EntryTotal.Location = new System.Drawing.Point(648, 1);
            this.lbl_EntryTotal.Name = "lbl_EntryTotal";
            this.lbl_EntryTotal.Size = new System.Drawing.Size(200, 23);
            this.lbl_EntryTotal.TabIndex = 3;
            this.lbl_EntryTotal.Text = "Total :";
            this.lbl_EntryTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_EntryDebit
            // 
            this.lbl_EntryDebit.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbl_EntryDebit.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EntryDebit.ForeColor = System.Drawing.Color.Black;
            this.lbl_EntryDebit.Location = new System.Drawing.Point(848, 1);
            this.lbl_EntryDebit.Name = "lbl_EntryDebit";
            this.lbl_EntryDebit.Size = new System.Drawing.Size(193, 23);
            this.lbl_EntryDebit.TabIndex = 4;
            this.lbl_EntryDebit.Text = "0.00";
            this.lbl_EntryDebit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_EntryCredit
            // 
            this.lbl_EntryCredit.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbl_EntryCredit.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EntryCredit.ForeColor = System.Drawing.Color.Black;
            this.lbl_EntryCredit.Location = new System.Drawing.Point(1041, 1);
            this.lbl_EntryCredit.Name = "lbl_EntryCredit";
            this.lbl_EntryCredit.Size = new System.Drawing.Size(181, 23);
            this.lbl_EntryCredit.TabIndex = 5;
            this.lbl_EntryCredit.Text = "0.00";
            this.lbl_EntryCredit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_EntryTotalRows
            // 
            this.lbl_EntryTotalRows.BackColor = System.Drawing.Color.Transparent;
            this.lbl_EntryTotalRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_EntryTotalRows.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EntryTotalRows.ForeColor = System.Drawing.Color.Black;
            this.lbl_EntryTotalRows.Location = new System.Drawing.Point(0, 1);
            this.lbl_EntryTotalRows.Name = "lbl_EntryTotalRows";
            this.lbl_EntryTotalRows.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_EntryTotalRows.Size = new System.Drawing.Size(1222, 23);
            this.lbl_EntryTotalRows.TabIndex = 2;
            this.lbl_EntryTotalRows.Text = "Total Rows : 0";
            this.lbl_EntryTotalRows.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_EntrySeparator
            // 
            this.pnl_EntrySeparator.BackColor = System.Drawing.Color.Black;
            this.pnl_EntrySeparator.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_EntrySeparator.Location = new System.Drawing.Point(0, 0);
            this.pnl_EntrySeparator.Name = "pnl_EntrySeparator";
            this.pnl_EntrySeparator.Size = new System.Drawing.Size(1222, 1);
            this.pnl_EntrySeparator.TabIndex = 1;
            // 
            // CMDMUploadTabSelector
            // 
            this.CMDMUploadTabSelector.BaseTabControl = this.CMDMUploadTabControl;
            this.CMDMUploadTabSelector.Depth = 0;
            this.CMDMUploadTabSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.CMDMUploadTabSelector.Location = new System.Drawing.Point(0, 90);
            this.CMDMUploadTabSelector.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.CMDMUploadTabSelector.MouseState = MaterialSkin.MouseState.HOVER;
            this.CMDMUploadTabSelector.Name = "CMDMUploadTabSelector";
            this.CMDMUploadTabSelector.Size = new System.Drawing.Size(1230, 49);
            this.CMDMUploadTabSelector.TabIndex = 3;
            this.CMDMUploadTabSelector.Text = "materialTabSelector1";
            // 
            // pnl_CMDMUploadOptions
            // 
            this.pnl_CMDMUploadOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_CMDMUploadOptions.Controls.Add(this.btn_UploadOptRefresh);
            this.pnl_CMDMUploadOptions.Controls.Add(this.btn_UploadOptSave);
            this.pnl_CMDMUploadOptions.Controls.Add(this.btn_UploadOptOpenFile);
            this.pnl_CMDMUploadOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_CMDMUploadOptions.Location = new System.Drawing.Point(0, 40);
            this.pnl_CMDMUploadOptions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_CMDMUploadOptions.Name = "pnl_CMDMUploadOptions";
            this.pnl_CMDMUploadOptions.Size = new System.Drawing.Size(1230, 50);
            this.pnl_CMDMUploadOptions.TabIndex = 2;
            // 
            // btn_UploadOptRefresh
            // 
            this.btn_UploadOptRefresh.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_UploadOptRefresh.FlatAppearance.BorderSize = 0;
            this.btn_UploadOptRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_UploadOptRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UploadOptRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btn_UploadOptRefresh.Image")));
            this.btn_UploadOptRefresh.Location = new System.Drawing.Point(104, 0);
            this.btn_UploadOptRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_UploadOptRefresh.Name = "btn_UploadOptRefresh";
            this.btn_UploadOptRefresh.Size = new System.Drawing.Size(52, 50);
            this.btn_UploadOptRefresh.TabIndex = 3;
            this.btn_UploadOptRefresh.UseVisualStyleBackColor = true;
            this.btn_UploadOptRefresh.Click += new System.EventHandler(this.btn_UploadOptRefresh_Click);
            // 
            // btn_UploadOptSave
            // 
            this.btn_UploadOptSave.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_UploadOptSave.Enabled = false;
            this.btn_UploadOptSave.FlatAppearance.BorderSize = 0;
            this.btn_UploadOptSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_UploadOptSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UploadOptSave.Image = ((System.Drawing.Image)(resources.GetObject("btn_UploadOptSave.Image")));
            this.btn_UploadOptSave.Location = new System.Drawing.Point(52, 0);
            this.btn_UploadOptSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_UploadOptSave.Name = "btn_UploadOptSave";
            this.btn_UploadOptSave.Size = new System.Drawing.Size(52, 50);
            this.btn_UploadOptSave.TabIndex = 2;
            this.btn_UploadOptSave.UseVisualStyleBackColor = true;
            this.btn_UploadOptSave.Click += new System.EventHandler(this.btn_UploadOptSave_Click);
            // 
            // btn_UploadOptOpenFile
            // 
            this.btn_UploadOptOpenFile.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_UploadOptOpenFile.FlatAppearance.BorderSize = 0;
            this.btn_UploadOptOpenFile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_UploadOptOpenFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UploadOptOpenFile.Image = ((System.Drawing.Image)(resources.GetObject("btn_UploadOptOpenFile.Image")));
            this.btn_UploadOptOpenFile.Location = new System.Drawing.Point(0, 0);
            this.btn_UploadOptOpenFile.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_UploadOptOpenFile.Name = "btn_UploadOptOpenFile";
            this.btn_UploadOptOpenFile.Size = new System.Drawing.Size(52, 50);
            this.btn_UploadOptOpenFile.TabIndex = 1;
            this.btn_UploadOptOpenFile.UseVisualStyleBackColor = true;
            this.btn_UploadOptOpenFile.Click += new System.EventHandler(this.btn_UploadOptOpenFile_Click);
            // 
            // pnl_UploadTitle
            // 
            this.pnl_UploadTitle.BackColor = System.Drawing.Color.White;
            this.pnl_UploadTitle.Controls.Add(this.btn_Close);
            this.pnl_UploadTitle.Controls.Add(this.lbl_UploadTitle);
            this.pnl_UploadTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_UploadTitle.Location = new System.Drawing.Point(0, 0);
            this.pnl_UploadTitle.Name = "pnl_UploadTitle";
            this.pnl_UploadTitle.Size = new System.Drawing.Size(1230, 40);
            this.pnl_UploadTitle.TabIndex = 1;
            // 
            // btn_Close
            // 
            this.btn_Close.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Close.FlatAppearance.BorderSize = 0;
            this.btn_Close.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Image = ((System.Drawing.Image)(resources.GetObject("btn_Close.Image")));
            this.btn_Close.Location = new System.Drawing.Point(1185, 0);
            this.btn_Close.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(45, 40);
            this.btn_Close.TabIndex = 2;
            this.btn_Close.UseVisualStyleBackColor = true;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // lbl_UploadTitle
            // 
            this.lbl_UploadTitle.BackColor = System.Drawing.Color.White;
            this.lbl_UploadTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_UploadTitle.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_UploadTitle.ForeColor = System.Drawing.Color.Black;
            this.lbl_UploadTitle.Location = new System.Drawing.Point(0, 0);
            this.lbl_UploadTitle.Name = "lbl_UploadTitle";
            this.lbl_UploadTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_UploadTitle.Size = new System.Drawing.Size(1230, 40);
            this.lbl_UploadTitle.TabIndex = 1;
            this.lbl_UploadTitle.Text = "CMDM Upload Excel";
            this.lbl_UploadTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // pnl_UploadSearch
            // 
            this.pnl_UploadSearch.BackColor = System.Drawing.Color.White;
            this.pnl_UploadSearch.Controls.Add(this.lbl_UploadSearch);
            this.pnl_UploadSearch.Controls.Add(this.cmb_UploadSearchFilter);
            this.pnl_UploadSearch.Controls.Add(this.border_UploadSearchFilter);
            this.pnl_UploadSearch.Controls.Add(this.txt_UploadSearchFilter);
            this.pnl_UploadSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_UploadSearch.Location = new System.Drawing.Point(0, 139);
            this.pnl_UploadSearch.Name = "pnl_UploadSearch";
            this.pnl_UploadSearch.Size = new System.Drawing.Size(1230, 40);
            this.pnl_UploadSearch.TabIndex = 4;
            // 
            // cmb_UploadSearchFilter
            // 
            this.cmb_UploadSearchFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_UploadSearchFilter.DropDownWidth = 145;
            this.cmb_UploadSearchFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_UploadSearchFilter.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_UploadSearchFilter.FormattingEnabled = true;
            this.cmb_UploadSearchFilter.IntegralHeight = false;
            this.cmb_UploadSearchFilter.ItemHeight = 17;
            this.cmb_UploadSearchFilter.Location = new System.Drawing.Point(802, 8);
            this.cmb_UploadSearchFilter.MaxDropDownItems = 10;
            this.cmb_UploadSearchFilter.Name = "cmb_UploadSearchFilter";
            this.cmb_UploadSearchFilter.Size = new System.Drawing.Size(195, 25);
            this.cmb_UploadSearchFilter.TabIndex = 6;
            // 
            // border_UploadSearchFilter
            // 
            this.border_UploadSearchFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.border_UploadSearchFilter.Location = new System.Drawing.Point(799, 6);
            this.border_UploadSearchFilter.Name = "border_UploadSearchFilter";
            this.border_UploadSearchFilter.Size = new System.Drawing.Size(200, 29);
            this.border_UploadSearchFilter.TabIndex = 5;
            this.border_UploadSearchFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UploadSearchFilter
            // 
            // 
            // 
            // 
            this.txt_UploadSearchFilter.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.txt_UploadSearchFilter.CustomButton.Location = new System.Drawing.Point(200, 1);
            this.txt_UploadSearchFilter.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_UploadSearchFilter.CustomButton.Name = "";
            this.txt_UploadSearchFilter.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_UploadSearchFilter.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_UploadSearchFilter.CustomButton.TabIndex = 1;
            this.txt_UploadSearchFilter.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_UploadSearchFilter.CustomButton.UseSelectable = true;
            this.txt_UploadSearchFilter.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_UploadSearchFilter.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_UploadSearchFilter.Lines = new string[0];
            this.txt_UploadSearchFilter.Location = new System.Drawing.Point(998, 6);
            this.txt_UploadSearchFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_UploadSearchFilter.MaxLength = 32767;
            this.txt_UploadSearchFilter.Name = "txt_UploadSearchFilter";
            this.txt_UploadSearchFilter.PasswordChar = '\0';
            this.txt_UploadSearchFilter.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_UploadSearchFilter.SelectedText = "";
            this.txt_UploadSearchFilter.SelectionLength = 0;
            this.txt_UploadSearchFilter.SelectionStart = 0;
            this.txt_UploadSearchFilter.ShortcutsEnabled = true;
            this.txt_UploadSearchFilter.ShowButton = true;
            this.txt_UploadSearchFilter.Size = new System.Drawing.Size(228, 29);
            this.txt_UploadSearchFilter.TabIndex = 7;
            this.txt_UploadSearchFilter.Tag = "";
            this.txt_UploadSearchFilter.UseSelectable = true;
            this.txt_UploadSearchFilter.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_UploadSearchFilter.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt_UploadSearchFilter.ButtonClick += new MetroFramework.Controls.MetroTextBox.ButClick(this.txt_UploadSearchFilter_ButtonClick);
            this.txt_UploadSearchFilter.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_UploadSearchFilter_KeyDown);
            // 
            // lbl_UploadSearch
            // 
            this.lbl_UploadSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_UploadSearch.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_UploadSearch.Location = new System.Drawing.Point(714, 3);
            this.lbl_UploadSearch.Name = "lbl_UploadSearch";
            this.lbl_UploadSearch.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_UploadSearch.Size = new System.Drawing.Size(85, 35);
            this.lbl_UploadSearch.TabIndex = 8;
            this.lbl_UploadSearch.Text = "Search By :";
            this.lbl_UploadSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // frmCMDMUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1234, 514);
            this.Controls.Add(this.pnl_UploadBody);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCMDMUpload";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCMDMUpload";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmCMDMUpload_FormClosed);
            this.Load += new System.EventHandler(this.frmCMDMUpload_Load);
            this.pnl_UploadBody.ResumeLayout(false);
            this.CMDMUploadTabControl.ResumeLayout(false);
            this.Tab_Header.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Header)).EndInit();
            this.UploadMenuStrip.ResumeLayout(false);
            this.pnl_HdrTotals.ResumeLayout(false);
            this.Tab_Entry.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Entry)).EndInit();
            this.pnl_EntryTotals.ResumeLayout(false);
            this.pnl_CMDMUploadOptions.ResumeLayout(false);
            this.pnl_UploadTitle.ResumeLayout(false);
            this.pnl_UploadSearch.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_UploadBody;
        private MaterialSkin.Controls.MaterialTabControl CMDMUploadTabControl;
        private System.Windows.Forms.TabPage Tab_Header;
        private System.Windows.Forms.DataGridView dgv_Header;
        private System.Windows.Forms.Panel pnl_HdrTotals;
        private System.Windows.Forms.Label lbl_HdrTotalRows;
        private System.Windows.Forms.Panel pnl_HdrSeparator;
        private System.Windows.Forms.TabPage Tab_Entry;
        private System.Windows.Forms.DataGridView dgv_Entry;
        private System.Windows.Forms.Panel pnl_EntryTotals;
        private System.Windows.Forms.Label lbl_EntryTotalRows;
        private System.Windows.Forms.Panel pnl_EntrySeparator;
        private MaterialSkin.Controls.MaterialTabSelector CMDMUploadTabSelector;
        private System.Windows.Forms.Panel pnl_CMDMUploadOptions;
        private System.Windows.Forms.Label lbl_UploadTitle;
        private System.Windows.Forms.Label lbl_EntryTotal;
        private System.Windows.Forms.Label lbl_EntryDebit;
        private System.Windows.Forms.Label lbl_EntryCredit;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel pnl_UploadTitle;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_UploadOptRefresh;
        private MaterialSkin.Controls.MaterialContextMenuStrip UploadMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem Context_AddRow;
        private System.Windows.Forms.ToolStripMenuItem Context_DeleteRow;
        private System.Windows.Forms.ToolStripMenuItem Context_ViewCMDM;
        private System.Windows.Forms.Button btn_UploadOptSave;
        private System.Windows.Forms.Button btn_UploadOptOpenFile;
        private System.Windows.Forms.DataGridViewCheckBoxColumn entry_Selection;
        private System.Windows.Forms.DataGridViewTextBoxColumn entry_CMDMNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn entry_ReferenceNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn entry_AccCode;
        private System.Windows.Forms.DataGridViewComboBoxColumn entry_AccDesc;
        private System.Windows.Forms.DataGridViewComboBoxColumn entry_BranchCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn entry_Debit;
        private System.Windows.Forms.DataGridViewTextBoxColumn entry_Credit;
        private System.Windows.Forms.DataGridViewCheckBoxColumn hdr_Selection;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_CMDMNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_TrxDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_ReferenceNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_EmpCode;
        private System.Windows.Forms.DataGridViewComboBoxColumn hdr_EmpName;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_Branch;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_Remarks;
        private System.Windows.Forms.DataGridViewComboBoxColumn hdr_Advances;
        private System.Windows.Forms.DataGridViewComboBoxColumn hdr_Settlement;
        private System.Windows.Forms.DataGridViewComboBoxColumn hdr_Match;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn hdr_HF;
        private System.Windows.Forms.Panel pnl_UploadSearch;
        private System.Windows.Forms.ComboBox cmb_UploadSearchFilter;
        private MetroFramework.Controls.MetroLabel border_UploadSearchFilter;
        private MetroFramework.Controls.MetroTextBox txt_UploadSearchFilter;
        private System.Windows.Forms.Label lbl_UploadSearch;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
    }
}