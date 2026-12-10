namespace SPASv1.Forms.ActionFrm
{
    partial class frmDeleteDialog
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
            this.MainPanel = new System.Windows.Forms.Panel();
            this.pnlControls2 = new System.Windows.Forms.Panel();
            this.btnCancel = new MetroFramework.Controls.MetroButton();
            this.btnYes = new MetroFramework.Controls.MetroButton();
            this.pnlControls = new System.Windows.Forms.Panel();
            this.txtConfirm = new MetroFramework.Controls.MetroTextBox();
            this.pnlTop2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblItemToDelete = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblJob = new System.Windows.Forms.Label();
            this.lblJob2 = new System.Windows.Forms.Label();
            this.MainPanel.SuspendLayout();
            this.pnlControls2.SuspendLayout();
            this.pnlControls.SuspendLayout();
            this.pnlTop2.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.MainPanel.Controls.Add(this.pnlControls2);
            this.MainPanel.Controls.Add(this.pnlControls);
            this.MainPanel.Controls.Add(this.pnlTop2);
            this.MainPanel.Controls.Add(this.pnlTop);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(801, 170);
            this.MainPanel.TabIndex = 0;
            // 
            // pnlControls2
            // 
            this.pnlControls2.Controls.Add(this.btnCancel);
            this.pnlControls2.Controls.Add(this.btnYes);
            this.pnlControls2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlControls2.Location = new System.Drawing.Point(0, 114);
            this.pnlControls2.Name = "pnlControls2";
            this.pnlControls2.Size = new System.Drawing.Size(801, 53);
            this.pnlControls2.TabIndex = 3;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(568, 7);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseSelectable = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnYes
            // 
            this.btnYes.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnYes.Enabled = false;
            this.btnYes.Location = new System.Drawing.Point(421, 7);
            this.btnYes.Name = "btnYes";
            this.btnYes.Size = new System.Drawing.Size(75, 23);
            this.btnYes.TabIndex = 0;
            this.btnYes.Text = "YES";
            this.btnYes.UseSelectable = true;
            this.btnYes.Click += new System.EventHandler(this.btnYes_Click);
            // 
            // pnlControls
            // 
            this.pnlControls.Controls.Add(this.txtConfirm);
            this.pnlControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlControls.Location = new System.Drawing.Point(0, 72);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(801, 42);
            this.pnlControls.TabIndex = 2;
            // 
            // txtConfirm
            // 
            this.txtConfirm.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtConfirm.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txtConfirm.CustomButton.Image = null;
            this.txtConfirm.CustomButton.Location = new System.Drawing.Point(269, 2);
            this.txtConfirm.CustomButton.Name = "";
            this.txtConfirm.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtConfirm.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtConfirm.CustomButton.TabIndex = 1;
            this.txtConfirm.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtConfirm.CustomButton.UseSelectable = true;
            this.txtConfirm.CustomButton.Visible = false;
            this.txtConfirm.FontSize = MetroFramework.MetroTextBoxSize.Tall;
            this.txtConfirm.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.txtConfirm.Lines = new string[0];
            this.txtConfirm.Location = new System.Drawing.Point(382, 4);
            this.txtConfirm.MaxLength = 32767;
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.PasswordChar = '\0';
            this.txtConfirm.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtConfirm.SelectedText = "";
            this.txtConfirm.SelectionLength = 0;
            this.txtConfirm.SelectionStart = 0;
            this.txtConfirm.ShortcutsEnabled = true;
            this.txtConfirm.ShowClearButton = true;
            this.txtConfirm.Size = new System.Drawing.Size(295, 28);
            this.txtConfirm.TabIndex = 360;
            this.txtConfirm.UseCustomBackColor = true;
            this.txtConfirm.UseSelectable = true;
            this.txtConfirm.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtConfirm.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtConfirm.TextChanged += new System.EventHandler(this.txtVendorID_TextChanged);
            this.txtConfirm.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtConfirm_KeyDown);
            // 
            // pnlTop2
            // 
            this.pnlTop2.Controls.Add(this.lblJob);
            this.pnlTop2.Controls.Add(this.label3);
            this.pnlTop2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop2.Location = new System.Drawing.Point(0, 36);
            this.pnlTop2.Name = "pnlTop2";
            this.pnlTop2.Size = new System.Drawing.Size(801, 36);
            this.pnlTop2.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(65, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(266, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "Please type                  to continue.";
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblJob2);
            this.pnlTop.Controls.Add(this.lblItemToDelete);
            this.pnlTop.Controls.Add(this.label1);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(801, 36);
            this.pnlTop.TabIndex = 0;
            // 
            // lblItemToDelete
            // 
            this.lblItemToDelete.AutoSize = true;
            this.lblItemToDelete.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemToDelete.ForeColor = System.Drawing.Color.White;
            this.lblItemToDelete.Location = new System.Drawing.Point(378, 8);
            this.lblItemToDelete.Name = "lblItemToDelete";
            this.lblItemToDelete.Size = new System.Drawing.Size(0, 21);
            this.lblItemToDelete.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(65, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Are you sure you want to ";
            // 
            // lblJob
            // 
            this.lblJob.AutoSize = true;
            this.lblJob.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJob.ForeColor = System.Drawing.Color.White;
            this.lblJob.Location = new System.Drawing.Point(158, 12);
            this.lblJob.Name = "lblJob";
            this.lblJob.Size = new System.Drawing.Size(0, 21);
            this.lblJob.TabIndex = 1;
            // 
            // lblJob2
            // 
            this.lblJob2.AutoSize = true;
            this.lblJob2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJob2.ForeColor = System.Drawing.Color.White;
            this.lblJob2.Location = new System.Drawing.Point(263, 9);
            this.lblJob2.Name = "lblJob2";
            this.lblJob2.Size = new System.Drawing.Size(0, 21);
            this.lblJob2.TabIndex = 2;
            // 
            // frmDeleteDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(801, 170);
            this.Controls.Add(this.MainPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDeleteDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Load += new System.EventHandler(this.frmDeleteDialog_Load);
            this.MainPanel.ResumeLayout(false);
            this.pnlControls2.ResumeLayout(false);
            this.pnlControls.ResumeLayout(false);
            this.pnlTop2.ResumeLayout(false);
            this.pnlTop2.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.Panel pnlTop2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblItemToDelete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlControls2;
        private MetroFramework.Controls.MetroTextBox txtConfirm;
        private MetroFramework.Controls.MetroButton btnCancel;
        private MetroFramework.Controls.MetroButton btnYes;
        private System.Windows.Forms.Label lblJob;
        private System.Windows.Forms.Label lblJob2;
    }
}