namespace SPASv1.Forms.ActionFrm
{
    partial class frmPopSelection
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPopSelection));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRight_Body = new System.Windows.Forms.Panel();
            this.checkRight_All = new MaterialSkin.Controls.MaterialCheckBox();
            this.dgvRight_Details = new System.Windows.Forms.DataGridView();
            this.txtRight_Filter = new MetroFramework.Controls.MetroTextBox();
            this.pnl_Options = new System.Windows.Forms.Panel();
            this.btn_MoveLeft = new System.Windows.Forms.Button();
            this.btn_MoveLeftAll = new System.Windows.Forms.Button();
            this.btn_MoveRight = new System.Windows.Forms.Button();
            this.btn_MoveRightAll = new System.Windows.Forms.Button();
            this.pnlLeft_Body = new System.Windows.Forms.Panel();
            this.checkLeft_All = new MaterialSkin.Controls.MaterialCheckBox();
            this.dgvLeft_Details = new System.Windows.Forms.DataGridView();
            this.txtLeft_Filter = new MetroFramework.Controls.MetroTextBox();
            this.pnl_Footer = new System.Windows.Forms.Panel();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Ok = new System.Windows.Forms.Button();
            this.lbl_FormTitle = new System.Windows.Forms.Label();
            this.metroToolTip1 = new MetroFramework.Components.MetroToolTip();
            this.colL_AccountCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_AccountDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_JournalType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_JournalDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_GLColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_TerritoryAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_TerritoryCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_TerritoryDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DivisionAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DivisionTerritory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DivisionCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DivisionDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DeptAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DeptTerritory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DeptDivision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DeptCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colL_DeptDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_AccountCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_AccountDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_JournalType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_JournalDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_GLColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_TerritoryAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_TerritoryCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_TerritoryDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DivisionAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DivisionTerritory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DivisionCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DivisionDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DeptAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DeptTerritory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DeptDivision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DeptCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colR_DeptDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.pnlRight_Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRight_Details)).BeginInit();
            this.pnl_Options.SuspendLayout();
            this.pnlLeft_Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeft_Details)).BeginInit();
            this.pnl_Footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Controls.Add(this.pnl_Footer);
            this.panel1.Controls.Add(this.lbl_FormTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(701, 418);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.pnlRight_Body, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnl_Options, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlLeft_Body, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 35);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(701, 333);
            this.tableLayoutPanel1.TabIndex = 52;
            // 
            // pnlRight_Body
            // 
            this.pnlRight_Body.Controls.Add(this.checkRight_All);
            this.pnlRight_Body.Controls.Add(this.dgvRight_Details);
            this.pnlRight_Body.Controls.Add(this.txtRight_Filter);
            this.pnlRight_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight_Body.Location = new System.Drawing.Point(376, 3);
            this.pnlRight_Body.Name = "pnlRight_Body";
            this.pnlRight_Body.Size = new System.Drawing.Size(322, 327);
            this.pnlRight_Body.TabIndex = 57;
            // 
            // checkRight_All
            // 
            this.checkRight_All.Depth = 0;
            this.checkRight_All.Font = new System.Drawing.Font("Roboto", 10F);
            this.checkRight_All.Location = new System.Drawing.Point(10, 294);
            this.checkRight_All.Margin = new System.Windows.Forms.Padding(0);
            this.checkRight_All.MouseLocation = new System.Drawing.Point(-1, -1);
            this.checkRight_All.MouseState = MaterialSkin.MouseState.HOVER;
            this.checkRight_All.Name = "checkRight_All";
            this.checkRight_All.Ripple = true;
            this.checkRight_All.Size = new System.Drawing.Size(302, 30);
            this.checkRight_All.TabIndex = 55;
            this.checkRight_All.Text = "Check / Uncheck All";
            this.checkRight_All.UseVisualStyleBackColor = true;
            this.checkRight_All.CheckedChanged += new System.EventHandler(this.checkRight_All_CheckedChanged);
            // 
            // dgvRight_Details
            // 
            this.dgvRight_Details.AllowUserToAddRows = false;
            this.dgvRight_Details.AllowUserToDeleteRows = false;
            this.dgvRight_Details.AllowUserToResizeRows = false;
            this.dgvRight_Details.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRight_Details.BackgroundColor = System.Drawing.Color.White;
            this.dgvRight_Details.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvRight_Details.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRight_Details.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRight_Details.ColumnHeadersHeight = 30;
            this.dgvRight_Details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRight_Details.ColumnHeadersVisible = false;
            this.dgvRight_Details.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colR_AccountCode,
            this.colR_AccountDesc,
            this.colR_JournalType,
            this.colR_JournalDesc,
            this.colR_GLColumn,
            this.colR_TerritoryAcc,
            this.colR_TerritoryCode,
            this.colR_TerritoryDesc,
            this.colR_DivisionAcc,
            this.colR_DivisionTerritory,
            this.colR_DivisionCode,
            this.colR_DivisionDesc,
            this.colR_DeptAcc,
            this.colR_DeptTerritory,
            this.colR_DeptDivision,
            this.colR_DeptCode,
            this.colR_DeptDesc});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRight_Details.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRight_Details.EnableHeadersVisualStyles = false;
            this.dgvRight_Details.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvRight_Details.Location = new System.Drawing.Point(10, 32);
            this.dgvRight_Details.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvRight_Details.Name = "dgvRight_Details";
            this.dgvRight_Details.ReadOnly = true;
            this.dgvRight_Details.RowHeadersVisible = false;
            this.dgvRight_Details.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRight_Details.Size = new System.Drawing.Size(302, 260);
            this.dgvRight_Details.TabIndex = 53;
            this.dgvRight_Details.Tag = "COL";
            // 
            // txtRight_Filter
            // 
            // 
            // 
            // 
            this.txtRight_Filter.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.txtRight_Filter.CustomButton.Location = new System.Drawing.Point(274, 1);
            this.txtRight_Filter.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRight_Filter.CustomButton.Name = "";
            this.txtRight_Filter.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txtRight_Filter.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtRight_Filter.CustomButton.TabIndex = 1;
            this.txtRight_Filter.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtRight_Filter.CustomButton.UseSelectable = true;
            this.txtRight_Filter.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtRight_Filter.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.txtRight_Filter.Lines = new string[0];
            this.txtRight_Filter.Location = new System.Drawing.Point(10, 0);
            this.txtRight_Filter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRight_Filter.MaxLength = 32767;
            this.txtRight_Filter.Name = "txtRight_Filter";
            this.txtRight_Filter.PasswordChar = '\0';
            this.txtRight_Filter.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRight_Filter.SelectedText = "";
            this.txtRight_Filter.SelectionLength = 0;
            this.txtRight_Filter.SelectionStart = 0;
            this.txtRight_Filter.ShortcutsEnabled = true;
            this.txtRight_Filter.ShowButton = true;
            this.txtRight_Filter.Size = new System.Drawing.Size(302, 29);
            this.txtRight_Filter.Style = MetroFramework.MetroColorStyle.Orange;
            this.txtRight_Filter.TabIndex = 10;
            this.txtRight_Filter.Tag = "";
            this.txtRight_Filter.UseSelectable = true;
            this.txtRight_Filter.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtRight_Filter.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtRight_Filter.ButtonClick += new MetroFramework.Controls.MetroTextBox.ButClick(this.txtRight_Filter_ButtonClick);
            this.txtRight_Filter.TextChanged += new System.EventHandler(this.txtRight_Filter_TextChanged);
            // 
            // pnl_Options
            // 
            this.pnl_Options.Controls.Add(this.btn_MoveLeft);
            this.pnl_Options.Controls.Add(this.btn_MoveLeftAll);
            this.pnl_Options.Controls.Add(this.btn_MoveRight);
            this.pnl_Options.Controls.Add(this.btn_MoveRightAll);
            this.pnl_Options.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Options.Location = new System.Drawing.Point(331, 3);
            this.pnl_Options.Name = "pnl_Options";
            this.pnl_Options.Size = new System.Drawing.Size(39, 327);
            this.pnl_Options.TabIndex = 55;
            // 
            // btn_MoveLeft
            // 
            this.btn_MoveLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.btn_MoveLeft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MoveLeft.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_MoveLeft.FlatAppearance.BorderSize = 0;
            this.btn_MoveLeft.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveLeft.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MoveLeft.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_MoveLeft.ForeColor = System.Drawing.Color.White;
            this.btn_MoveLeft.Location = new System.Drawing.Point(2, 213);
            this.btn_MoveLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_MoveLeft.Name = "btn_MoveLeft";
            this.btn_MoveLeft.Size = new System.Drawing.Size(35, 35);
            this.btn_MoveLeft.TabIndex = 57;
            this.btn_MoveLeft.Text = "<";
            this.metroToolTip1.SetToolTip(this.btn_MoveLeft, "Move selected to left");
            this.btn_MoveLeft.UseVisualStyleBackColor = false;
            this.btn_MoveLeft.Click += new System.EventHandler(this.btn_MoveLeft_Click);
            // 
            // btn_MoveLeftAll
            // 
            this.btn_MoveLeftAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.btn_MoveLeftAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MoveLeftAll.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_MoveLeftAll.FlatAppearance.BorderSize = 0;
            this.btn_MoveLeftAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveLeftAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveLeftAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MoveLeftAll.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_MoveLeftAll.ForeColor = System.Drawing.Color.White;
            this.btn_MoveLeftAll.Location = new System.Drawing.Point(2, 168);
            this.btn_MoveLeftAll.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_MoveLeftAll.Name = "btn_MoveLeftAll";
            this.btn_MoveLeftAll.Size = new System.Drawing.Size(35, 35);
            this.btn_MoveLeftAll.TabIndex = 56;
            this.btn_MoveLeftAll.Text = "<<";
            this.metroToolTip1.SetToolTip(this.btn_MoveLeftAll, "Move all to left");
            this.btn_MoveLeftAll.UseVisualStyleBackColor = false;
            this.btn_MoveLeftAll.Click += new System.EventHandler(this.btn_MoveLeftAll_Click);
            // 
            // btn_MoveRight
            // 
            this.btn_MoveRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.btn_MoveRight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MoveRight.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_MoveRight.FlatAppearance.BorderSize = 0;
            this.btn_MoveRight.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveRight.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MoveRight.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_MoveRight.ForeColor = System.Drawing.Color.White;
            this.btn_MoveRight.Location = new System.Drawing.Point(2, 123);
            this.btn_MoveRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_MoveRight.Name = "btn_MoveRight";
            this.btn_MoveRight.Size = new System.Drawing.Size(35, 35);
            this.btn_MoveRight.TabIndex = 55;
            this.btn_MoveRight.Text = ">";
            this.metroToolTip1.SetToolTip(this.btn_MoveRight, "Move selected to right");
            this.btn_MoveRight.UseVisualStyleBackColor = false;
            this.btn_MoveRight.Click += new System.EventHandler(this.btn_MoveRight_Click);
            // 
            // btn_MoveRightAll
            // 
            this.btn_MoveRightAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.btn_MoveRightAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MoveRightAll.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_MoveRightAll.FlatAppearance.BorderSize = 0;
            this.btn_MoveRightAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveRightAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_MoveRightAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MoveRightAll.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_MoveRightAll.ForeColor = System.Drawing.Color.White;
            this.btn_MoveRightAll.Location = new System.Drawing.Point(2, 78);
            this.btn_MoveRightAll.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_MoveRightAll.Name = "btn_MoveRightAll";
            this.btn_MoveRightAll.Size = new System.Drawing.Size(35, 35);
            this.btn_MoveRightAll.TabIndex = 54;
            this.btn_MoveRightAll.Text = ">>";
            this.metroToolTip1.SetToolTip(this.btn_MoveRightAll, "Move all to right");
            this.btn_MoveRightAll.UseVisualStyleBackColor = false;
            this.btn_MoveRightAll.Click += new System.EventHandler(this.btn_MoveRightAll_Click);
            // 
            // pnlLeft_Body
            // 
            this.pnlLeft_Body.Controls.Add(this.checkLeft_All);
            this.pnlLeft_Body.Controls.Add(this.dgvLeft_Details);
            this.pnlLeft_Body.Controls.Add(this.txtLeft_Filter);
            this.pnlLeft_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft_Body.Location = new System.Drawing.Point(3, 3);
            this.pnlLeft_Body.Name = "pnlLeft_Body";
            this.pnlLeft_Body.Size = new System.Drawing.Size(322, 327);
            this.pnlLeft_Body.TabIndex = 56;
            // 
            // checkLeft_All
            // 
            this.checkLeft_All.Depth = 0;
            this.checkLeft_All.Font = new System.Drawing.Font("Roboto", 10F);
            this.checkLeft_All.Location = new System.Drawing.Point(10, 294);
            this.checkLeft_All.Margin = new System.Windows.Forms.Padding(0);
            this.checkLeft_All.MouseLocation = new System.Drawing.Point(-1, -1);
            this.checkLeft_All.MouseState = MaterialSkin.MouseState.HOVER;
            this.checkLeft_All.Name = "checkLeft_All";
            this.checkLeft_All.Ripple = true;
            this.checkLeft_All.Size = new System.Drawing.Size(302, 30);
            this.checkLeft_All.TabIndex = 54;
            this.checkLeft_All.Text = "Check / Uncheck All";
            this.checkLeft_All.UseVisualStyleBackColor = true;
            this.checkLeft_All.CheckedChanged += new System.EventHandler(this.checkLeft_All_CheckedChanged);
            // 
            // dgvLeft_Details
            // 
            this.dgvLeft_Details.AllowUserToAddRows = false;
            this.dgvLeft_Details.AllowUserToDeleteRows = false;
            this.dgvLeft_Details.AllowUserToResizeRows = false;
            this.dgvLeft_Details.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLeft_Details.BackgroundColor = System.Drawing.Color.White;
            this.dgvLeft_Details.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvLeft_Details.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLeft_Details.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLeft_Details.ColumnHeadersHeight = 30;
            this.dgvLeft_Details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLeft_Details.ColumnHeadersVisible = false;
            this.dgvLeft_Details.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colL_AccountCode,
            this.colL_AccountDesc,
            this.colL_JournalType,
            this.colL_JournalDesc,
            this.colL_GLColumn,
            this.colL_TerritoryAcc,
            this.colL_TerritoryCode,
            this.colL_TerritoryDesc,
            this.colL_DivisionAcc,
            this.colL_DivisionTerritory,
            this.colL_DivisionCode,
            this.colL_DivisionDesc,
            this.colL_DeptAcc,
            this.colL_DeptTerritory,
            this.colL_DeptDivision,
            this.colL_DeptCode,
            this.colL_DeptDesc});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLeft_Details.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvLeft_Details.EnableHeadersVisualStyles = false;
            this.dgvLeft_Details.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvLeft_Details.Location = new System.Drawing.Point(10, 32);
            this.dgvLeft_Details.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvLeft_Details.Name = "dgvLeft_Details";
            this.dgvLeft_Details.ReadOnly = true;
            this.dgvLeft_Details.RowHeadersVisible = false;
            this.dgvLeft_Details.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLeft_Details.Size = new System.Drawing.Size(302, 260);
            this.dgvLeft_Details.TabIndex = 52;
            this.dgvLeft_Details.Tag = "COL";
            // 
            // txtLeft_Filter
            // 
            // 
            // 
            // 
            this.txtLeft_Filter.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.txtLeft_Filter.CustomButton.Location = new System.Drawing.Point(274, 1);
            this.txtLeft_Filter.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtLeft_Filter.CustomButton.Name = "";
            this.txtLeft_Filter.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txtLeft_Filter.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLeft_Filter.CustomButton.TabIndex = 1;
            this.txtLeft_Filter.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLeft_Filter.CustomButton.UseSelectable = true;
            this.txtLeft_Filter.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtLeft_Filter.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.txtLeft_Filter.Lines = new string[0];
            this.txtLeft_Filter.Location = new System.Drawing.Point(10, 0);
            this.txtLeft_Filter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtLeft_Filter.MaxLength = 32767;
            this.txtLeft_Filter.Name = "txtLeft_Filter";
            this.txtLeft_Filter.PasswordChar = '\0';
            this.txtLeft_Filter.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLeft_Filter.SelectedText = "";
            this.txtLeft_Filter.SelectionLength = 0;
            this.txtLeft_Filter.SelectionStart = 0;
            this.txtLeft_Filter.ShortcutsEnabled = true;
            this.txtLeft_Filter.ShowButton = true;
            this.txtLeft_Filter.Size = new System.Drawing.Size(302, 29);
            this.txtLeft_Filter.Style = MetroFramework.MetroColorStyle.Orange;
            this.txtLeft_Filter.TabIndex = 9;
            this.txtLeft_Filter.Tag = "";
            this.txtLeft_Filter.UseSelectable = true;
            this.txtLeft_Filter.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLeft_Filter.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtLeft_Filter.ButtonClick += new MetroFramework.Controls.MetroTextBox.ButClick(this.txtLeft_Filter_ButtonClick);
            this.txtLeft_Filter.TextChanged += new System.EventHandler(this.txtLeft_Filter_TextChanged);
            // 
            // pnl_Footer
            // 
            this.pnl_Footer.Controls.Add(this.btn_Cancel);
            this.pnl_Footer.Controls.Add(this.btn_Ok);
            this.pnl_Footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Footer.Location = new System.Drawing.Point(0, 368);
            this.pnl_Footer.Name = "pnl_Footer";
            this.pnl_Footer.Size = new System.Drawing.Size(701, 50);
            this.pnl_Footer.TabIndex = 56;
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.btn_Cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cancel.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Cancel.FlatAppearance.BorderSize = 0;
            this.btn_Cancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_Cancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancel.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(350, 12);
            this.btn_Cancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(208, 29);
            this.btn_Cancel.TabIndex = 30;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_Ok
            // 
            this.btn_Ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.btn_Ok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Ok.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Ok.FlatAppearance.BorderSize = 0;
            this.btn_Ok.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_Ok.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ok.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Ok.ForeColor = System.Drawing.Color.White;
            this.btn_Ok.Location = new System.Drawing.Point(136, 12);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(208, 29);
            this.btn_Ok.TabIndex = 29;
            this.btn_Ok.Text = "OK";
            this.btn_Ok.UseVisualStyleBackColor = false;
            this.btn_Ok.Click += new System.EventHandler(this.btn_Ok_Click);
            // 
            // lbl_FormTitle
            // 
            this.lbl_FormTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_FormTitle.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_FormTitle.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_FormTitle.Location = new System.Drawing.Point(0, 0);
            this.lbl_FormTitle.Name = "lbl_FormTitle";
            this.lbl_FormTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_FormTitle.Size = new System.Drawing.Size(701, 35);
            this.lbl_FormTitle.TabIndex = 51;
            this.lbl_FormTitle.Text = "Selection Title";
            this.lbl_FormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // metroToolTip1
            // 
            this.metroToolTip1.Style = MetroFramework.MetroColorStyle.Black;
            this.metroToolTip1.StyleManager = null;
            this.metroToolTip1.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // colL_AccountCode
            // 
            this.colL_AccountCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colL_AccountCode.DataPropertyName = "AccountCode";
            this.colL_AccountCode.HeaderText = "Account Code";
            this.colL_AccountCode.Name = "colL_AccountCode";
            this.colL_AccountCode.ReadOnly = true;
            this.colL_AccountCode.Width = 5;
            // 
            // colL_AccountDesc
            // 
            this.colL_AccountDesc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colL_AccountDesc.DataPropertyName = "AccountDesc";
            this.colL_AccountDesc.FillWeight = 149.2386F;
            this.colL_AccountDesc.HeaderText = "Account Description";
            this.colL_AccountDesc.Name = "colL_AccountDesc";
            this.colL_AccountDesc.ReadOnly = true;
            // 
            // colL_JournalType
            // 
            this.colL_JournalType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colL_JournalType.DataPropertyName = "SourceType";
            this.colL_JournalType.HeaderText = "Journal Type";
            this.colL_JournalType.Name = "colL_JournalType";
            this.colL_JournalType.ReadOnly = true;
            this.colL_JournalType.Width = 5;
            // 
            // colL_JournalDesc
            // 
            this.colL_JournalDesc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colL_JournalDesc.DataPropertyName = "Description";
            this.colL_JournalDesc.HeaderText = "Journal Description";
            this.colL_JournalDesc.Name = "colL_JournalDesc";
            this.colL_JournalDesc.ReadOnly = true;
            // 
            // colL_GLColumn
            // 
            this.colL_GLColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colL_GLColumn.DataPropertyName = "GLColumn";
            this.colL_GLColumn.HeaderText = "GL Column";
            this.colL_GLColumn.Name = "colL_GLColumn";
            this.colL_GLColumn.ReadOnly = true;
            // 
            // colL_TerritoryAcc
            // 
            this.colL_TerritoryAcc.DataPropertyName = "AccountCode";
            this.colL_TerritoryAcc.HeaderText = "Territory Account";
            this.colL_TerritoryAcc.Name = "colL_TerritoryAcc";
            this.colL_TerritoryAcc.ReadOnly = true;
            this.colL_TerritoryAcc.Visible = false;
            // 
            // colL_TerritoryCode
            // 
            this.colL_TerritoryCode.DataPropertyName = "TerritoryCode";
            this.colL_TerritoryCode.HeaderText = "Territory Code";
            this.colL_TerritoryCode.Name = "colL_TerritoryCode";
            this.colL_TerritoryCode.ReadOnly = true;
            // 
            // colL_TerritoryDesc
            // 
            this.colL_TerritoryDesc.DataPropertyName = "TerritoryDesc";
            this.colL_TerritoryDesc.HeaderText = "Territory Description";
            this.colL_TerritoryDesc.Name = "colL_TerritoryDesc";
            this.colL_TerritoryDesc.ReadOnly = true;
            // 
            // colL_DivisionAcc
            // 
            this.colL_DivisionAcc.DataPropertyName = "AccountCode";
            this.colL_DivisionAcc.HeaderText = "Division Account";
            this.colL_DivisionAcc.Name = "colL_DivisionAcc";
            this.colL_DivisionAcc.ReadOnly = true;
            this.colL_DivisionAcc.Visible = false;
            // 
            // colL_DivisionTerritory
            // 
            this.colL_DivisionTerritory.DataPropertyName = "TerritoryCode";
            this.colL_DivisionTerritory.HeaderText = "Division Territory";
            this.colL_DivisionTerritory.Name = "colL_DivisionTerritory";
            this.colL_DivisionTerritory.ReadOnly = true;
            this.colL_DivisionTerritory.Visible = false;
            // 
            // colL_DivisionCode
            // 
            this.colL_DivisionCode.DataPropertyName = "DivisionCode";
            this.colL_DivisionCode.HeaderText = "Division Code";
            this.colL_DivisionCode.Name = "colL_DivisionCode";
            this.colL_DivisionCode.ReadOnly = true;
            // 
            // colL_DivisionDesc
            // 
            this.colL_DivisionDesc.DataPropertyName = "DivisionDesc";
            this.colL_DivisionDesc.HeaderText = "Division Description";
            this.colL_DivisionDesc.Name = "colL_DivisionDesc";
            this.colL_DivisionDesc.ReadOnly = true;
            // 
            // colL_DeptAcc
            // 
            this.colL_DeptAcc.DataPropertyName = "DeptAcc";
            this.colL_DeptAcc.HeaderText = "Department Account";
            this.colL_DeptAcc.Name = "colL_DeptAcc";
            this.colL_DeptAcc.ReadOnly = true;
            this.colL_DeptAcc.Visible = false;
            // 
            // colL_DeptTerritory
            // 
            this.colL_DeptTerritory.DataPropertyName = "TerritoryCode";
            this.colL_DeptTerritory.HeaderText = "Department Territory";
            this.colL_DeptTerritory.Name = "colL_DeptTerritory";
            this.colL_DeptTerritory.ReadOnly = true;
            // 
            // colL_DeptDivision
            // 
            this.colL_DeptDivision.DataPropertyName = "DivisionCode";
            this.colL_DeptDivision.HeaderText = "Department Division";
            this.colL_DeptDivision.Name = "colL_DeptDivision";
            this.colL_DeptDivision.ReadOnly = true;
            // 
            // colL_DeptCode
            // 
            this.colL_DeptCode.DataPropertyName = "DeptCode";
            this.colL_DeptCode.HeaderText = "Department Code";
            this.colL_DeptCode.Name = "colL_DeptCode";
            this.colL_DeptCode.ReadOnly = true;
            // 
            // colL_DeptDesc
            // 
            this.colL_DeptDesc.DataPropertyName = "DeptDesc";
            this.colL_DeptDesc.HeaderText = "Department Description";
            this.colL_DeptDesc.Name = "colL_DeptDesc";
            this.colL_DeptDesc.ReadOnly = true;
            // 
            // colR_AccountCode
            // 
            this.colR_AccountCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colR_AccountCode.DataPropertyName = "AccountCode";
            this.colR_AccountCode.HeaderText = "Account Code";
            this.colR_AccountCode.Name = "colR_AccountCode";
            this.colR_AccountCode.ReadOnly = true;
            this.colR_AccountCode.Width = 5;
            // 
            // colR_AccountDesc
            // 
            this.colR_AccountDesc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colR_AccountDesc.DataPropertyName = "AccountDesc";
            this.colR_AccountDesc.FillWeight = 149.2386F;
            this.colR_AccountDesc.HeaderText = "Account Description";
            this.colR_AccountDesc.Name = "colR_AccountDesc";
            this.colR_AccountDesc.ReadOnly = true;
            // 
            // colR_JournalType
            // 
            this.colR_JournalType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.colR_JournalType.DataPropertyName = "SourceType";
            this.colR_JournalType.HeaderText = "Journal Type";
            this.colR_JournalType.Name = "colR_JournalType";
            this.colR_JournalType.ReadOnly = true;
            this.colR_JournalType.Width = 5;
            // 
            // colR_JournalDesc
            // 
            this.colR_JournalDesc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colR_JournalDesc.DataPropertyName = "Description";
            this.colR_JournalDesc.HeaderText = "Journal Description";
            this.colR_JournalDesc.Name = "colR_JournalDesc";
            this.colR_JournalDesc.ReadOnly = true;
            // 
            // colR_GLColumn
            // 
            this.colR_GLColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colR_GLColumn.DataPropertyName = "GLColumn";
            this.colR_GLColumn.HeaderText = "GL Column";
            this.colR_GLColumn.Name = "colR_GLColumn";
            this.colR_GLColumn.ReadOnly = true;
            // 
            // colR_TerritoryAcc
            // 
            this.colR_TerritoryAcc.DataPropertyName = "AccountCode";
            this.colR_TerritoryAcc.HeaderText = "Territory Account";
            this.colR_TerritoryAcc.Name = "colR_TerritoryAcc";
            this.colR_TerritoryAcc.ReadOnly = true;
            this.colR_TerritoryAcc.Visible = false;
            // 
            // colR_TerritoryCode
            // 
            this.colR_TerritoryCode.DataPropertyName = "TerritoryCode";
            this.colR_TerritoryCode.HeaderText = "Territory Code";
            this.colR_TerritoryCode.Name = "colR_TerritoryCode";
            this.colR_TerritoryCode.ReadOnly = true;
            // 
            // colR_TerritoryDesc
            // 
            this.colR_TerritoryDesc.DataPropertyName = "TerritoryDesc";
            this.colR_TerritoryDesc.HeaderText = "Territory Description";
            this.colR_TerritoryDesc.Name = "colR_TerritoryDesc";
            this.colR_TerritoryDesc.ReadOnly = true;
            // 
            // colR_DivisionAcc
            // 
            this.colR_DivisionAcc.DataPropertyName = "AccountCode";
            this.colR_DivisionAcc.HeaderText = "Division Account";
            this.colR_DivisionAcc.Name = "colR_DivisionAcc";
            this.colR_DivisionAcc.ReadOnly = true;
            this.colR_DivisionAcc.Visible = false;
            // 
            // colR_DivisionTerritory
            // 
            this.colR_DivisionTerritory.DataPropertyName = "TerritoryCode";
            this.colR_DivisionTerritory.HeaderText = "Division Territory";
            this.colR_DivisionTerritory.Name = "colR_DivisionTerritory";
            this.colR_DivisionTerritory.ReadOnly = true;
            this.colR_DivisionTerritory.Visible = false;
            // 
            // colR_DivisionCode
            // 
            this.colR_DivisionCode.DataPropertyName = "DivisionCode";
            this.colR_DivisionCode.HeaderText = "Division Code";
            this.colR_DivisionCode.Name = "colR_DivisionCode";
            this.colR_DivisionCode.ReadOnly = true;
            // 
            // colR_DivisionDesc
            // 
            this.colR_DivisionDesc.DataPropertyName = "DivisionDesc";
            this.colR_DivisionDesc.HeaderText = "Division Description";
            this.colR_DivisionDesc.Name = "colR_DivisionDesc";
            this.colR_DivisionDesc.ReadOnly = true;
            // 
            // colR_DeptAcc
            // 
            this.colR_DeptAcc.DataPropertyName = "DeptAcc";
            this.colR_DeptAcc.HeaderText = "Department Account";
            this.colR_DeptAcc.Name = "colR_DeptAcc";
            this.colR_DeptAcc.ReadOnly = true;
            this.colR_DeptAcc.Visible = false;
            // 
            // colR_DeptTerritory
            // 
            this.colR_DeptTerritory.DataPropertyName = "TerritoryCode";
            this.colR_DeptTerritory.HeaderText = "Department Territory";
            this.colR_DeptTerritory.Name = "colR_DeptTerritory";
            this.colR_DeptTerritory.ReadOnly = true;
            // 
            // colR_DeptDivision
            // 
            this.colR_DeptDivision.DataPropertyName = "DivisionCode";
            this.colR_DeptDivision.HeaderText = "Department Division";
            this.colR_DeptDivision.Name = "colR_DeptDivision";
            this.colR_DeptDivision.ReadOnly = true;
            // 
            // colR_DeptCode
            // 
            this.colR_DeptCode.DataPropertyName = "DeptCode";
            this.colR_DeptCode.HeaderText = "Department Code";
            this.colR_DeptCode.Name = "colR_DeptCode";
            this.colR_DeptCode.ReadOnly = true;
            // 
            // colR_DeptDesc
            // 
            this.colR_DeptDesc.DataPropertyName = "DeptDesc";
            this.colR_DeptDesc.HeaderText = "Department Description";
            this.colR_DeptDesc.Name = "colR_DeptDesc";
            this.colR_DeptDesc.ReadOnly = true;
            // 
            // frmPopSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.ClientSize = new System.Drawing.Size(703, 420);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(703, 420);
            this.Name = "frmPopSelection";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmPopSelection_Load);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.pnlRight_Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRight_Details)).EndInit();
            this.pnl_Options.ResumeLayout(false);
            this.pnlLeft_Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeft_Details)).EndInit();
            this.pnl_Footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_FormTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel pnl_Options;
        private System.Windows.Forms.Button btn_MoveLeft;
        private System.Windows.Forms.Button btn_MoveLeftAll;
        private System.Windows.Forms.Button btn_MoveRight;
        private System.Windows.Forms.Button btn_MoveRightAll;
        private System.Windows.Forms.Panel pnl_Footer;
        private System.Windows.Forms.Panel pnlRight_Body;
        private System.Windows.Forms.Panel pnlLeft_Body;
        private MetroFramework.Controls.MetroTextBox txtRight_Filter;
        private MetroFramework.Controls.MetroTextBox txtLeft_Filter;
        private System.Windows.Forms.DataGridView dgvRight_Details;
        private System.Windows.Forms.DataGridView dgvLeft_Details;
        private MaterialSkin.Controls.MaterialCheckBox checkRight_All;
        private MaterialSkin.Controls.MaterialCheckBox checkLeft_All;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_Ok;
        private MetroFramework.Components.MetroToolTip metroToolTip1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_AccountCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_AccountDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_JournalType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_JournalDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_GLColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_TerritoryAcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_TerritoryCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_TerritoryDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DivisionAcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DivisionTerritory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DivisionCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DivisionDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DeptAcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DeptTerritory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DeptDivision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DeptCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colR_DeptDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_AccountCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_AccountDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_JournalType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_JournalDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_GLColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_TerritoryAcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_TerritoryCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_TerritoryDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DivisionAcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DivisionTerritory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DivisionCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DivisionDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DeptAcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DeptTerritory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DeptDivision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DeptCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colL_DeptDesc;
    }
}