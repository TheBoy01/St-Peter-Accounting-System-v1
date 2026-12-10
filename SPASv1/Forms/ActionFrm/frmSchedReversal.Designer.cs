namespace SPASv1.Forms.ActionFrm
{
    partial class frmSchedReversal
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
            this.pnl_Body = new System.Windows.Forms.Panel();
            this.pnl_Buttons = new System.Windows.Forms.Panel();
            this.btn_Set = new System.Windows.Forms.Button();
            this.lbl_Schedule = new MetroFramework.Controls.MetroLabel();
            this.lbl_JVNo = new MetroFramework.Controls.MetroLabel();
            this.date_Schedule = new MetroFramework.Controls.MetroDateTime();
            this.txt_JVNo = new MetroFramework.Controls.MetroTextBox();
            this.pnl_Seperator = new System.Windows.Forms.Panel();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.pnl_Body.SuspendLayout();
            this.pnl_Buttons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Body
            // 
            this.pnl_Body.BackColor = System.Drawing.Color.White;
            this.pnl_Body.Controls.Add(this.pnl_Buttons);
            this.pnl_Body.Controls.Add(this.lbl_Schedule);
            this.pnl_Body.Controls.Add(this.lbl_JVNo);
            this.pnl_Body.Controls.Add(this.date_Schedule);
            this.pnl_Body.Controls.Add(this.txt_JVNo);
            this.pnl_Body.Controls.Add(this.pnl_Seperator);
            this.pnl_Body.Controls.Add(this.lbl_Title);
            this.pnl_Body.Location = new System.Drawing.Point(2, 2);
            this.pnl_Body.Name = "pnl_Body";
            this.pnl_Body.Size = new System.Drawing.Size(410, 160);
            this.pnl_Body.TabIndex = 1;
            // 
            // pnl_Buttons
            // 
            this.pnl_Buttons.Controls.Add(this.btn_Cancel);
            this.pnl_Buttons.Controls.Add(this.btn_Set);
            this.pnl_Buttons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Buttons.Location = new System.Drawing.Point(0, 120);
            this.pnl_Buttons.Name = "pnl_Buttons";
            this.pnl_Buttons.Size = new System.Drawing.Size(410, 40);
            this.pnl_Buttons.TabIndex = 7;
            // 
            // btn_Set
            // 
            this.btn_Set.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_Set.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Set.FlatAppearance.BorderSize = 0;
            this.btn_Set.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Set.ForeColor = System.Drawing.Color.White;
            this.btn_Set.Location = new System.Drawing.Point(0, 0);
            this.btn_Set.Name = "btn_Set";
            this.btn_Set.Size = new System.Drawing.Size(203, 40);
            this.btn_Set.TabIndex = 1;
            this.btn_Set.Text = "SET";
            this.btn_Set.UseVisualStyleBackColor = false;
            this.btn_Set.Click += new System.EventHandler(this.btn_Set_Click);
            // 
            // lbl_Schedule
            // 
            this.lbl_Schedule.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Schedule.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Schedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Schedule.Location = new System.Drawing.Point(13, 77);
            this.lbl_Schedule.Name = "lbl_Schedule";
            this.lbl_Schedule.Size = new System.Drawing.Size(165, 29);
            this.lbl_Schedule.TabIndex = 4;
            this.lbl_Schedule.Text = "Date of Reversal :";
            this.lbl_Schedule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Schedule.UseCustomBackColor = true;
            this.lbl_Schedule.UseCustomForeColor = true;
            // 
            // lbl_JVNo
            // 
            this.lbl_JVNo.BackColor = System.Drawing.Color.Transparent;
            this.lbl_JVNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_JVNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_JVNo.Location = new System.Drawing.Point(13, 49);
            this.lbl_JVNo.Name = "lbl_JVNo";
            this.lbl_JVNo.Size = new System.Drawing.Size(165, 29);
            this.lbl_JVNo.TabIndex = 3;
            this.lbl_JVNo.Text = "JV No. :";
            this.lbl_JVNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_JVNo.UseCustomBackColor = true;
            this.lbl_JVNo.UseCustomForeColor = true;
            // 
            // date_Schedule
            // 
            this.date_Schedule.FontWeight = MetroFramework.MetroDateTimeWeight.Light;
            this.date_Schedule.Location = new System.Drawing.Point(177, 77);
            this.date_Schedule.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.date_Schedule.MinimumSize = new System.Drawing.Size(0, 29);
            this.date_Schedule.Name = "date_Schedule";
            this.date_Schedule.Size = new System.Drawing.Size(219, 29);
            this.date_Schedule.TabIndex = 6;
            // 
            // txt_JVNo
            // 
            // 
            // 
            // 
            this.txt_JVNo.CustomButton.Image = null;
            this.txt_JVNo.CustomButton.Location = new System.Drawing.Point(192, 1);
            this.txt_JVNo.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_JVNo.CustomButton.Name = "";
            this.txt_JVNo.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_JVNo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_JVNo.CustomButton.TabIndex = 1;
            this.txt_JVNo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_JVNo.CustomButton.UseSelectable = true;
            this.txt_JVNo.CustomButton.Visible = false;
            this.txt_JVNo.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_JVNo.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_JVNo.Lines = new string[0];
            this.txt_JVNo.Location = new System.Drawing.Point(177, 49);
            this.txt_JVNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_JVNo.MaxLength = 32767;
            this.txt_JVNo.Name = "txt_JVNo";
            this.txt_JVNo.PasswordChar = '\0';
            this.txt_JVNo.ReadOnly = true;
            this.txt_JVNo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_JVNo.SelectedText = "";
            this.txt_JVNo.SelectionLength = 0;
            this.txt_JVNo.SelectionStart = 0;
            this.txt_JVNo.ShortcutsEnabled = true;
            this.txt_JVNo.Size = new System.Drawing.Size(220, 29);
            this.txt_JVNo.TabIndex = 5;
            this.txt_JVNo.Tag = "JVNo";
            this.txt_JVNo.UseSelectable = true;
            this.txt_JVNo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_JVNo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // pnl_Seperator
            // 
            this.pnl_Seperator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnl_Seperator.Location = new System.Drawing.Point(5, 35);
            this.pnl_Seperator.Name = "pnl_Seperator";
            this.pnl_Seperator.Size = new System.Drawing.Size(400, 1);
            this.pnl_Seperator.TabIndex = 2;
            // 
            // lbl_Title
            // 
            this.lbl_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lbl_Title.Location = new System.Drawing.Point(0, 0);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Title.Size = new System.Drawing.Size(410, 35);
            this.lbl_Title.TabIndex = 1;
            this.lbl_Title.Text = "Schedule Reversal";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(45)))), ((int)(((byte)(47)))));
            this.btn_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Cancel.FlatAppearance.BorderSize = 0;
            this.btn_Cancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btn_Cancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancel.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(203, 0);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(207, 40);
            this.btn_Cancel.TabIndex = 2;
            this.btn_Cancel.Text = "CANCEL";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // frmSchedReversal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(414, 164);
            this.Controls.Add(this.pnl_Body);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSchedReversal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmSchedReversal";
            this.pnl_Body.ResumeLayout(false);
            this.pnl_Buttons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Body;
        private System.Windows.Forms.Panel pnl_Buttons;
        private System.Windows.Forms.Button btn_Set;
        private MetroFramework.Controls.MetroLabel lbl_Schedule;
        private MetroFramework.Controls.MetroLabel lbl_JVNo;
        private MetroFramework.Controls.MetroDateTime date_Schedule;
        private MetroFramework.Controls.MetroTextBox txt_JVNo;
        private System.Windows.Forms.Panel pnl_Seperator;
        private System.Windows.Forms.Label lbl_Title;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btn_Cancel;
    }
}