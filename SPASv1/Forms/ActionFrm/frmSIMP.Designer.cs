namespace SPASv1.Forms.ActionFrm
{
    partial class frmSIMP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSIMP));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnOK = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgv_SIMP = new System.Windows.Forms.DataGridView();
            this.CheckName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentDate = new DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn();
            this.InvoiceContMenuView = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SAMP_cmbBatchNo = new MetroFramework.Controls.MetroComboBox();
            this.metroLabel28 = new MetroFramework.Controls.MetroLabel();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblInputTotal = new System.Windows.Forms.Label();
            this.lblAPVTotalAMount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.panel2.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SIMP)).BeginInit();
            this.InvoiceContMenuView.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btnOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.ForeColor = System.Drawing.Color.Black;
            this.btnOK.Location = new System.Drawing.Point(0, 0);
            this.btnOK.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(805, 58);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnOK);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 441);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(805, 58);
            this.panel2.TabIndex = 364;
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.btnbk1);
            this.HeaderPanel.Controls.Add(this.metroPanel2);
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 14;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(805, 62);
            this.HeaderPanel.TabIndex = 365;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 14;
            // 
            // btnbk1
            // 
            this.btnbk1.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(691, 7);
            this.btnbk1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnbk1.Name = "btnbk1";
            this.btnbk1.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btnbk1.NoFocusImage")));
            this.btnbk1.Size = new System.Drawing.Size(114, 55);
            this.btnbk1.TabIndex = 5;
            this.btnbk1.Text = "Back";
            this.btnbk1.UseCustomBackColor = true;
            this.btnbk1.UseSelectable = true;
            this.btnbk1.Click += new System.EventHandler(this.btnbk1_Click);
            // 
            // metroPanel2
            // 
            this.metroPanel2.BackColor = System.Drawing.Color.DarkOrange;
            this.metroPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroPanel2.HorizontalScrollbarBarColor = true;
            this.metroPanel2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel2.HorizontalScrollbarSize = 14;
            this.metroPanel2.Location = new System.Drawing.Point(0, 0);
            this.metroPanel2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.metroPanel2.Name = "metroPanel2";
            this.metroPanel2.Size = new System.Drawing.Size(805, 7);
            this.metroPanel2.TabIndex = 4;
            this.metroPanel2.UseCustomBackColor = true;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 14;
            // 
            // metroLabel1
            // 
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.metroLabel1.Location = new System.Drawing.Point(24, 8);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(296, 60);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "&Single APV Multiple Payment";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(6, 62);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(793, 6);
            this.pnlTop.TabIndex = 366;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 62);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(6, 379);
            this.pnlLeft.TabIndex = 367;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(6, 435);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(793, 6);
            this.pnlBottom.TabIndex = 368;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(799, 62);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(6, 379);
            this.pnlRight.TabIndex = 369;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.dgv_SIMP);
            this.pnlMain.Controls.Add(this.panel1);
            this.pnlMain.Controls.Add(this.pnlTotal);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(6, 68);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(793, 367);
            this.pnlMain.TabIndex = 370;
            // 
            // dgv_SIMP
            // 
            this.dgv_SIMP.AllowUserToDeleteRows = false;
            this.dgv_SIMP.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_SIMP.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_SIMP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_SIMP.BackgroundColor = System.Drawing.Color.White;
            this.dgv_SIMP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_SIMP.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_SIMP.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_SIMP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_SIMP.ColumnHeadersHeight = 30;
            this.dgv_SIMP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_SIMP.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CheckName,
            this.Amount,
            this.PaymentDate});
            this.dgv_SIMP.ContextMenuStrip = this.InvoiceContMenuView;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_SIMP.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_SIMP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_SIMP.EnableHeadersVisualStyles = false;
            this.dgv_SIMP.Location = new System.Drawing.Point(0, 31);
            this.dgv_SIMP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_SIMP.MultiSelect = false;
            this.dgv_SIMP.Name = "dgv_SIMP";
            this.dgv_SIMP.RowHeadersVisible = false;
            this.dgv_SIMP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_SIMP.Size = new System.Drawing.Size(793, 313);
            this.dgv_SIMP.TabIndex = 60050;
            this.dgv_SIMP.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_SIMP_CellEndEdit);
            this.dgv_SIMP.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_SIMP_EditingControlShowing);
            // 
            // CheckName
            // 
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CheckName.DefaultCellStyle = dataGridViewCellStyle3;
            this.CheckName.HeaderText = "Check Name";
            this.CheckName.Name = "CheckName";
            // 
            // Amount
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.Format = "n2";
            this.Amount.DefaultCellStyle = dataGridViewCellStyle4;
            this.Amount.HeaderText = "Amount";
            this.Amount.Name = "Amount";
            // 
            // PaymentDate
            // 
            // 
            // 
            // 
            this.PaymentDate.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.PaymentDate.BackgroundStyle.Class = "DataGridViewDateTimeBorder";
            this.PaymentDate.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.PaymentDate.BackgroundStyle.TextColor = System.Drawing.Color.Black;
            this.PaymentDate.ButtonDropDown.Visible = true;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.Format = "D";
            dataGridViewCellStyle5.NullValue = null;
            this.PaymentDate.DefaultCellStyle = dataGridViewCellStyle5;
            this.PaymentDate.HeaderText = "Payment Date";
            this.PaymentDate.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left;
            // 
            // 
            // 
            this.PaymentDate.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.PaymentDate.MonthCalendar.BackgroundStyle.BackColor = System.Drawing.SystemColors.Window;
            this.PaymentDate.MonthCalendar.BackgroundStyle.Class = "";
            this.PaymentDate.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.PaymentDate.MonthCalendar.CommandsBackgroundStyle.Class = "";
            this.PaymentDate.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.PaymentDate.MonthCalendar.DisplayMonth = new System.DateTime(2020, 7, 1, 0, 0, 0, 0);
            this.PaymentDate.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.PaymentDate.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.PaymentDate.MonthCalendar.NavigationBackgroundStyle.Class = "";
            this.PaymentDate.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.PaymentDate.MonthCalendar.WeeklyMarkedDays = new System.DayOfWeek[0];
            this.PaymentDate.Name = "PaymentDate";
            this.PaymentDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // InvoiceContMenuView
            // 
            this.InvoiceContMenuView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Delete});
            this.InvoiceContMenuView.Name = "ContMenuView";
            this.InvoiceContMenuView.Size = new System.Drawing.Size(108, 26);
            // 
            // Delete
            // 
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(107, 22);
            this.Delete.Text = "Delete";
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.SAMP_cmbBatchNo);
            this.panel1.Controls.Add(this.metroLabel28);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(793, 31);
            this.panel1.TabIndex = 60049;
            // 
            // SAMP_cmbBatchNo
            // 
            this.SAMP_cmbBatchNo.Dock = System.Windows.Forms.DockStyle.Left;
            this.SAMP_cmbBatchNo.DropDownHeight = 115;
            this.SAMP_cmbBatchNo.FormattingEnabled = true;
            this.SAMP_cmbBatchNo.IntegralHeight = false;
            this.SAMP_cmbBatchNo.ItemHeight = 23;
            this.SAMP_cmbBatchNo.Location = new System.Drawing.Point(110, 0);
            this.SAMP_cmbBatchNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SAMP_cmbBatchNo.Name = "SAMP_cmbBatchNo";
            this.SAMP_cmbBatchNo.Size = new System.Drawing.Size(290, 29);
            this.SAMP_cmbBatchNo.TabIndex = 60049;
            this.SAMP_cmbBatchNo.UseSelectable = true;
            // 
            // metroLabel28
            // 
            this.metroLabel28.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel28.Location = new System.Drawing.Point(0, 0);
            this.metroLabel28.Name = "metroLabel28";
            this.metroLabel28.Size = new System.Drawing.Size(110, 31);
            this.metroLabel28.TabIndex = 60047;
            this.metroLabel28.Text = "Batch Number:";
            this.metroLabel28.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlTotal
            // 
            this.pnlTotal.Controls.Add(this.label2);
            this.pnlTotal.Controls.Add(this.lblInputTotal);
            this.pnlTotal.Controls.Add(this.lblAPVTotalAMount);
            this.pnlTotal.Controls.Add(this.label1);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotal.Location = new System.Drawing.Point(0, 344);
            this.pnlTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(793, 23);
            this.pnlTotal.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Right;
            this.label2.Location = new System.Drawing.Point(597, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "Amount Input:";
            // 
            // lblInputTotal
            // 
            this.lblInputTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblInputTotal.Location = new System.Drawing.Point(688, 0);
            this.lblInputTotal.Name = "lblInputTotal";
            this.lblInputTotal.Size = new System.Drawing.Size(105, 23);
            this.lblInputTotal.TabIndex = 3;
            this.lblInputTotal.Text = "0";
            // 
            // lblAPVTotalAMount
            // 
            this.lblAPVTotalAMount.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblAPVTotalAMount.Location = new System.Drawing.Point(158, 0);
            this.lblAPVTotalAMount.Name = "lblAPVTotalAMount";
            this.lblAPVTotalAMount.Size = new System.Drawing.Size(131, 23);
            this.lblAPVTotalAMount.TabIndex = 1;
            this.lblAPVTotalAMount.Text = "0";
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selected APV Total Amount:";
            // 
            // BGWorker
            // 
            this.BGWorker.WorkerReportsProgress = true;
            this.BGWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_DoWork);
            this.BGWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_ProgressChanged);
            this.BGWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_RunWorkerCompleted);
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = null;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // frmSIMP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.ClientSize = new System.Drawing.Size(805, 499);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.HeaderPanel);
            this.Controls.Add(this.panel2);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSIMP";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Single APV Multiple Payment";
            this.Load += new System.EventHandler(this.frmSIMP_Load);
            this.panel2.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SIMP)).EndInit();
            this.InvoiceContMenuView.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnlTotal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Panel panel2;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblInputTotal;
        private System.Windows.Forms.Label lblAPVTotalAMount;
        private System.Windows.Forms.Label label1;
        private MetroFramework.Controls.MetroLink btnbk1;
        private System.Windows.Forms.ContextMenuStrip InvoiceContMenuView;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private System.Windows.Forms.DataGridView dgv_SIMP;
        private System.Windows.Forms.DataGridViewTextBoxColumn CheckName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn PaymentDate;
        private System.Windows.Forms.Panel panel1;
        private MetroFramework.Controls.MetroComboBox SAMP_cmbBatchNo;
        private MetroFramework.Controls.MetroLabel metroLabel28;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
    }
}