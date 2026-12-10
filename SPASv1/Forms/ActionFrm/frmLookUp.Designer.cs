namespace SPASv1.Forms.ActionFrm
{
    partial class frmLookUp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLookUp));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.TsslCountRecords = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTitle = new MetroFramework.Controls.MetroLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.metroPanel4 = new MetroFramework.Controls.MetroPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panBody = new System.Windows.Forms.Panel();
            this.txt1 = new MetroFramework.Controls.MetroTextBox();
            this.dgv_LookUp = new System.Windows.Forms.DataGridView();
            this.statusStrip1.SuspendLayout();
            this.metroPanel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LookUp)).BeginInit();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TsslCountRecords});
            this.statusStrip1.Location = new System.Drawing.Point(0, 403);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(150, 22);
            this.statusStrip1.TabIndex = 135;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // TsslCountRecords
            // 
            this.TsslCountRecords.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TsslCountRecords.Name = "TsslCountRecords";
            this.TsslCountRecords.Size = new System.Drawing.Size(68, 17);
            this.TsslCountRecords.Text = "Record(s)";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitle.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 40);
            this.lblTitle.TabIndex = 143;
            this.lblTitle.Text = "&LOOK UP";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseCustomBackColor = true;
            this.lblTitle.UseCustomForeColor = true;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClose.BackgroundImage")));
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(120, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 30);
            this.btnClose.TabIndex = 145;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // metroPanel4
            // 
            this.metroPanel4.BackColor = System.Drawing.Color.DarkOrange;
            this.metroPanel4.Controls.Add(this.btnClose);
            this.metroPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroPanel4.HorizontalScrollbarBarColor = true;
            this.metroPanel4.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel4.HorizontalScrollbarSize = 12;
            this.metroPanel4.Location = new System.Drawing.Point(0, 0);
            this.metroPanel4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.metroPanel4.Name = "metroPanel4";
            this.metroPanel4.Size = new System.Drawing.Size(150, 30);
            this.metroPanel4.TabIndex = 147;
            this.metroPanel4.UseCustomBackColor = true;
            this.metroPanel4.VerticalScrollbarBarColor = true;
            this.metroPanel4.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel4.VerticalScrollbarSize = 12;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.metroPanel4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(150, 70);
            this.panel1.TabIndex = 145;
            // 
            // panBody
            // 
            this.panBody.AutoScroll = true;
            this.panBody.AutoSize = true;
            this.panBody.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panBody.Controls.Add(this.txt1);
            this.panBody.Controls.Add(this.dgv_LookUp);
            this.panBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panBody.Location = new System.Drawing.Point(0, 70);
            this.panBody.Name = "panBody";
            this.panBody.Size = new System.Drawing.Size(150, 333);
            this.panBody.TabIndex = 146;
            // 
            // txt1
            // 
            // 
            // 
            // 
            this.txt1.CustomButton.Image = null;
            this.txt1.CustomButton.Location = new System.Drawing.Point(82, 2);
            this.txt1.CustomButton.Name = "";
            this.txt1.CustomButton.Size = new System.Drawing.Size(15, 15);
            this.txt1.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt1.CustomButton.TabIndex = 1;
            this.txt1.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt1.CustomButton.UseSelectable = true;
            this.txt1.CustomButton.Visible = false;
            this.txt1.Lines = new string[0];
            this.txt1.Location = new System.Drawing.Point(5, 6);
            this.txt1.MaxLength = 32767;
            this.txt1.Name = "txt1";
            this.txt1.PasswordChar = '\0';
            this.txt1.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt1.SelectedText = "";
            this.txt1.SelectionLength = 0;
            this.txt1.SelectionStart = 0;
            this.txt1.ShortcutsEnabled = true;
            this.txt1.Size = new System.Drawing.Size(100, 20);
            this.txt1.TabIndex = 141;
            this.txt1.UseSelectable = true;
            this.txt1.Visible = false;
            this.txt1.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt1.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt1_KeyDown);
            // 
            // dgv_LookUp
            // 
            this.dgv_LookUp.AccessibleName = "";
            this.dgv_LookUp.AllowUserToAddRows = false;
            this.dgv_LookUp.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.dgv_LookUp.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_LookUp.BackgroundColor = System.Drawing.Color.White;
            this.dgv_LookUp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LookUp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_LookUp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LookUp.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_LookUp.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_LookUp.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(215)))), ((int)(((byte)(229)))));
            this.dgv_LookUp.Location = new System.Drawing.Point(0, 47);
            this.dgv_LookUp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_LookUp.Name = "dgv_LookUp";
            this.dgv_LookUp.ReadOnly = true;
            this.dgv_LookUp.RowHeadersVisible = false;
            this.dgv_LookUp.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_LookUp.Size = new System.Drawing.Size(150, 286);
            this.dgv_LookUp.TabIndex = 140;
            this.dgv_LookUp.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_LookUp_CellDoubleClick);
            this.dgv_LookUp.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmLook_KeyDown);
            // 
            // frmLookUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(150, 425);
            this.Controls.Add(this.panBody);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximumSize = new System.Drawing.Size(1200, 600);
            this.Name = "frmLookUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SPAS - Look Up";
            this.Load += new System.EventHandler(this.frmLook_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmLook_KeyDown);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.metroPanel4.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LookUp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel TsslCountRecords;
        private MetroFramework.Controls.MetroLabel lblTitle;
        private System.Windows.Forms.Button btnClose;
        private MetroFramework.Controls.MetroPanel metroPanel4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panBody;
        private MetroFramework.Controls.MetroTextBox txt1;
        internal System.Windows.Forms.DataGridView dgv_LookUp;
    }
}