namespace SPASv1.Forms.ActionFrm
{
    partial class frmDeleteBox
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDeleteBox));
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_No = new System.Windows.Forms.Button();
            this.btn_Yes = new System.Windows.Forms.Button();
            this.txt_Confirm = new MetroFramework.Controls.MetroTextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pic_Invalid = new System.Windows.Forms.PictureBox();
            this.lbl_Question = new System.Windows.Forms.Label();
            this.metroToolTip1 = new MetroFramework.Components.MetroToolTip();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Invalid)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_No);
            this.panel2.Controls.Add(this.btn_Yes);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 160);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(400, 40);
            this.panel2.TabIndex = 363;
            // 
            // btn_No
            // 
            this.btn_No.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(182)))), ((int)(((byte)(198)))));
            this.btn_No.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_No.DialogResult = System.Windows.Forms.DialogResult.No;
            this.btn_No.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_No.FlatAppearance.BorderSize = 0;
            this.btn_No.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_No.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_No.ForeColor = System.Drawing.Color.White;
            this.btn_No.Location = new System.Drawing.Point(200, 0);
            this.btn_No.Name = "btn_No";
            this.btn_No.Size = new System.Drawing.Size(200, 40);
            this.btn_No.TabIndex = 1;
            this.btn_No.Text = "NO";
            this.btn_No.UseVisualStyleBackColor = false;
            // 
            // btn_Yes
            // 
            this.btn_Yes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(45)))), ((int)(((byte)(47)))));
            this.btn_Yes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Yes.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Yes.FlatAppearance.BorderSize = 0;
            this.btn_Yes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btn_Yes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btn_Yes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Yes.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Yes.ForeColor = System.Drawing.Color.White;
            this.btn_Yes.Location = new System.Drawing.Point(0, 0);
            this.btn_Yes.Name = "btn_Yes";
            this.btn_Yes.Size = new System.Drawing.Size(200, 40);
            this.btn_Yes.TabIndex = 0;
            this.btn_Yes.Text = "YES";
            this.btn_Yes.UseVisualStyleBackColor = false;
            this.btn_Yes.Click += new System.EventHandler(this.btn_Yes_Click);
            // 
            // txt_Confirm
            // 
            this.txt_Confirm.BackColor = System.Drawing.Color.White;
            this.txt_Confirm.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txt_Confirm.CustomButton.Image = null;
            this.txt_Confirm.CustomButton.Location = new System.Drawing.Point(272, 2);
            this.txt_Confirm.CustomButton.Name = "";
            this.txt_Confirm.CustomButton.Size = new System.Drawing.Size(25, 25);
            this.txt_Confirm.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_Confirm.CustomButton.TabIndex = 1;
            this.txt_Confirm.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_Confirm.CustomButton.UseSelectable = true;
            this.txt_Confirm.CustomButton.Visible = false;
            this.txt_Confirm.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_Confirm.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            this.txt_Confirm.ForeColor = System.Drawing.Color.Black;
            this.txt_Confirm.Lines = new string[0];
            this.txt_Confirm.Location = new System.Drawing.Point(50, 110);
            this.txt_Confirm.MaxLength = 32767;
            this.txt_Confirm.Name = "txt_Confirm";
            this.txt_Confirm.PasswordChar = '\0';
            this.txt_Confirm.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_Confirm.SelectedText = "";
            this.txt_Confirm.SelectionLength = 0;
            this.txt_Confirm.SelectionStart = 0;
            this.txt_Confirm.ShortcutsEnabled = true;
            this.txt_Confirm.Size = new System.Drawing.Size(300, 30);
            this.txt_Confirm.Style = MetroFramework.MetroColorStyle.Red;
            this.txt_Confirm.TabIndex = 364;
            this.txt_Confirm.UseSelectable = true;
            this.txt_Confirm.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_Confirm.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt_Confirm.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Confirm_KeyDown);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.pic_Invalid);
            this.panel3.Controls.Add(this.panel2);
            this.panel3.Controls.Add(this.txt_Confirm);
            this.panel3.Controls.Add(this.lbl_Question);
            this.panel3.Location = new System.Drawing.Point(2, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(400, 200);
            this.panel3.TabIndex = 366;
            // 
            // pic_Invalid
            // 
            this.pic_Invalid.Image = ((System.Drawing.Image)(resources.GetObject("pic_Invalid.Image")));
            this.pic_Invalid.Location = new System.Drawing.Point(353, 112);
            this.pic_Invalid.Name = "pic_Invalid";
            this.pic_Invalid.Size = new System.Drawing.Size(25, 25);
            this.pic_Invalid.TabIndex = 365;
            this.pic_Invalid.TabStop = false;
            this.metroToolTip1.SetToolTip(this.pic_Invalid, "Invalid code");
            this.pic_Invalid.Visible = false;
            // 
            // lbl_Question
            // 
            this.lbl_Question.AutoEllipsis = true;
            this.lbl_Question.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Question.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Question.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(45)))), ((int)(((byte)(47)))));
            this.lbl_Question.Location = new System.Drawing.Point(0, 0);
            this.lbl_Question.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_Question.Name = "lbl_Question";
            this.lbl_Question.Size = new System.Drawing.Size(400, 120);
            this.lbl_Question.TabIndex = 366;
            this.lbl_Question.Text = "Are you sure you want to delete\r\nJV20-02-0001?\r\n\r\nPlease type DELETE to continue." +
    "";
            this.lbl_Question.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // metroToolTip1
            // 
            this.metroToolTip1.Style = MetroFramework.MetroColorStyle.Blue;
            this.metroToolTip1.StyleManager = null;
            this.metroToolTip1.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // frmDeleteBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(45)))), ((int)(((byte)(47)))));
            this.ClientSize = new System.Drawing.Size(404, 204);
            this.Controls.Add(this.panel3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDeleteBox";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmDeleteBox";
            this.VisibleChanged += new System.EventHandler(this.frmDeleteBox_VisibleChanged);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_Invalid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_No;
        private System.Windows.Forms.Button btn_Yes;
        private MetroFramework.Controls.MetroTextBox txt_Confirm;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pic_Invalid;
        private MetroFramework.Components.MetroToolTip metroToolTip1;
        private System.Windows.Forms.Label lbl_Question;
    }
}