namespace SPASv1.Forms.ActionFrm
{
    partial class frmISBranch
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmISBranch));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlBranchSelection = new System.Windows.Forms.Panel();
            this.dgvBranchList = new System.Windows.Forms.DataGridView();
            this.lblseparator = new System.Windows.Forms.Label();
            this.dgvDivTer = new System.Windows.Forms.DataGridView();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.metroLabel31 = new MetroFramework.Controls.MetroLabel();
            this.cmbSearchBy = new MetroFramework.Controls.MetroComboBox();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.btnSearchBranch = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlBranchSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBranchList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivTer)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlTop.Controls.Add(this.panel1);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(819, 444);
            this.pnlTop.TabIndex = 379;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pnlBranchSelection);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.HeaderPanel);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(813, 437);
            this.panel1.TabIndex = 0;
            // 
            // pnlBranchSelection
            // 
            this.pnlBranchSelection.Controls.Add(this.dgvBranchList);
            this.pnlBranchSelection.Controls.Add(this.lblseparator);
            this.pnlBranchSelection.Controls.Add(this.dgvDivTer);
            this.pnlBranchSelection.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBranchSelection.Location = new System.Drawing.Point(0, 88);
            this.pnlBranchSelection.Name = "pnlBranchSelection";
            this.pnlBranchSelection.Size = new System.Drawing.Size(813, 309);
            this.pnlBranchSelection.TabIndex = 388;
            // 
            // dgvBranchList
            // 
            this.dgvBranchList.AllowUserToAddRows = false;
            this.dgvBranchList.AllowUserToDeleteRows = false;
            this.dgvBranchList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgvBranchList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBranchList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBranchList.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvBranchList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBranchList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvBranchList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBranchList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBranchList.ColumnHeadersHeight = 30;
            this.dgvBranchList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBranchList.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBranchList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBranchList.EnableHeadersVisualStyles = false;
            this.dgvBranchList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dgvBranchList.Location = new System.Drawing.Point(299, 0);
            this.dgvBranchList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvBranchList.MultiSelect = false;
            this.dgvBranchList.Name = "dgvBranchList";
            this.dgvBranchList.ReadOnly = true;
            this.dgvBranchList.RowHeadersVisible = false;
            this.dgvBranchList.RowTemplate.Height = 25;
            this.dgvBranchList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBranchList.ShowEditingIcon = false;
            this.dgvBranchList.Size = new System.Drawing.Size(514, 309);
            this.dgvBranchList.TabIndex = 388;
            this.dgvBranchList.Tag = "";
            this.dgvBranchList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBranchList_CellContentClick);
            this.dgvBranchList.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvBranchList_RowsAdded);
            // 
            // lblseparator
            // 
            this.lblseparator.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblseparator.Location = new System.Drawing.Point(289, 0);
            this.lblseparator.Name = "lblseparator";
            this.lblseparator.Size = new System.Drawing.Size(10, 309);
            this.lblseparator.TabIndex = 387;
            // 
            // dgvDivTer
            // 
            this.dgvDivTer.AllowUserToAddRows = false;
            this.dgvDivTer.AllowUserToDeleteRows = false;
            this.dgvDivTer.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgvDivTer.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDivTer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDivTer.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvDivTer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDivTer.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvDivTer.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDivTer.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvDivTer.ColumnHeadersHeight = 30;
            this.dgvDivTer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDivTer.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDivTer.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvDivTer.EnableHeadersVisualStyles = false;
            this.dgvDivTer.Location = new System.Drawing.Point(0, 0);
            this.dgvDivTer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvDivTer.Name = "dgvDivTer";
            this.dgvDivTer.ReadOnly = true;
            this.dgvDivTer.RowHeadersVisible = false;
            this.dgvDivTer.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDivTer.Size = new System.Drawing.Size(289, 309);
            this.dgvDivTer.TabIndex = 386;
            this.dgvDivTer.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDivTer_CellContentClick);
            this.dgvDivTer.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvDivTer_RowsAdded);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btnCancel);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.btnOk);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 400);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(813, 37);
            this.panel4.TabIndex = 386;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(182)))), ((int)(((byte)(198)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(403, 0);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(203, 37);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Right;
            this.label2.Location = new System.Drawing.Point(606, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(207, 37);
            this.label2.TabIndex = 3;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.DarkOrange;
            this.btnOk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOk.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btnOk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(203, 0);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(205, 37);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 37);
            this.label1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnSearchBranch);
            this.panel2.Controls.Add(this.metroLabel31);
            this.panel2.Controls.Add(this.cmbSearchBy);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(813, 33);
            this.panel2.TabIndex = 383;
            // 
            // metroLabel31
            // 
            this.metroLabel31.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel31.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel31.Location = new System.Drawing.Point(170, 4);
            this.metroLabel31.Name = "metroLabel31";
            this.metroLabel31.Size = new System.Drawing.Size(163, 29);
            this.metroLabel31.TabIndex = 381;
            this.metroLabel31.Text = "Select By:";
            this.metroLabel31.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel31.UseCustomBackColor = true;
            this.metroLabel31.UseCustomForeColor = true;
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.FontWeight = MetroFramework.MetroComboBoxWeight.Light;
            this.cmbSearchBy.FormattingEnabled = true;
            this.cmbSearchBy.IntegralHeight = false;
            this.cmbSearchBy.ItemHeight = 23;
            this.cmbSearchBy.Items.AddRange(new object[] {
            "Branch",
            "Division",
            "Territory"});
            this.cmbSearchBy.Location = new System.Drawing.Point(331, 4);
            this.cmbSearchBy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(263, 29);
            this.cmbSearchBy.TabIndex = 382;
            this.cmbSearchBy.UseSelectable = true;
            this.cmbSearchBy.TextChanged += new System.EventHandler(this.cmbSearchBy_TextChanged);
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 14;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(813, 55);
            this.HeaderPanel.TabIndex = 380;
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
            this.metroLabel1.Size = new System.Drawing.Size(345, 55);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "Select Branch - Branch Income Statement";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // BGWorker
            // 
            this.BGWorker.WorkerReportsProgress = true;
            this.BGWorker.WorkerSupportsCancellation = true;
            this.BGWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BGWorker_DoWork);
            this.BGWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BGWorker_ProgressChanged);
            this.BGWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BGWorker_RunWorkerCompleted);
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // btnSearchBranch
            // 
            this.btnSearchBranch.FlatAppearance.BorderSize = 0;
            this.btnSearchBranch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnSearchBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchBranch.Image = ((System.Drawing.Image)(resources.GetObject("btnSearchBranch.Image")));
            this.btnSearchBranch.Location = new System.Drawing.Point(608, 1);
            this.btnSearchBranch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSearchBranch.Name = "btnSearchBranch";
            this.btnSearchBranch.Size = new System.Drawing.Size(42, 30);
            this.btnSearchBranch.TabIndex = 60057;
            this.btnSearchBranch.UseVisualStyleBackColor = true;
            this.btnSearchBranch.Click += new System.EventHandler(this.btnSearchBranch_Click);
            // 
            // frmISBranch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(819, 444);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmISBranch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IS - Branch";
            this.Load += new System.EventHandler(this.frmISBranch_Load);
            this.pnlTop.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnlBranchSelection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBranchList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDivTer)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroLabel metroLabel31;
        private MetroFramework.Controls.MetroComboBox cmbSearchBy;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlBranchSelection;
        private System.Windows.Forms.DataGridView dgvDivTer;
        private System.Windows.Forms.Label lblseparator;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Button btnSearchBranch;
        private System.Windows.Forms.DataGridView dgvBranchList;
    }
}