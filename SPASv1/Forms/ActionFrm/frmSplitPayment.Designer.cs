namespace SPASv1.Forms.ActionFrm
{
    partial class frmSplitPayment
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSplitPayment));
            this.SP_dgvPaymentlist = new System.Windows.Forms.DataGridView();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentDate = new DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn();
            this.InvoiceContMenuView = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.SP_cmbBatchNo = new MetroFramework.Controls.MetroComboBox();
            this.metroLabel28 = new MetroFramework.Controls.MetroLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlTotal = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.SP_lblInputTotal = new System.Windows.Forms.Label();
            this.SP_lblAPVTotalAMount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SP_lblAPVBalance = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pnlMain = new System.Windows.Forms.Panel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.SP_btnOK = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            ((System.ComponentModel.ISupportInitialize)(this.SP_dgvPaymentlist)).BeginInit();
            this.InvoiceContMenuView.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlTotal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.panel2.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // SP_dgvPaymentlist
            // 
            this.SP_dgvPaymentlist.AllowUserToDeleteRows = false;
            this.SP_dgvPaymentlist.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.SP_dgvPaymentlist.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.SP_dgvPaymentlist.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.SP_dgvPaymentlist.BackgroundColor = System.Drawing.Color.White;
            this.SP_dgvPaymentlist.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SP_dgvPaymentlist.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.SP_dgvPaymentlist.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.SP_dgvPaymentlist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.SP_dgvPaymentlist.ColumnHeadersHeight = 30;
            this.SP_dgvPaymentlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.SP_dgvPaymentlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Amount,
            this.PaymentDate});
            this.SP_dgvPaymentlist.ContextMenuStrip = this.InvoiceContMenuView;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.SP_dgvPaymentlist.DefaultCellStyle = dataGridViewCellStyle5;
            this.SP_dgvPaymentlist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SP_dgvPaymentlist.EnableHeadersVisualStyles = false;
            this.SP_dgvPaymentlist.Location = new System.Drawing.Point(0, 31);
            this.SP_dgvPaymentlist.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SP_dgvPaymentlist.MultiSelect = false;
            this.SP_dgvPaymentlist.Name = "SP_dgvPaymentlist";
            this.SP_dgvPaymentlist.RowHeadersVisible = false;
            this.SP_dgvPaymentlist.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.SP_dgvPaymentlist.Size = new System.Drawing.Size(807, 286);
            this.SP_dgvPaymentlist.TabIndex = 60050;
            this.SP_dgvPaymentlist.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.SP_dgvPaymentlist_CellEndEdit);
            this.SP_dgvPaymentlist.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.SP_dgvPaymentlist_EditingControlShowing);
            // 
            // Amount
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.Format = "n2";
            this.Amount.DefaultCellStyle = dataGridViewCellStyle3;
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
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.Format = "D";
            dataGridViewCellStyle4.NullValue = null;
            this.PaymentDate.DefaultCellStyle = dataGridViewCellStyle4;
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
            // 
            // SP_cmbBatchNo
            // 
            this.SP_cmbBatchNo.Dock = System.Windows.Forms.DockStyle.Left;
            this.SP_cmbBatchNo.DropDownHeight = 115;
            this.SP_cmbBatchNo.FormattingEnabled = true;
            this.SP_cmbBatchNo.IntegralHeight = false;
            this.SP_cmbBatchNo.ItemHeight = 23;
            this.SP_cmbBatchNo.Location = new System.Drawing.Point(110, 0);
            this.SP_cmbBatchNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SP_cmbBatchNo.Name = "SP_cmbBatchNo";
            this.SP_cmbBatchNo.Size = new System.Drawing.Size(290, 29);
            this.SP_cmbBatchNo.TabIndex = 60049;
            this.SP_cmbBatchNo.UseSelectable = true;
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
            // panel1
            // 
            this.panel1.Controls.Add(this.SP_cmbBatchNo);
            this.panel1.Controls.Add(this.metroLabel28);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(807, 31);
            this.panel1.TabIndex = 60049;
            // 
            // pnlTotal
            // 
            this.pnlTotal.Controls.Add(this.label2);
            this.pnlTotal.Controls.Add(this.SP_lblInputTotal);
            this.pnlTotal.Controls.Add(this.SP_lblAPVTotalAMount);
            this.pnlTotal.Controls.Add(this.label1);
            this.pnlTotal.Controls.Add(this.SP_lblAPVBalance);
            this.pnlTotal.Controls.Add(this.label4);
            this.pnlTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotal.Location = new System.Drawing.Point(0, 317);
            this.pnlTotal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(807, 23);
            this.pnlTotal.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Right;
            this.label2.Location = new System.Drawing.Point(598, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "Total Amount Input:";
            // 
            // SP_lblInputTotal
            // 
            this.SP_lblInputTotal.Dock = System.Windows.Forms.DockStyle.Right;
            this.SP_lblInputTotal.Location = new System.Drawing.Point(702, 0);
            this.SP_lblInputTotal.Name = "SP_lblInputTotal";
            this.SP_lblInputTotal.Size = new System.Drawing.Size(105, 23);
            this.SP_lblInputTotal.TabIndex = 3;
            this.SP_lblInputTotal.Text = "0";
            // 
            // SP_lblAPVTotalAMount
            // 
            this.SP_lblAPVTotalAMount.Dock = System.Windows.Forms.DockStyle.Left;
            this.SP_lblAPVTotalAMount.Location = new System.Drawing.Point(333, 0);
            this.SP_lblAPVTotalAMount.Name = "SP_lblAPVTotalAMount";
            this.SP_lblAPVTotalAMount.Size = new System.Drawing.Size(114, 23);
            this.SP_lblAPVTotalAMount.TabIndex = 1;
            this.SP_lblAPVTotalAMount.Text = "0";
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Location = new System.Drawing.Point(190, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selected APV Total Amount:";
            // 
            // SP_lblAPVBalance
            // 
            this.SP_lblAPVBalance.Dock = System.Windows.Forms.DockStyle.Left;
            this.SP_lblAPVBalance.Location = new System.Drawing.Point(88, 0);
            this.SP_lblAPVBalance.Name = "SP_lblAPVBalance";
            this.SP_lblAPVBalance.Size = new System.Drawing.Size(102, 23);
            this.SP_lblAPVBalance.TabIndex = 5;
            this.SP_lblAPVBalance.Text = "0";
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Left;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "Current Balance:";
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
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.SP_dgvPaymentlist);
            this.pnlMain.Controls.Add(this.panel1);
            this.pnlMain.Controls.Add(this.pnlTotal);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(6, 68);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(807, 340);
            this.pnlMain.TabIndex = 377;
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
            this.metroLabel1.Text = "&Split Payment";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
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
            this.metroPanel2.Size = new System.Drawing.Size(819, 7);
            this.metroPanel2.TabIndex = 4;
            this.metroPanel2.UseCustomBackColor = true;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 14;
            // 
            // SP_btnOK
            // 
            this.SP_btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.SP_btnOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SP_btnOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SP_btnOK.FlatAppearance.BorderSize = 0;
            this.SP_btnOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.SP_btnOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.SP_btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SP_btnOK.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SP_btnOK.ForeColor = System.Drawing.Color.Black;
            this.SP_btnOK.Location = new System.Drawing.Point(0, 0);
            this.SP_btnOK.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.SP_btnOK.Name = "SP_btnOK";
            this.SP_btnOK.Size = new System.Drawing.Size(819, 31);
            this.SP_btnOK.TabIndex = 0;
            this.SP_btnOK.Text = "OK";
            this.SP_btnOK.UseVisualStyleBackColor = false;
            this.SP_btnOK.Click += new System.EventHandler(this.SP_btnOK_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(6, 62);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(807, 6);
            this.pnlTop.TabIndex = 373;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(6, 408);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(807, 6);
            this.pnlBottom.TabIndex = 375;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(813, 62);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(6, 352);
            this.pnlRight.TabIndex = 376;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 62);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(6, 352);
            this.pnlLeft.TabIndex = 374;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.SP_btnOK);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 414);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(819, 31);
            this.panel2.TabIndex = 371;
            // 
            // btnbk1
            // 
            this.btnbk1.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(705, 7);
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
            this.HeaderPanel.Size = new System.Drawing.Size(819, 62);
            this.HeaderPanel.TabIndex = 372;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 14;
            // 
            // frmSplitPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 445);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.HeaderPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSplitPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Split Payment";
            this.Load += new System.EventHandler(this.frmSplitPayment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SP_dgvPaymentlist)).EndInit();
            this.InvoiceContMenuView.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnlTotal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView SP_dgvPaymentlist;
        private System.Windows.Forms.ContextMenuStrip InvoiceContMenuView;
        private System.Windows.Forms.ToolStripMenuItem Delete;
        private MetroFramework.Controls.MetroComboBox SP_cmbBatchNo;
        private MetroFramework.Controls.MetroLabel metroLabel28;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label SP_lblInputTotal;
        private System.Windows.Forms.Label SP_lblAPVTotalAMount;
        private System.Windows.Forms.Label label1;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Panel pnlMain;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private System.Windows.Forms.Button SP_btnOK;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel panel2;
        private MetroFramework.Controls.MetroLink btnbk1;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private System.Windows.Forms.Label SP_lblAPVBalance;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private DevComponents.DotNetBar.Controls.DataGridViewDateTimeInputColumn PaymentDate;

    }
}