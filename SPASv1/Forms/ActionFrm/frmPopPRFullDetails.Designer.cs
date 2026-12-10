namespace SPASv1.Forms.ActionFrm
{
    partial class frmPopPRFullDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPopPRFullDetails));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.btnbk1 = new MetroFramework.Controls.MetroLink();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.pnlAPVDetails = new System.Windows.Forms.Panel();
            this.dgv_APVList = new System.Windows.Forms.DataGridView();
            this.pnlAPVTop = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlPaymentDetails = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlAuthDetails = new System.Windows.Forms.Panel();
            this.PR_txtPRAuthBy = new MetroFramework.Controls.MetroTextBox();
            this.PR_txtAuthDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel10 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.PR_txtPRAmount = new MetroFramework.Controls.MetroTextBox();
            this.PR_txtPRRequestBy = new MetroFramework.Controls.MetroTextBox();
            this.PR_txtPRDate = new MetroFramework.Controls.MetroDateTime();
            this.PR_txtPRNo = new MetroFramework.Controls.MetroTextBox();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.Col_APVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_APVDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_APVAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_APVStat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_APVCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_APVCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_PaymentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_PaymentDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Checkname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.HeaderPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
            this.pnlAPVDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_APVList)).BeginInit();
            this.pnlAPVTop.SuspendLayout();
            this.pnlPaymentDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlAuthDetails.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(6, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(839, 6);
            this.pnlTop.TabIndex = 378;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(6, 647);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(839, 6);
            this.pnlBottom.TabIndex = 380;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = null;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(845, 0);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(6, 653);
            this.pnlRight.TabIndex = 381;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(6, 653);
            this.pnlLeft.TabIndex = 379;
            // 
            // BGWorker
            // 
            this.BGWorker.WorkerReportsProgress = true;
            this.BGWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_DoWork);
            this.BGWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_ProgressChanged);
            this.BGWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_RunWorkerCompleted);
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Controls.Add(this.btnbk1);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 14;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(851, 55);
            this.HeaderPanel.TabIndex = 372;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 14;
            // 
            // metroLabel1
            // 
            this.metroLabel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.metroLabel1.Location = new System.Drawing.Point(0, 0);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(296, 55);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "Payment Request Full Information";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // btnbk1
            // 
            this.btnbk1.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnbk1.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk1.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk1.Image = ((System.Drawing.Image)(resources.GetObject("btnbk1.Image")));
            this.btnbk1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk1.ImageSize = 40;
            this.btnbk1.Location = new System.Drawing.Point(737, 0);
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
            // MainPanel
            // 
            this.MainPanel.Controls.Add(this.pnlAPVDetails);
            this.MainPanel.Controls.Add(this.pnlPaymentDetails);
            this.MainPanel.Controls.Add(this.pnlAuthDetails);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 55);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(851, 598);
            this.MainPanel.TabIndex = 373;
            // 
            // pnlAPVDetails
            // 
            this.pnlAPVDetails.Controls.Add(this.dgv_APVList);
            this.pnlAPVDetails.Controls.Add(this.pnlAPVTop);
            this.pnlAPVDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAPVDetails.Location = new System.Drawing.Point(0, 169);
            this.pnlAPVDetails.Name = "pnlAPVDetails";
            this.pnlAPVDetails.Size = new System.Drawing.Size(851, 229);
            this.pnlAPVDetails.TabIndex = 926;
            // 
            // dgv_APVList
            // 
            this.dgv_APVList.AllowUserToAddRows = false;
            this.dgv_APVList.AllowUserToDeleteRows = false;
            this.dgv_APVList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_APVList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_APVList.BackgroundColor = System.Drawing.Color.White;
            this.dgv_APVList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_APVList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_APVList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_APVList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_APVList.ColumnHeadersHeight = 30;
            this.dgv_APVList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_APVList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_APVNo,
            this.Col_APVDate,
            this.Col_APVAmount,
            this.Col_APVStat,
            this.Col_APVCreatedBy,
            this.Col_APVCreatedOn});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_APVList.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_APVList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_APVList.EnableHeadersVisualStyles = false;
            this.dgv_APVList.Location = new System.Drawing.Point(0, 29);
            this.dgv_APVList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_APVList.Name = "dgv_APVList";
            this.dgv_APVList.ReadOnly = true;
            this.dgv_APVList.RowHeadersVisible = false;
            this.dgv_APVList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_APVList.Size = new System.Drawing.Size(851, 200);
            this.dgv_APVList.TabIndex = 944;
            // 
            // pnlAPVTop
            // 
            this.pnlAPVTop.Controls.Add(this.label2);
            this.pnlAPVTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAPVTop.Location = new System.Drawing.Point(0, 0);
            this.pnlAPVTop.Name = "pnlAPVTop";
            this.pnlAPVTop.Size = new System.Drawing.Size(851, 29);
            this.pnlAPVTop.TabIndex = 942;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Left;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.OrangeRed;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(140, 29);
            this.label2.TabIndex = 941;
            this.label2.Text = "APV Details";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPaymentDetails
            // 
            this.pnlPaymentDetails.Controls.Add(this.dataGridView1);
            this.pnlPaymentDetails.Controls.Add(this.panel1);
            this.pnlPaymentDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaymentDetails.Location = new System.Drawing.Point(0, 398);
            this.pnlPaymentDetails.Name = "pnlPaymentDetails";
            this.pnlPaymentDetails.Size = new System.Drawing.Size(851, 200);
            this.pnlPaymentDetails.TabIndex = 928;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView1.ColumnHeadersHeight = 30;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_PaymentNo,
            this.Col_PaymentDate,
            this.Col_Amount,
            this.Col_Status,
            this.Col_Checkname});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(0, 29);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(851, 171);
            this.dataGridView1.TabIndex = 945;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(851, 29);
            this.panel1.TabIndex = 943;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.OrangeRed;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(140, 29);
            this.label1.TabIndex = 942;
            this.label1.Text = "Payment Details";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlAuthDetails
            // 
            this.pnlAuthDetails.Controls.Add(this.PR_txtPRAuthBy);
            this.pnlAuthDetails.Controls.Add(this.PR_txtAuthDate);
            this.pnlAuthDetails.Controls.Add(this.metroLabel10);
            this.pnlAuthDetails.Controls.Add(this.metroLabel6);
            this.pnlAuthDetails.Controls.Add(this.metroLabel2);
            this.pnlAuthDetails.Controls.Add(this.metroLabel3);
            this.pnlAuthDetails.Controls.Add(this.metroLabel4);
            this.pnlAuthDetails.Controls.Add(this.metroLabel5);
            this.pnlAuthDetails.Controls.Add(this.label3);
            this.pnlAuthDetails.Controls.Add(this.PR_txtPRAmount);
            this.pnlAuthDetails.Controls.Add(this.PR_txtPRRequestBy);
            this.pnlAuthDetails.Controls.Add(this.PR_txtPRDate);
            this.pnlAuthDetails.Controls.Add(this.PR_txtPRNo);
            this.pnlAuthDetails.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAuthDetails.Location = new System.Drawing.Point(0, 0);
            this.pnlAuthDetails.Name = "pnlAuthDetails";
            this.pnlAuthDetails.Size = new System.Drawing.Size(851, 169);
            this.pnlAuthDetails.TabIndex = 923;
            // 
            // PR_txtPRAuthBy
            // 
            this.PR_txtPRAuthBy.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.PR_txtPRAuthBy.CustomButton.Image = null;
            this.PR_txtPRAuthBy.CustomButton.Location = new System.Drawing.Point(212, 2);
            this.PR_txtPRAuthBy.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRAuthBy.CustomButton.Name = "";
            this.PR_txtPRAuthBy.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.PR_txtPRAuthBy.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.PR_txtPRAuthBy.CustomButton.TabIndex = 1;
            this.PR_txtPRAuthBy.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.PR_txtPRAuthBy.CustomButton.UseSelectable = true;
            this.PR_txtPRAuthBy.CustomButton.Visible = false;
            this.PR_txtPRAuthBy.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.PR_txtPRAuthBy.Lines = new string[0];
            this.PR_txtPRAuthBy.Location = new System.Drawing.Point(587, 42);
            this.PR_txtPRAuthBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRAuthBy.MaxLength = 32767;
            this.PR_txtPRAuthBy.Name = "PR_txtPRAuthBy";
            this.PR_txtPRAuthBy.PasswordChar = '\0';
            this.PR_txtPRAuthBy.ReadOnly = true;
            this.PR_txtPRAuthBy.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.PR_txtPRAuthBy.SelectedText = "";
            this.PR_txtPRAuthBy.SelectionLength = 0;
            this.PR_txtPRAuthBy.SelectionStart = 0;
            this.PR_txtPRAuthBy.ShortcutsEnabled = true;
            this.PR_txtPRAuthBy.Size = new System.Drawing.Size(238, 28);
            this.PR_txtPRAuthBy.TabIndex = 920;
            this.PR_txtPRAuthBy.UseCustomBackColor = true;
            this.PR_txtPRAuthBy.UseSelectable = true;
            this.PR_txtPRAuthBy.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.PR_txtPRAuthBy.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // PR_txtAuthDate
            // 
            this.PR_txtAuthDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.PR_txtAuthDate.Enabled = false;
            this.PR_txtAuthDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.PR_txtAuthDate.Location = new System.Drawing.Point(587, 68);
            this.PR_txtAuthDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtAuthDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.PR_txtAuthDate.Name = "PR_txtAuthDate";
            this.PR_txtAuthDate.Size = new System.Drawing.Size(238, 29);
            this.PR_txtAuthDate.TabIndex = 923;
            this.PR_txtAuthDate.UseCustomBackColor = true;
            // 
            // metroLabel10
            // 
            this.metroLabel10.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel10.Location = new System.Drawing.Point(474, 42);
            this.metroLabel10.Name = "metroLabel10";
            this.metroLabel10.Size = new System.Drawing.Size(114, 28);
            this.metroLabel10.TabIndex = 919;
            this.metroLabel10.Text = "Authorized By:";
            this.metroLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel10.UseCustomBackColor = true;
            this.metroLabel10.UseCustomForeColor = true;
            // 
            // metroLabel6
            // 
            this.metroLabel6.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel6.Location = new System.Drawing.Point(474, 69);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(114, 28);
            this.metroLabel6.TabIndex = 909;
            this.metroLabel6.Text = "Authorized Date:";
            this.metroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel6.UseCustomBackColor = true;
            this.metroLabel6.UseCustomForeColor = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(13, 42);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(166, 28);
            this.metroLabel2.TabIndex = 901;
            this.metroLabel2.Text = "Payment Request No.:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel3.Location = new System.Drawing.Point(13, 69);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(166, 28);
            this.metroLabel3.TabIndex = 904;
            this.metroLabel3.Text = "Payment Request Date:";
            this.metroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            // 
            // metroLabel4
            // 
            this.metroLabel4.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel4.Location = new System.Drawing.Point(13, 96);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(166, 28);
            this.metroLabel4.TabIndex = 905;
            this.metroLabel4.Text = "Payment Request Amount:";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            // 
            // metroLabel5
            // 
            this.metroLabel5.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel5.Location = new System.Drawing.Point(13, 123);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(166, 28);
            this.metroLabel5.TabIndex = 907;
            this.metroLabel5.Text = "Requested By:";
            this.metroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel5.UseCustomBackColor = true;
            this.metroLabel5.UseCustomForeColor = true;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.OrangeRed;
            this.label3.Location = new System.Drawing.Point(10, 5);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(140, 30);
            this.label3.TabIndex = 922;
            this.label3.Text = "Authorization Details";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PR_txtPRAmount
            // 
            this.PR_txtPRAmount.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.PR_txtPRAmount.CustomButton.Image = null;
            this.PR_txtPRAmount.CustomButton.Location = new System.Drawing.Point(241, 2);
            this.PR_txtPRAmount.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRAmount.CustomButton.Name = "";
            this.PR_txtPRAmount.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.PR_txtPRAmount.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.PR_txtPRAmount.CustomButton.TabIndex = 1;
            this.PR_txtPRAmount.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.PR_txtPRAmount.CustomButton.UseSelectable = true;
            this.PR_txtPRAmount.CustomButton.Visible = false;
            this.PR_txtPRAmount.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.PR_txtPRAmount.Lines = new string[0];
            this.PR_txtPRAmount.Location = new System.Drawing.Point(178, 96);
            this.PR_txtPRAmount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRAmount.MaxLength = 32767;
            this.PR_txtPRAmount.Name = "PR_txtPRAmount";
            this.PR_txtPRAmount.PasswordChar = '\0';
            this.PR_txtPRAmount.ReadOnly = true;
            this.PR_txtPRAmount.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.PR_txtPRAmount.SelectedText = "";
            this.PR_txtPRAmount.SelectionLength = 0;
            this.PR_txtPRAmount.SelectionStart = 0;
            this.PR_txtPRAmount.ShortcutsEnabled = true;
            this.PR_txtPRAmount.Size = new System.Drawing.Size(267, 28);
            this.PR_txtPRAmount.TabIndex = 906;
            this.PR_txtPRAmount.UseCustomBackColor = true;
            this.PR_txtPRAmount.UseSelectable = true;
            this.PR_txtPRAmount.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.PR_txtPRAmount.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // PR_txtPRRequestBy
            // 
            this.PR_txtPRRequestBy.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.PR_txtPRRequestBy.CustomButton.Image = null;
            this.PR_txtPRRequestBy.CustomButton.Location = new System.Drawing.Point(241, 2);
            this.PR_txtPRRequestBy.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRRequestBy.CustomButton.Name = "";
            this.PR_txtPRRequestBy.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.PR_txtPRRequestBy.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.PR_txtPRRequestBy.CustomButton.TabIndex = 1;
            this.PR_txtPRRequestBy.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.PR_txtPRRequestBy.CustomButton.UseSelectable = true;
            this.PR_txtPRRequestBy.CustomButton.Visible = false;
            this.PR_txtPRRequestBy.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.PR_txtPRRequestBy.Lines = new string[0];
            this.PR_txtPRRequestBy.Location = new System.Drawing.Point(178, 123);
            this.PR_txtPRRequestBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRRequestBy.MaxLength = 32767;
            this.PR_txtPRRequestBy.Name = "PR_txtPRRequestBy";
            this.PR_txtPRRequestBy.PasswordChar = '\0';
            this.PR_txtPRRequestBy.ReadOnly = true;
            this.PR_txtPRRequestBy.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.PR_txtPRRequestBy.SelectedText = "";
            this.PR_txtPRRequestBy.SelectionLength = 0;
            this.PR_txtPRRequestBy.SelectionStart = 0;
            this.PR_txtPRRequestBy.ShortcutsEnabled = true;
            this.PR_txtPRRequestBy.Size = new System.Drawing.Size(267, 28);
            this.PR_txtPRRequestBy.TabIndex = 908;
            this.PR_txtPRRequestBy.UseCustomBackColor = true;
            this.PR_txtPRRequestBy.UseSelectable = true;
            this.PR_txtPRRequestBy.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.PR_txtPRRequestBy.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // PR_txtPRDate
            // 
            this.PR_txtPRDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.PR_txtPRDate.Enabled = false;
            this.PR_txtPRDate.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.PR_txtPRDate.Location = new System.Drawing.Point(178, 68);
            this.PR_txtPRDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.PR_txtPRDate.Name = "PR_txtPRDate";
            this.PR_txtPRDate.Size = new System.Drawing.Size(267, 29);
            this.PR_txtPRDate.TabIndex = 903;
            this.PR_txtPRDate.UseCustomBackColor = true;
            // 
            // PR_txtPRNo
            // 
            this.PR_txtPRNo.BackColor = System.Drawing.SystemColors.ControlLightLight;
            // 
            // 
            // 
            this.PR_txtPRNo.CustomButton.Image = null;
            this.PR_txtPRNo.CustomButton.Location = new System.Drawing.Point(241, 2);
            this.PR_txtPRNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRNo.CustomButton.Name = "";
            this.PR_txtPRNo.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.PR_txtPRNo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.PR_txtPRNo.CustomButton.TabIndex = 1;
            this.PR_txtPRNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.PR_txtPRNo.CustomButton.UseSelectable = true;
            this.PR_txtPRNo.CustomButton.Visible = false;
            this.PR_txtPRNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.PR_txtPRNo.Lines = new string[0];
            this.PR_txtPRNo.Location = new System.Drawing.Point(178, 42);
            this.PR_txtPRNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PR_txtPRNo.MaxLength = 32767;
            this.PR_txtPRNo.Name = "PR_txtPRNo";
            this.PR_txtPRNo.PasswordChar = '\0';
            this.PR_txtPRNo.ReadOnly = true;
            this.PR_txtPRNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.PR_txtPRNo.SelectedText = "";
            this.PR_txtPRNo.SelectionLength = 0;
            this.PR_txtPRNo.SelectionStart = 0;
            this.PR_txtPRNo.ShortcutsEnabled = true;
            this.PR_txtPRNo.Size = new System.Drawing.Size(267, 28);
            this.PR_txtPRNo.TabIndex = 902;
            this.PR_txtPRNo.UseCustomBackColor = true;
            this.PR_txtPRNo.UseSelectable = true;
            this.PR_txtPRNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.PR_txtPRNo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.MainPanel);
            this.pnlMain.Controls.Add(this.HeaderPanel);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(851, 653);
            this.pnlMain.TabIndex = 382;
            // 
            // Col_APVNo
            // 
            this.Col_APVNo.FillWeight = 304.5685F;
            this.Col_APVNo.HeaderText = "APV No";
            this.Col_APVNo.MinimumWidth = 80;
            this.Col_APVNo.Name = "Col_APVNo";
            this.Col_APVNo.ReadOnly = true;
            this.Col_APVNo.Width = 80;
            // 
            // Col_APVDate
            // 
            this.Col_APVDate.FillWeight = 59.08629F;
            this.Col_APVDate.HeaderText = "APV Date";
            this.Col_APVDate.MinimumWidth = 90;
            this.Col_APVDate.Name = "Col_APVDate";
            this.Col_APVDate.ReadOnly = true;
            this.Col_APVDate.Width = 90;
            // 
            // Col_APVAmount
            // 
            this.Col_APVAmount.FillWeight = 59.08629F;
            this.Col_APVAmount.HeaderText = "APV Amount";
            this.Col_APVAmount.MinimumWidth = 100;
            this.Col_APVAmount.Name = "Col_APVAmount";
            this.Col_APVAmount.ReadOnly = true;
            // 
            // Col_APVStat
            // 
            this.Col_APVStat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_APVStat.FillWeight = 59.08629F;
            this.Col_APVStat.HeaderText = "APV Status";
            this.Col_APVStat.MinimumWidth = 200;
            this.Col_APVStat.Name = "Col_APVStat";
            this.Col_APVStat.ReadOnly = true;
            // 
            // Col_APVCreatedBy
            // 
            this.Col_APVCreatedBy.FillWeight = 59.08629F;
            this.Col_APVCreatedBy.HeaderText = "APV Created by";
            this.Col_APVCreatedBy.MinimumWidth = 150;
            this.Col_APVCreatedBy.Name = "Col_APVCreatedBy";
            this.Col_APVCreatedBy.ReadOnly = true;
            this.Col_APVCreatedBy.Width = 150;
            // 
            // Col_APVCreatedOn
            // 
            this.Col_APVCreatedOn.FillWeight = 59.08629F;
            this.Col_APVCreatedOn.HeaderText = "APV Created on";
            this.Col_APVCreatedOn.MinimumWidth = 150;
            this.Col_APVCreatedOn.Name = "Col_APVCreatedOn";
            this.Col_APVCreatedOn.ReadOnly = true;
            this.Col_APVCreatedOn.Width = 215;
            // 
            // Col_PaymentNo
            // 
            this.Col_PaymentNo.FillWeight = 304.5685F;
            this.Col_PaymentNo.HeaderText = "Payment No";
            this.Col_PaymentNo.MinimumWidth = 100;
            this.Col_PaymentNo.Name = "Col_PaymentNo";
            this.Col_PaymentNo.ReadOnly = true;
            // 
            // Col_PaymentDate
            // 
            this.Col_PaymentDate.FillWeight = 59.08629F;
            this.Col_PaymentDate.HeaderText = "Payment Date";
            this.Col_PaymentDate.MinimumWidth = 150;
            this.Col_PaymentDate.Name = "Col_PaymentDate";
            this.Col_PaymentDate.ReadOnly = true;
            this.Col_PaymentDate.Width = 150;
            // 
            // Col_Amount
            // 
            this.Col_Amount.FillWeight = 59.08629F;
            this.Col_Amount.HeaderText = "Payment Amount";
            this.Col_Amount.MinimumWidth = 150;
            this.Col_Amount.Name = "Col_Amount";
            this.Col_Amount.ReadOnly = true;
            this.Col_Amount.Width = 150;
            // 
            // Col_Status
            // 
            this.Col_Status.FillWeight = 59.08629F;
            this.Col_Status.HeaderText = "Payment Status";
            this.Col_Status.MinimumWidth = 200;
            this.Col_Status.Name = "Col_Status";
            this.Col_Status.ReadOnly = true;
            this.Col_Status.Width = 200;
            // 
            // Col_Checkname
            // 
            this.Col_Checkname.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_Checkname.FillWeight = 59.08629F;
            this.Col_Checkname.HeaderText = "Checkname";
            this.Col_Checkname.MinimumWidth = 250;
            this.Col_Checkname.Name = "Col_Checkname";
            this.Col_Checkname.ReadOnly = true;
            // 
            // frmPopPRFullDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(851, 653);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmPopPRFullDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment Request Full Details";
            this.Load += new System.EventHandler(this.frmPopPRFullDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.HeaderPanel.ResumeLayout(false);
            this.MainPanel.ResumeLayout(false);
            this.pnlAPVDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_APVList)).EndInit();
            this.pnlAPVTop.ResumeLayout(false);
            this.pnlPaymentDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.pnlAuthDetails.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBottom;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlLeft;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroLink btnbk1;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlAuthDetails;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private System.Windows.Forms.Label label3;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroTextBox PR_txtPRAuthBy;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private MetroFramework.Controls.MetroLabel metroLabel10;
        private MetroFramework.Controls.MetroTextBox PR_txtPRAmount;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private MetroFramework.Controls.MetroTextBox PR_txtPRRequestBy;
        private MetroFramework.Controls.MetroDateTime PR_txtPRDate;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private MetroFramework.Controls.MetroTextBox PR_txtPRNo;
        private System.Windows.Forms.Panel pnlAPVDetails;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlPaymentDetails;
        private MetroFramework.Controls.MetroDateTime PR_txtAuthDate;
        private System.Windows.Forms.Panel pnlAPVTop;
        private System.Windows.Forms.DataGridView dgv_APVList;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_APVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_APVDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_APVAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_APVStat;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_APVCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_APVCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_PaymentNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_PaymentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Checkname;
    }
}