namespace SPASv1.Forms.ActionFrm
{
    partial class frmChangePass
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChangePass));
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_Update = new System.Windows.Forms.Button();
            this.txt_ConfirmPass = new MetroFramework.Controls.MetroTextBox();
            this.txt_DesiredPass = new MetroFramework.Controls.MetroTextBox();
            this.txt_CurrentPass = new MetroFramework.Controls.MetroTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(395, 35);
            this.panel1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Dock = System.Windows.Forms.DockStyle.Right;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(355, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(40, 35);
            this.button1.TabIndex = 2;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(395, 35);
            this.label1.TabIndex = 1;
            this.label1.Text = "UPDATE PASSWORD";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.btn_Update);
            this.panel2.Controls.Add(this.txt_ConfirmPass);
            this.panel2.Controls.Add(this.txt_DesiredPass);
            this.panel2.Controls.Add(this.txt_CurrentPass);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(5, 40);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(385, 235);
            this.panel2.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoEllipsis = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.label5.Location = new System.Drawing.Point(5, 157);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(363, 70);
            this.label5.TabIndex = 27;
            this.label5.Text = "Note :\r\n1. Minimum 8 characters\r\n2. Contains atleast 1 UPPER CASE Letter\r\n3. Cont" +
    "ains atleast 1 LOWER CASE Letter\r\n4. Contains atleast 1 Number\r\n";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Update
            // 
            this.btn_Update.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Update.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update.Location = new System.Drawing.Point(139, 119);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(229, 30);
            this.btn_Update.TabIndex = 26;
            this.btn_Update.Text = "UPDATE";
            this.btn_Update.UseVisualStyleBackColor = true;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // txt_ConfirmPass
            // 
            // 
            // 
            // 
            this.txt_ConfirmPass.CustomButton.Image = null;
            this.txt_ConfirmPass.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_ConfirmPass.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_ConfirmPass.CustomButton.Name = "";
            this.txt_ConfirmPass.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_ConfirmPass.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_ConfirmPass.CustomButton.TabIndex = 1;
            this.txt_ConfirmPass.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_ConfirmPass.CustomButton.UseSelectable = true;
            this.txt_ConfirmPass.CustomButton.Visible = false;
            this.txt_ConfirmPass.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_ConfirmPass.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_ConfirmPass.Lines = new string[0];
            this.txt_ConfirmPass.Location = new System.Drawing.Point(139, 83);
            this.txt_ConfirmPass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_ConfirmPass.MaxLength = 32767;
            this.txt_ConfirmPass.Name = "txt_ConfirmPass";
            this.txt_ConfirmPass.PasswordChar = '●';
            this.txt_ConfirmPass.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_ConfirmPass.SelectedText = "";
            this.txt_ConfirmPass.SelectionLength = 0;
            this.txt_ConfirmPass.SelectionStart = 0;
            this.txt_ConfirmPass.ShortcutsEnabled = true;
            this.txt_ConfirmPass.Size = new System.Drawing.Size(229, 29);
            this.txt_ConfirmPass.TabIndex = 25;
            this.txt_ConfirmPass.UseSelectable = true;
            this.txt_ConfirmPass.UseSystemPasswordChar = true;
            this.txt_ConfirmPass.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_ConfirmPass.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt_ConfirmPass.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBox_KeyPress);
            // 
            // txt_DesiredPass
            // 
            // 
            // 
            // 
            this.txt_DesiredPass.CustomButton.Image = null;
            this.txt_DesiredPass.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_DesiredPass.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_DesiredPass.CustomButton.Name = "";
            this.txt_DesiredPass.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_DesiredPass.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_DesiredPass.CustomButton.TabIndex = 1;
            this.txt_DesiredPass.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_DesiredPass.CustomButton.UseSelectable = true;
            this.txt_DesiredPass.CustomButton.Visible = false;
            this.txt_DesiredPass.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_DesiredPass.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_DesiredPass.Lines = new string[0];
            this.txt_DesiredPass.Location = new System.Drawing.Point(139, 49);
            this.txt_DesiredPass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_DesiredPass.MaxLength = 32767;
            this.txt_DesiredPass.Name = "txt_DesiredPass";
            this.txt_DesiredPass.PasswordChar = '●';
            this.txt_DesiredPass.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_DesiredPass.SelectedText = "";
            this.txt_DesiredPass.SelectionLength = 0;
            this.txt_DesiredPass.SelectionStart = 0;
            this.txt_DesiredPass.ShortcutsEnabled = true;
            this.txt_DesiredPass.Size = new System.Drawing.Size(229, 29);
            this.txt_DesiredPass.TabIndex = 24;
            this.txt_DesiredPass.UseSelectable = true;
            this.txt_DesiredPass.UseSystemPasswordChar = true;
            this.txt_DesiredPass.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_DesiredPass.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt_DesiredPass.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBox_KeyPress);
            // 
            // txt_CurrentPass
            // 
            // 
            // 
            // 
            this.txt_CurrentPass.CustomButton.Image = null;
            this.txt_CurrentPass.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_CurrentPass.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CurrentPass.CustomButton.Name = "";
            this.txt_CurrentPass.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CurrentPass.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CurrentPass.CustomButton.TabIndex = 1;
            this.txt_CurrentPass.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CurrentPass.CustomButton.UseSelectable = true;
            this.txt_CurrentPass.CustomButton.Visible = false;
            this.txt_CurrentPass.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CurrentPass.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CurrentPass.Lines = new string[0];
            this.txt_CurrentPass.Location = new System.Drawing.Point(139, 14);
            this.txt_CurrentPass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CurrentPass.MaxLength = 32767;
            this.txt_CurrentPass.Name = "txt_CurrentPass";
            this.txt_CurrentPass.PasswordChar = '●';
            this.txt_CurrentPass.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CurrentPass.SelectedText = "";
            this.txt_CurrentPass.SelectionLength = 0;
            this.txt_CurrentPass.SelectionStart = 0;
            this.txt_CurrentPass.ShortcutsEnabled = true;
            this.txt_CurrentPass.Size = new System.Drawing.Size(229, 29);
            this.txt_CurrentPass.TabIndex = 23;
            this.txt_CurrentPass.UseSelectable = true;
            this.txt_CurrentPass.UseSystemPasswordChar = true;
            this.txt_CurrentPass.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CurrentPass.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt_CurrentPass.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBox_KeyPress);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.label4.Location = new System.Drawing.Point(5, 80);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(130, 35);
            this.label4.TabIndex = 4;
            this.label4.Text = "Confirm Password :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.label3.Location = new System.Drawing.Point(5, 45);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(130, 35);
            this.label3.TabIndex = 3;
            this.label3.Text = "Desired Password :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.label2.Location = new System.Drawing.Point(5, 10);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(130, 35);
            this.label2.TabIndex = 2;
            this.label2.Text = "Current Password :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmChangePass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(395, 280);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmChangePass";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "";
            this.Text = "Update Password";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private MetroFramework.Controls.MetroTextBox txt_ConfirmPass;
        private MetroFramework.Controls.MetroTextBox txt_DesiredPass;
        private MetroFramework.Controls.MetroTextBox txt_CurrentPass;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.Label label5;
    }
}