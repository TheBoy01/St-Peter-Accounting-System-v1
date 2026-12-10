namespace SPASv1.Forms.Utilities
{
    partial class pnlHistory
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlHistory));
            this.pnlHistoryBody = new System.Windows.Forms.Panel();
            this.HistoryTabControl = new MaterialSkin.Controls.MaterialTabControl();
            this.Tab_History = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dgv_HistoryInfo = new System.Windows.Forms.DataGridView();
            this.Col_HistNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_HistReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_HistRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_HistAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_HistStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_HistDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_HistAuthor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_HistoryHeader = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.HistoryPnlParameter = new System.Windows.Forms.Panel();
            this.Auth_txtPaymentNo = new MetroFramework.Controls.MetroTextBox();
            this.lbl_HistoryDateFrom = new MetroFramework.Controls.MetroLabel();
            this.lbl_HistoryDateTo = new MetroFramework.Controls.MetroLabel();
            this.date_HistoryDateFrom = new MetroFramework.Controls.MetroDateTime();
            this.date_HistoryDateTo = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.cmb_HistoryFilter = new System.Windows.Forms.ComboBox();
            this.border_HistoryFilter = new MetroFramework.Controls.MetroLabel();
            this.pnl_HistoryCount = new System.Windows.Forms.Panel();
            this.lbl_HistoryInfoCount = new System.Windows.Forms.Label();
            this.pnl_HistoryCountSeperator = new System.Windows.Forms.Panel();
            this.pnl_HistoryOptions = new System.Windows.Forms.Panel();
            this.btn_HistoryOptRefresh = new System.Windows.Forms.Button();
            this.btn_HistoryOptView = new System.Windows.Forms.Button();
            this.pnl_HistoryTabSelector = new System.Windows.Forms.Panel();
            this.HistoryTabSelector = new MaterialSkin.Controls.MaterialTabSelector();
            this.pnl_HistoryMarginRight = new System.Windows.Forms.Panel();
            this.pnl_HistoryMarginLeft = new System.Windows.Forms.Panel();
            this.pnl_HistoryHeader = new System.Windows.Forms.Panel();
            this.lbl_HistoryHeaderTitle = new MetroFramework.Controls.MetroLabel();
            this.btn_HistoryHeaderBack = new MetroFramework.Controls.MetroLink();
            this.pnl_HistoryHeaderSeperator = new MetroFramework.Controls.MetroPanel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.BGworker = new System.ComponentModel.BackgroundWorker();
            this.pnlHistoryBody.SuspendLayout();
            this.HistoryTabControl.SuspendLayout();
            this.Tab_History.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_HistoryInfo)).BeginInit();
            this.panel1.SuspendLayout();
            this.HistoryPnlParameter.SuspendLayout();
            this.pnl_HistoryCount.SuspendLayout();
            this.pnl_HistoryOptions.SuspendLayout();
            this.pnl_HistoryTabSelector.SuspendLayout();
            this.pnl_HistoryHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHistoryBody
            // 
            this.pnlHistoryBody.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnlHistoryBody.Controls.Add(this.HistoryTabControl);
            this.pnlHistoryBody.Controls.Add(this.pnl_HistoryTabSelector);
            this.pnlHistoryBody.Controls.Add(this.pnl_HistoryMarginRight);
            this.pnlHistoryBody.Controls.Add(this.pnl_HistoryMarginLeft);
            this.pnlHistoryBody.Controls.Add(this.pnl_HistoryHeader);
            this.pnlHistoryBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistoryBody.Location = new System.Drawing.Point(0, 0);
            this.pnlHistoryBody.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlHistoryBody.Name = "pnlHistoryBody";
            this.pnlHistoryBody.Size = new System.Drawing.Size(1550, 818);
            this.pnlHistoryBody.TabIndex = 1;
            // 
            // HistoryTabControl
            // 
            this.HistoryTabControl.Controls.Add(this.Tab_History);
            this.HistoryTabControl.Depth = 0;
            this.HistoryTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistoryTabControl.Location = new System.Drawing.Point(41, 111);
            this.HistoryTabControl.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HistoryTabControl.MouseState = MaterialSkin.MouseState.HOVER;
            this.HistoryTabControl.Name = "HistoryTabControl";
            this.HistoryTabControl.SelectedIndex = 0;
            this.HistoryTabControl.Size = new System.Drawing.Size(1468, 707);
            this.HistoryTabControl.TabIndex = 9;
            this.HistoryTabControl.Tag = "";
            // 
            // Tab_History
            // 
            this.Tab_History.Controls.Add(this.tableLayoutPanel1);
            this.Tab_History.Controls.Add(this.pnl_HistoryCount);
            this.Tab_History.Controls.Add(this.pnl_HistoryOptions);
            this.Tab_History.Location = new System.Drawing.Point(4, 25);
            this.Tab_History.Name = "Tab_History";
            this.Tab_History.Padding = new System.Windows.Forms.Padding(3);
            this.Tab_History.Size = new System.Drawing.Size(1460, 678);
            this.Tab_History.TabIndex = 6;
            this.Tab_History.Tag = "HISTORY";
            this.Tab_History.Text = "Trx History";
            this.Tab_History.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.dgv_HistoryInfo, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_HistoryHeader, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 53);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1454, 597);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // dgv_HistoryInfo
            // 
            this.dgv_HistoryInfo.AllowUserToAddRows = false;
            this.dgv_HistoryInfo.AllowUserToDeleteRows = false;
            this.dgv_HistoryInfo.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_HistoryInfo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_HistoryInfo.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgv_HistoryInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_HistoryInfo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_HistoryInfo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_HistoryInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_HistoryInfo.ColumnHeadersHeight = 30;
            this.dgv_HistoryInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_HistoryInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_HistNo,
            this.Col_HistReference,
            this.Col_HistRemarks,
            this.Col_HistAmount,
            this.Col_HistStatus,
            this.Col_HistDate,
            this.Col_HistAuthor});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_HistoryInfo.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgv_HistoryInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_HistoryInfo.EnableHeadersVisualStyles = false;
            this.dgv_HistoryInfo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgv_HistoryInfo.Location = new System.Drawing.Point(3, 104);
            this.dgv_HistoryInfo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_HistoryInfo.MultiSelect = false;
            this.dgv_HistoryInfo.Name = "dgv_HistoryInfo";
            this.dgv_HistoryInfo.ReadOnly = true;
            this.dgv_HistoryInfo.RowHeadersVisible = false;
            this.dgv_HistoryInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_HistoryInfo.Size = new System.Drawing.Size(1448, 489);
            this.dgv_HistoryInfo.TabIndex = 5;
            this.dgv_HistoryInfo.Tag = "HISTORY";
            // 
            // Col_HistNo
            // 
            this.Col_HistNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_HistNo.DataPropertyName = "TrxNo";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_HistNo.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_HistNo.HeaderText = "Trx No";
            this.Col_HistNo.MinimumWidth = 150;
            this.Col_HistNo.Name = "Col_HistNo";
            this.Col_HistNo.ReadOnly = true;
            // 
            // Col_HistReference
            // 
            this.Col_HistReference.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_HistReference.DataPropertyName = "Reference";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_HistReference.DefaultCellStyle = dataGridViewCellStyle4;
            this.Col_HistReference.HeaderText = "Reference";
            this.Col_HistReference.MinimumWidth = 150;
            this.Col_HistReference.Name = "Col_HistReference";
            this.Col_HistReference.ReadOnly = true;
            this.Col_HistReference.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // Col_HistRemarks
            // 
            this.Col_HistRemarks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Col_HistRemarks.DataPropertyName = "Remarks";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Col_HistRemarks.DefaultCellStyle = dataGridViewCellStyle5;
            this.Col_HistRemarks.HeaderText = "Remarks";
            this.Col_HistRemarks.MinimumWidth = 250;
            this.Col_HistRemarks.Name = "Col_HistRemarks";
            this.Col_HistRemarks.ReadOnly = true;
            this.Col_HistRemarks.Width = 250;
            // 
            // Col_HistAmount
            // 
            this.Col_HistAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Col_HistAmount.DataPropertyName = "Amount";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.NullValue = null;
            this.Col_HistAmount.DefaultCellStyle = dataGridViewCellStyle6;
            this.Col_HistAmount.HeaderText = "Amount";
            this.Col_HistAmount.MinimumWidth = 75;
            this.Col_HistAmount.Name = "Col_HistAmount";
            this.Col_HistAmount.ReadOnly = true;
            this.Col_HistAmount.Width = 75;
            // 
            // Col_HistStatus
            // 
            this.Col_HistStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_HistStatus.DataPropertyName = "Status";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_HistStatus.DefaultCellStyle = dataGridViewCellStyle7;
            this.Col_HistStatus.HeaderText = "Status";
            this.Col_HistStatus.MinimumWidth = 150;
            this.Col_HistStatus.Name = "Col_HistStatus";
            this.Col_HistStatus.ReadOnly = true;
            // 
            // Col_HistDate
            // 
            this.Col_HistDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_HistDate.DataPropertyName = "AuditDate";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_HistDate.DefaultCellStyle = dataGridViewCellStyle8;
            this.Col_HistDate.HeaderText = "Date";
            this.Col_HistDate.MinimumWidth = 150;
            this.Col_HistDate.Name = "Col_HistDate";
            this.Col_HistDate.ReadOnly = true;
            // 
            // Col_HistAuthor
            // 
            this.Col_HistAuthor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_HistAuthor.DataPropertyName = "AuditUser";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_HistAuthor.DefaultCellStyle = dataGridViewCellStyle9;
            this.Col_HistAuthor.HeaderText = "Name";
            this.Col_HistAuthor.Name = "Col_HistAuthor";
            this.Col_HistAuthor.ReadOnly = true;
            // 
            // lbl_HistoryHeader
            // 
            this.lbl_HistoryHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_HistoryHeader.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_HistoryHeader.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_HistoryHeader.Location = new System.Drawing.Point(3, 0);
            this.lbl_HistoryHeader.Name = "lbl_HistoryHeader";
            this.lbl_HistoryHeader.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.lbl_HistoryHeader.Size = new System.Drawing.Size(1448, 20);
            this.lbl_HistoryHeader.TabIndex = 2;
            this.lbl_HistoryHeader.Text = "Transaction Detail";
            this.lbl_HistoryHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.HistoryPnlParameter);
            this.panel1.Controls.Add(this.metroLabel2);
            this.panel1.Controls.Add(this.cmb_HistoryFilter);
            this.panel1.Controls.Add(this.border_HistoryFilter);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1448, 74);
            this.panel1.TabIndex = 3;
            // 
            // HistoryPnlParameter
            // 
            this.HistoryPnlParameter.Controls.Add(this.Auth_txtPaymentNo);
            this.HistoryPnlParameter.Controls.Add(this.lbl_HistoryDateFrom);
            this.HistoryPnlParameter.Controls.Add(this.lbl_HistoryDateTo);
            this.HistoryPnlParameter.Controls.Add(this.date_HistoryDateFrom);
            this.HistoryPnlParameter.Controls.Add(this.date_HistoryDateTo);
            this.HistoryPnlParameter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.HistoryPnlParameter.Location = new System.Drawing.Point(0, 36);
            this.HistoryPnlParameter.Name = "HistoryPnlParameter";
            this.HistoryPnlParameter.Size = new System.Drawing.Size(1448, 38);
            this.HistoryPnlParameter.TabIndex = 194;
            this.HistoryPnlParameter.Visible = false;
            // 
            // Auth_txtPaymentNo
            // 
            // 
            // 
            // 
            this.Auth_txtPaymentNo.CustomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Auth_txtPaymentNo.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.Auth_txtPaymentNo.CustomButton.Location = new System.Drawing.Point(356, 1);
            this.Auth_txtPaymentNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Auth_txtPaymentNo.CustomButton.Name = "";
            this.Auth_txtPaymentNo.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.Auth_txtPaymentNo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.Auth_txtPaymentNo.CustomButton.TabIndex = 1;
            this.Auth_txtPaymentNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.Auth_txtPaymentNo.CustomButton.UseSelectable = true;
            this.Auth_txtPaymentNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.Auth_txtPaymentNo.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.Auth_txtPaymentNo.Lines = new string[0];
            this.Auth_txtPaymentNo.Location = new System.Drawing.Point(1061, 5);
            this.Auth_txtPaymentNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Auth_txtPaymentNo.MaxLength = 32767;
            this.Auth_txtPaymentNo.Name = "Auth_txtPaymentNo";
            this.Auth_txtPaymentNo.PasswordChar = '\0';
            this.Auth_txtPaymentNo.PromptText = "Type then hit enter to Search";
            this.Auth_txtPaymentNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.Auth_txtPaymentNo.SelectedText = "";
            this.Auth_txtPaymentNo.SelectionLength = 0;
            this.Auth_txtPaymentNo.SelectionStart = 0;
            this.Auth_txtPaymentNo.ShortcutsEnabled = true;
            this.Auth_txtPaymentNo.ShowButton = true;
            this.Auth_txtPaymentNo.ShowClearButton = true;
            this.Auth_txtPaymentNo.Size = new System.Drawing.Size(384, 29);
            this.Auth_txtPaymentNo.TabIndex = 60042;
            this.Auth_txtPaymentNo.UseSelectable = true;
            this.Auth_txtPaymentNo.WaterMark = "Type then hit enter to Search";
            this.Auth_txtPaymentNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.Auth_txtPaymentNo.WaterMarkFont = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // lbl_HistoryDateFrom
            // 
            this.lbl_HistoryDateFrom.BackColor = System.Drawing.Color.Transparent;
            this.lbl_HistoryDateFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_HistoryDateFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_HistoryDateFrom.Location = new System.Drawing.Point(4, 5);
            this.lbl_HistoryDateFrom.Name = "lbl_HistoryDateFrom";
            this.lbl_HistoryDateFrom.Size = new System.Drawing.Size(163, 29);
            this.lbl_HistoryDateFrom.TabIndex = 190;
            this.lbl_HistoryDateFrom.Text = "Date From :";
            this.lbl_HistoryDateFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_HistoryDateFrom.UseCustomBackColor = true;
            this.lbl_HistoryDateFrom.UseCustomForeColor = true;
            // 
            // lbl_HistoryDateTo
            // 
            this.lbl_HistoryDateTo.BackColor = System.Drawing.Color.Transparent;
            this.lbl_HistoryDateTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_HistoryDateTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_HistoryDateTo.Location = new System.Drawing.Point(352, 5);
            this.lbl_HistoryDateTo.Name = "lbl_HistoryDateTo";
            this.lbl_HistoryDateTo.Size = new System.Drawing.Size(163, 29);
            this.lbl_HistoryDateTo.TabIndex = 191;
            this.lbl_HistoryDateTo.Text = "Date To :";
            this.lbl_HistoryDateTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_HistoryDateTo.UseCustomBackColor = true;
            this.lbl_HistoryDateTo.UseCustomForeColor = true;
            // 
            // date_HistoryDateFrom
            // 
            this.date_HistoryDateFrom.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.date_HistoryDateFrom.Location = new System.Drawing.Point(166, 5);
            this.date_HistoryDateFrom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.date_HistoryDateFrom.MinimumSize = new System.Drawing.Size(0, 29);
            this.date_HistoryDateFrom.Name = "date_HistoryDateFrom";
            this.date_HistoryDateFrom.Size = new System.Drawing.Size(180, 29);
            this.date_HistoryDateFrom.TabIndex = 192;
            // 
            // date_HistoryDateTo
            // 
            this.date_HistoryDateTo.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.date_HistoryDateTo.Location = new System.Drawing.Point(514, 5);
            this.date_HistoryDateTo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.date_HistoryDateTo.MinimumSize = new System.Drawing.Size(0, 29);
            this.date_HistoryDateTo.Name = "date_HistoryDateTo";
            this.date_HistoryDateTo.Size = new System.Drawing.Size(180, 29);
            this.date_HistoryDateTo.TabIndex = 193;
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(4, 4);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(163, 29);
            this.metroLabel2.TabIndex = 189;
            this.metroLabel2.Text = "Transaction Type:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // cmb_HistoryFilter
            // 
            this.cmb_HistoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_HistoryFilter.DropDownWidth = 145;
            this.cmb_HistoryFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_HistoryFilter.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_HistoryFilter.FormattingEnabled = true;
            this.cmb_HistoryFilter.IntegralHeight = false;
            this.cmb_HistoryFilter.ItemHeight = 17;
            this.cmb_HistoryFilter.Items.AddRange(new object[] {
            "APV",
            "PAYMENT"});
            this.cmb_HistoryFilter.Location = new System.Drawing.Point(170, 6);
            this.cmb_HistoryFilter.MaxDropDownItems = 10;
            this.cmb_HistoryFilter.Name = "cmb_HistoryFilter";
            this.cmb_HistoryFilter.Size = new System.Drawing.Size(175, 25);
            this.cmb_HistoryFilter.TabIndex = 5;
            // 
            // border_HistoryFilter
            // 
            this.border_HistoryFilter.BackColor = System.Drawing.Color.Transparent;
            this.border_HistoryFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.border_HistoryFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.border_HistoryFilter.Location = new System.Drawing.Point(166, 4);
            this.border_HistoryFilter.Name = "border_HistoryFilter";
            this.border_HistoryFilter.Size = new System.Drawing.Size(180, 29);
            this.border_HistoryFilter.TabIndex = 4;
            this.border_HistoryFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.border_HistoryFilter.UseCustomBackColor = true;
            this.border_HistoryFilter.UseCustomForeColor = true;
            // 
            // pnl_HistoryCount
            // 
            this.pnl_HistoryCount.Controls.Add(this.lbl_HistoryInfoCount);
            this.pnl_HistoryCount.Controls.Add(this.pnl_HistoryCountSeperator);
            this.pnl_HistoryCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_HistoryCount.Location = new System.Drawing.Point(3, 650);
            this.pnl_HistoryCount.Name = "pnl_HistoryCount";
            this.pnl_HistoryCount.Size = new System.Drawing.Size(1454, 25);
            this.pnl_HistoryCount.TabIndex = 5;
            // 
            // lbl_HistoryInfoCount
            // 
            this.lbl_HistoryInfoCount.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbl_HistoryInfoCount.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_HistoryInfoCount.ForeColor = System.Drawing.Color.Black;
            this.lbl_HistoryInfoCount.Location = new System.Drawing.Point(0, 1);
            this.lbl_HistoryInfoCount.Name = "lbl_HistoryInfoCount";
            this.lbl_HistoryInfoCount.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_HistoryInfoCount.Size = new System.Drawing.Size(150, 24);
            this.lbl_HistoryInfoCount.TabIndex = 2;
            this.lbl_HistoryInfoCount.Text = "Total Rows : 0";
            this.lbl_HistoryInfoCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_HistoryCountSeperator
            // 
            this.pnl_HistoryCountSeperator.BackColor = System.Drawing.Color.Black;
            this.pnl_HistoryCountSeperator.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HistoryCountSeperator.Location = new System.Drawing.Point(0, 0);
            this.pnl_HistoryCountSeperator.Name = "pnl_HistoryCountSeperator";
            this.pnl_HistoryCountSeperator.Size = new System.Drawing.Size(1454, 1);
            this.pnl_HistoryCountSeperator.TabIndex = 1;
            // 
            // pnl_HistoryOptions
            // 
            this.pnl_HistoryOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_HistoryOptions.Controls.Add(this.btn_HistoryOptRefresh);
            this.pnl_HistoryOptions.Controls.Add(this.btn_HistoryOptView);
            this.pnl_HistoryOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HistoryOptions.Location = new System.Drawing.Point(3, 3);
            this.pnl_HistoryOptions.Name = "pnl_HistoryOptions";
            this.pnl_HistoryOptions.Size = new System.Drawing.Size(1454, 50);
            this.pnl_HistoryOptions.TabIndex = 1;
            // 
            // btn_HistoryOptRefresh
            // 
            this.btn_HistoryOptRefresh.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_HistoryOptRefresh.FlatAppearance.BorderSize = 0;
            this.btn_HistoryOptRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_HistoryOptRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_HistoryOptRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btn_HistoryOptRefresh.Image")));
            this.btn_HistoryOptRefresh.Location = new System.Drawing.Point(52, 0);
            this.btn_HistoryOptRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_HistoryOptRefresh.Name = "btn_HistoryOptRefresh";
            this.btn_HistoryOptRefresh.Size = new System.Drawing.Size(52, 50);
            this.btn_HistoryOptRefresh.TabIndex = 3;
            this.btn_HistoryOptRefresh.UseVisualStyleBackColor = true;
            // 
            // btn_HistoryOptView
            // 
            this.btn_HistoryOptView.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_HistoryOptView.FlatAppearance.BorderSize = 0;
            this.btn_HistoryOptView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_HistoryOptView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_HistoryOptView.Image = ((System.Drawing.Image)(resources.GetObject("btn_HistoryOptView.Image")));
            this.btn_HistoryOptView.Location = new System.Drawing.Point(0, 0);
            this.btn_HistoryOptView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_HistoryOptView.Name = "btn_HistoryOptView";
            this.btn_HistoryOptView.Size = new System.Drawing.Size(52, 50);
            this.btn_HistoryOptView.TabIndex = 2;
            this.btn_HistoryOptView.UseVisualStyleBackColor = true;
            // 
            // pnl_HistoryTabSelector
            // 
            this.pnl_HistoryTabSelector.Controls.Add(this.HistoryTabSelector);
            this.pnl_HistoryTabSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HistoryTabSelector.Location = new System.Drawing.Point(41, 62);
            this.pnl_HistoryTabSelector.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_HistoryTabSelector.Name = "pnl_HistoryTabSelector";
            this.pnl_HistoryTabSelector.Size = new System.Drawing.Size(1468, 49);
            this.pnl_HistoryTabSelector.TabIndex = 7;
            // 
            // HistoryTabSelector
            // 
            this.HistoryTabSelector.BaseTabControl = this.HistoryTabControl;
            this.HistoryTabSelector.Depth = 0;
            this.HistoryTabSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistoryTabSelector.Location = new System.Drawing.Point(0, 0);
            this.HistoryTabSelector.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HistoryTabSelector.MouseState = MaterialSkin.MouseState.HOVER;
            this.HistoryTabSelector.Name = "HistoryTabSelector";
            this.HistoryTabSelector.Size = new System.Drawing.Size(1468, 49);
            this.HistoryTabSelector.TabIndex = 8;
            this.HistoryTabSelector.Text = "materialTabSelector1";
            // 
            // pnl_HistoryMarginRight
            // 
            this.pnl_HistoryMarginRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnl_HistoryMarginRight.Location = new System.Drawing.Point(1509, 62);
            this.pnl_HistoryMarginRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_HistoryMarginRight.Name = "pnl_HistoryMarginRight";
            this.pnl_HistoryMarginRight.Size = new System.Drawing.Size(41, 756);
            this.pnl_HistoryMarginRight.TabIndex = 3;
            // 
            // pnl_HistoryMarginLeft
            // 
            this.pnl_HistoryMarginLeft.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnl_HistoryMarginLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_HistoryMarginLeft.Location = new System.Drawing.Point(0, 62);
            this.pnl_HistoryMarginLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_HistoryMarginLeft.Name = "pnl_HistoryMarginLeft";
            this.pnl_HistoryMarginLeft.Size = new System.Drawing.Size(41, 756);
            this.pnl_HistoryMarginLeft.TabIndex = 2;
            // 
            // pnl_HistoryHeader
            // 
            this.pnl_HistoryHeader.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnl_HistoryHeader.Controls.Add(this.lbl_HistoryHeaderTitle);
            this.pnl_HistoryHeader.Controls.Add(this.btn_HistoryHeaderBack);
            this.pnl_HistoryHeader.Controls.Add(this.pnl_HistoryHeaderSeperator);
            this.pnl_HistoryHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HistoryHeader.Location = new System.Drawing.Point(0, 0);
            this.pnl_HistoryHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_HistoryHeader.Name = "pnl_HistoryHeader";
            this.pnl_HistoryHeader.Size = new System.Drawing.Size(1550, 62);
            this.pnl_HistoryHeader.TabIndex = 1;
            // 
            // lbl_HistoryHeaderTitle
            // 
            this.lbl_HistoryHeaderTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbl_HistoryHeaderTitle.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lbl_HistoryHeaderTitle.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lbl_HistoryHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.lbl_HistoryHeaderTitle.Location = new System.Drawing.Point(0, 6);
            this.lbl_HistoryHeaderTitle.Name = "lbl_HistoryHeaderTitle";
            this.lbl_HistoryHeaderTitle.Size = new System.Drawing.Size(212, 56);
            this.lbl_HistoryHeaderTitle.TabIndex = 4;
            this.lbl_HistoryHeaderTitle.Text = "Transaction History";
            this.lbl_HistoryHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_HistoryHeaderTitle.UseCustomBackColor = true;
            this.lbl_HistoryHeaderTitle.UseCustomForeColor = true;
            // 
            // btn_HistoryHeaderBack
            // 
            this.btn_HistoryHeaderBack.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_HistoryHeaderBack.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btn_HistoryHeaderBack.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btn_HistoryHeaderBack.Image = ((System.Drawing.Image)(resources.GetObject("btn_HistoryHeaderBack.Image")));
            this.btn_HistoryHeaderBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_HistoryHeaderBack.ImageSize = 40;
            this.btn_HistoryHeaderBack.Location = new System.Drawing.Point(1436, 6);
            this.btn_HistoryHeaderBack.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_HistoryHeaderBack.Name = "btn_HistoryHeaderBack";
            this.btn_HistoryHeaderBack.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btn_HistoryHeaderBack.NoFocusImage")));
            this.btn_HistoryHeaderBack.Size = new System.Drawing.Size(114, 56);
            this.btn_HistoryHeaderBack.TabIndex = 5;
            this.btn_HistoryHeaderBack.Text = "Back";
            this.btn_HistoryHeaderBack.UseCustomBackColor = true;
            this.btn_HistoryHeaderBack.UseSelectable = true;
            // 
            // pnl_HistoryHeaderSeperator
            // 
            this.pnl_HistoryHeaderSeperator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnl_HistoryHeaderSeperator.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_HistoryHeaderSeperator.HorizontalScrollbarBarColor = true;
            this.pnl_HistoryHeaderSeperator.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_HistoryHeaderSeperator.HorizontalScrollbarSize = 15;
            this.pnl_HistoryHeaderSeperator.Location = new System.Drawing.Point(0, 0);
            this.pnl_HistoryHeaderSeperator.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_HistoryHeaderSeperator.Name = "pnl_HistoryHeaderSeperator";
            this.pnl_HistoryHeaderSeperator.Size = new System.Drawing.Size(1550, 6);
            this.pnl_HistoryHeaderSeperator.TabIndex = 6;
            this.pnl_HistoryHeaderSeperator.UseCustomBackColor = true;
            this.pnl_HistoryHeaderSeperator.VerticalScrollbarBarColor = true;
            this.pnl_HistoryHeaderSeperator.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_HistoryHeaderSeperator.VerticalScrollbarSize = 14;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // BGworker
            // 
            this.BGworker.WorkerReportsProgress = true;
            this.BGworker.WorkerSupportsCancellation = true;
            // 
            // pnlHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlHistoryBody);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlHistory";
            this.Size = new System.Drawing.Size(1550, 818);
            this.pnlHistoryBody.ResumeLayout(false);
            this.HistoryTabControl.ResumeLayout(false);
            this.Tab_History.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_HistoryInfo)).EndInit();
            this.panel1.ResumeLayout(false);
            this.HistoryPnlParameter.ResumeLayout(false);
            this.pnl_HistoryCount.ResumeLayout(false);
            this.pnl_HistoryOptions.ResumeLayout(false);
            this.pnl_HistoryTabSelector.ResumeLayout(false);
            this.pnl_HistoryHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHistoryBody;
        private MaterialSkin.Controls.MaterialTabControl HistoryTabControl;
        private System.Windows.Forms.TabPage Tab_History;
        private System.Windows.Forms.Panel pnl_HistoryCount;
        private System.Windows.Forms.Label lbl_HistoryInfoCount;
        private System.Windows.Forms.Panel pnl_HistoryCountSeperator;
        private System.Windows.Forms.Panel pnl_HistoryOptions;
        private System.Windows.Forms.Button btn_HistoryOptRefresh;
        private System.Windows.Forms.Button btn_HistoryOptView;
        private System.Windows.Forms.Panel pnl_HistoryTabSelector;
        private MaterialSkin.Controls.MaterialTabSelector HistoryTabSelector;
        private System.Windows.Forms.Panel pnl_HistoryMarginRight;
        private System.Windows.Forms.Panel pnl_HistoryMarginLeft;
        private System.Windows.Forms.Panel pnl_HistoryHeader;
        private MetroFramework.Controls.MetroLabel lbl_HistoryHeaderTitle;
        private MetroFramework.Controls.MetroLink btn_HistoryHeaderBack;
        private MetroFramework.Controls.MetroPanel pnl_HistoryHeaderSeperator;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lbl_HistoryHeader;
        private System.Windows.Forms.Panel panel1;
        private MetroFramework.Controls.MetroLabel border_HistoryFilter;
        private System.Windows.Forms.ComboBox cmb_HistoryFilter;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private System.Windows.Forms.Panel HistoryPnlParameter;
        private MetroFramework.Controls.MetroLabel lbl_HistoryDateFrom;
        private MetroFramework.Controls.MetroLabel lbl_HistoryDateTo;
        private MetroFramework.Controls.MetroDateTime date_HistoryDateFrom;
        private MetroFramework.Controls.MetroDateTime date_HistoryDateTo;
        private System.Windows.Forms.DataGridView dgv_HistoryInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_HistNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_HistReference;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_HistRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_HistAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_HistStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_HistDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_HistAuthor;
        private MetroFramework.Controls.MetroTextBox Auth_txtPaymentNo;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        public System.ComponentModel.BackgroundWorker BGworker;

    }
}
