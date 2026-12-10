namespace SPASv1.Forms.ActionFrm
{
    partial class frmPopPrepayment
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPopPrepayment));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.PopPrep_lblHdr = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.PopPrep_btn_Cancel = new System.Windows.Forms.Button();
            this.PopPrep_btn_Ok = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.PopPrep_dgvAccountDetails = new System.Windows.Forms.DataGridView();
            this.PopPrep_txtAccount = new MetroFramework.Controls.MetroTextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.PopPrep_dgvBranchDetails = new System.Windows.Forms.DataGridView();
            this.PopPrep_txtBranch = new MetroFramework.Controls.MetroTextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PopPrep_dgvAccountDetails)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PopPrep_dgvBranchDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // PopPrep_lblHdr
            // 
            this.PopPrep_lblHdr.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.PopPrep_lblHdr.Dock = System.Windows.Forms.DockStyle.Top;
            this.PopPrep_lblHdr.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.PopPrep_lblHdr.ForeColor = System.Drawing.Color.OrangeRed;
            this.PopPrep_lblHdr.Location = new System.Drawing.Point(1, 1);
            this.PopPrep_lblHdr.Name = "PopPrep_lblHdr";
            this.PopPrep_lblHdr.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.PopPrep_lblHdr.Size = new System.Drawing.Size(640, 38);
            this.PopPrep_lblHdr.TabIndex = 320;
            this.PopPrep_lblHdr.Text = "Prepayment Branch And Account Selection";
            this.PopPrep_lblHdr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel1.Controls.Add(this.PopPrep_btn_Cancel);
            this.panel1.Controls.Add(this.PopPrep_btn_Ok);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(1, 338);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(640, 45);
            this.panel1.TabIndex = 321;
            // 
            // PopPrep_btn_Cancel
            // 
            this.PopPrep_btn_Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.PopPrep_btn_Cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PopPrep_btn_Cancel.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.PopPrep_btn_Cancel.FlatAppearance.BorderSize = 0;
            this.PopPrep_btn_Cancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.PopPrep_btn_Cancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.PopPrep_btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PopPrep_btn_Cancel.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PopPrep_btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.PopPrep_btn_Cancel.Location = new System.Drawing.Point(323, 9);
            this.PopPrep_btn_Cancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_btn_Cancel.Name = "PopPrep_btn_Cancel";
            this.PopPrep_btn_Cancel.Size = new System.Drawing.Size(208, 29);
            this.PopPrep_btn_Cancel.TabIndex = 32;
            this.PopPrep_btn_Cancel.Text = "Cancel";
            this.PopPrep_btn_Cancel.UseVisualStyleBackColor = false;
            this.PopPrep_btn_Cancel.Click += new System.EventHandler(this.PopPrep_btn_Cancel_Click);
            // 
            // PopPrep_btn_Ok
            // 
            this.PopPrep_btn_Ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.PopPrep_btn_Ok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PopPrep_btn_Ok.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.PopPrep_btn_Ok.FlatAppearance.BorderSize = 0;
            this.PopPrep_btn_Ok.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.PopPrep_btn_Ok.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.PopPrep_btn_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PopPrep_btn_Ok.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PopPrep_btn_Ok.ForeColor = System.Drawing.Color.White;
            this.PopPrep_btn_Ok.Location = new System.Drawing.Point(109, 9);
            this.PopPrep_btn_Ok.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_btn_Ok.Name = "PopPrep_btn_Ok";
            this.PopPrep_btn_Ok.Size = new System.Drawing.Size(208, 29);
            this.PopPrep_btn_Ok.TabIndex = 31;
            this.PopPrep_btn_Ok.Text = "OK";
            this.PopPrep_btn_Ok.UseVisualStyleBackColor = false;
            this.PopPrep_btn_Ok.Click += new System.EventHandler(this.PopPrep_btn_Ok_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(1, 39);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(640, 299);
            this.panel2.TabIndex = 322;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.PopPrep_dgvAccountDetails);
            this.panel4.Controls.Add(this.PopPrep_txtAccount);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel4.Location = new System.Drawing.Point(320, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(320, 299);
            this.panel4.TabIndex = 1;
            // 
            // PopPrep_dgvAccountDetails
            // 
            this.PopPrep_dgvAccountDetails.AllowUserToAddRows = false;
            this.PopPrep_dgvAccountDetails.AllowUserToDeleteRows = false;
            this.PopPrep_dgvAccountDetails.AllowUserToResizeRows = false;
            this.PopPrep_dgvAccountDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.PopPrep_dgvAccountDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.PopPrep_dgvAccountDetails.BackgroundColor = System.Drawing.Color.White;
            this.PopPrep_dgvAccountDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.PopPrep_dgvAccountDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.PopPrep_dgvAccountDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.PopPrep_dgvAccountDetails.ColumnHeadersHeight = 30;
            this.PopPrep_dgvAccountDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.PopPrep_dgvAccountDetails.ColumnHeadersVisible = false;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.PopPrep_dgvAccountDetails.DefaultCellStyle = dataGridViewCellStyle10;
            this.PopPrep_dgvAccountDetails.EnableHeadersVisualStyles = false;
            this.PopPrep_dgvAccountDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PopPrep_dgvAccountDetails.Location = new System.Drawing.Point(5, 44);
            this.PopPrep_dgvAccountDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_dgvAccountDetails.Name = "PopPrep_dgvAccountDetails";
            this.PopPrep_dgvAccountDetails.RowHeadersVisible = false;
            this.PopPrep_dgvAccountDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.PopPrep_dgvAccountDetails.Size = new System.Drawing.Size(310, 248);
            this.PopPrep_dgvAccountDetails.TabIndex = 56;
            this.PopPrep_dgvAccountDetails.Tag = "COL";
            this.PopPrep_dgvAccountDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.PopPrep_dgvAccountDetails_CellContentClick);
            this.PopPrep_dgvAccountDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.PopPrep_dgvAccountDetails_RowsAdded);
            // 
            // PopPrep_txtAccount
            // 
            // 
            // 
            // 
            this.PopPrep_txtAccount.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.PopPrep_txtAccount.CustomButton.Location = new System.Drawing.Point(282, 1);
            this.PopPrep_txtAccount.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_txtAccount.CustomButton.Name = "";
            this.PopPrep_txtAccount.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.PopPrep_txtAccount.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.PopPrep_txtAccount.CustomButton.TabIndex = 1;
            this.PopPrep_txtAccount.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.PopPrep_txtAccount.CustomButton.UseSelectable = true;
            this.PopPrep_txtAccount.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.PopPrep_txtAccount.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.PopPrep_txtAccount.Lines = new string[0];
            this.PopPrep_txtAccount.Location = new System.Drawing.Point(5, 7);
            this.PopPrep_txtAccount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_txtAccount.MaxLength = 32767;
            this.PopPrep_txtAccount.Name = "PopPrep_txtAccount";
            this.PopPrep_txtAccount.PasswordChar = '\0';
            this.PopPrep_txtAccount.PromptText = "Select Account";
            this.PopPrep_txtAccount.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.PopPrep_txtAccount.SelectedText = "";
            this.PopPrep_txtAccount.SelectionLength = 0;
            this.PopPrep_txtAccount.SelectionStart = 0;
            this.PopPrep_txtAccount.ShortcutsEnabled = true;
            this.PopPrep_txtAccount.ShowButton = true;
            this.PopPrep_txtAccount.Size = new System.Drawing.Size(310, 29);
            this.PopPrep_txtAccount.Style = MetroFramework.MetroColorStyle.Orange;
            this.PopPrep_txtAccount.TabIndex = 55;
            this.PopPrep_txtAccount.Tag = "";
            this.PopPrep_txtAccount.UseSelectable = true;
            this.PopPrep_txtAccount.WaterMark = "Select Account";
            this.PopPrep_txtAccount.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.PopPrep_txtAccount.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.PopPrep_txtAccount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PopPrep_txtAccount_KeyDown);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.PopPrep_dgvBranchDetails);
            this.panel3.Controls.Add(this.PopPrep_txtBranch);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(320, 299);
            this.panel3.TabIndex = 0;
            // 
            // PopPrep_dgvBranchDetails
            // 
            this.PopPrep_dgvBranchDetails.AllowUserToAddRows = false;
            this.PopPrep_dgvBranchDetails.AllowUserToDeleteRows = false;
            this.PopPrep_dgvBranchDetails.AllowUserToResizeRows = false;
            this.PopPrep_dgvBranchDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.PopPrep_dgvBranchDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.PopPrep_dgvBranchDetails.BackgroundColor = System.Drawing.Color.White;
            this.PopPrep_dgvBranchDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.PopPrep_dgvBranchDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.PopPrep_dgvBranchDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.PopPrep_dgvBranchDetails.ColumnHeadersHeight = 30;
            this.PopPrep_dgvBranchDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.PopPrep_dgvBranchDetails.ColumnHeadersVisible = false;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.PopPrep_dgvBranchDetails.DefaultCellStyle = dataGridViewCellStyle12;
            this.PopPrep_dgvBranchDetails.EnableHeadersVisualStyles = false;
            this.PopPrep_dgvBranchDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PopPrep_dgvBranchDetails.Location = new System.Drawing.Point(4, 45);
            this.PopPrep_dgvBranchDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_dgvBranchDetails.Name = "PopPrep_dgvBranchDetails";
            this.PopPrep_dgvBranchDetails.RowHeadersVisible = false;
            this.PopPrep_dgvBranchDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.PopPrep_dgvBranchDetails.Size = new System.Drawing.Size(310, 248);
            this.PopPrep_dgvBranchDetails.TabIndex = 54;
            this.PopPrep_dgvBranchDetails.Tag = "COL";
            this.PopPrep_dgvBranchDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.PopPrep_dgvBranchDetails_CellContentClick);
            this.PopPrep_dgvBranchDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.PopPrep_dgvBranchDetails_RowsAdded);
            // 
            // PopPrep_txtBranch
            // 
            // 
            // 
            // 
            this.PopPrep_txtBranch.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.PopPrep_txtBranch.CustomButton.Location = new System.Drawing.Point(282, 1);
            this.PopPrep_txtBranch.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_txtBranch.CustomButton.Name = "";
            this.PopPrep_txtBranch.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.PopPrep_txtBranch.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.PopPrep_txtBranch.CustomButton.TabIndex = 1;
            this.PopPrep_txtBranch.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.PopPrep_txtBranch.CustomButton.UseSelectable = true;
            this.PopPrep_txtBranch.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.PopPrep_txtBranch.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.PopPrep_txtBranch.Lines = new string[0];
            this.PopPrep_txtBranch.Location = new System.Drawing.Point(4, 8);
            this.PopPrep_txtBranch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PopPrep_txtBranch.MaxLength = 32767;
            this.PopPrep_txtBranch.Name = "PopPrep_txtBranch";
            this.PopPrep_txtBranch.PasswordChar = '\0';
            this.PopPrep_txtBranch.PromptText = "Select Branch";
            this.PopPrep_txtBranch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.PopPrep_txtBranch.SelectedText = "";
            this.PopPrep_txtBranch.SelectionLength = 0;
            this.PopPrep_txtBranch.SelectionStart = 0;
            this.PopPrep_txtBranch.ShortcutsEnabled = true;
            this.PopPrep_txtBranch.ShowButton = true;
            this.PopPrep_txtBranch.Size = new System.Drawing.Size(310, 29);
            this.PopPrep_txtBranch.Style = MetroFramework.MetroColorStyle.Orange;
            this.PopPrep_txtBranch.TabIndex = 53;
            this.PopPrep_txtBranch.Tag = "";
            this.PopPrep_txtBranch.UseSelectable = true;
            this.PopPrep_txtBranch.WaterMark = "Select Branch";
            this.PopPrep_txtBranch.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.PopPrep_txtBranch.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.PopPrep_txtBranch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PopPrep_txtBranch_KeyDown);
            // 
            // frmPopPrepayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.ClientSize = new System.Drawing.Size(642, 384);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.PopPrep_lblHdr);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmPopPrepayment";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmPopPrepayment";
            this.Load += new System.EventHandler(this.frmPopPrepayment_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PopPrep_dgvAccountDetails)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PopPrep_dgvBranchDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label PopPrep_lblHdr;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button PopPrep_btn_Cancel;
        private System.Windows.Forms.Button PopPrep_btn_Ok;
        private System.Windows.Forms.DataGridView PopPrep_dgvAccountDetails;
        private MetroFramework.Controls.MetroTextBox PopPrep_txtAccount;
        private System.Windows.Forms.DataGridView PopPrep_dgvBranchDetails;
        private MetroFramework.Controls.MetroTextBox PopPrep_txtBranch;



    }
}