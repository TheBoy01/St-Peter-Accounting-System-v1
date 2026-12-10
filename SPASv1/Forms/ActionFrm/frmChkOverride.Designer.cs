namespace SPASv1.Forms.ActionFrm
{
    partial class frmChkOverride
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
            this.pnl_Body = new System.Windows.Forms.Panel();
            this.txt_note = new MetroFramework.Controls.MetroTextBox();
            this.txt_newcheckno = new MetroFramework.Controls.MetroTextBox();
            this.txt_oldcheckno = new MetroFramework.Controls.MetroTextBox();
            this.txt_paymentno = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.pnl_Buttons = new System.Windows.Forms.Panel();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.lbl_Schedule = new MetroFramework.Controls.MetroLabel();
            this.lbl_CVNo = new MetroFramework.Controls.MetroLabel();
            this.pnl_Seperator = new System.Windows.Forms.Panel();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.BGWorker = new System.ComponentModel.BackgroundWorker();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.pnl_Body.SuspendLayout();
            this.pnl_Buttons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_Body
            // 
            this.pnl_Body.BackColor = System.Drawing.Color.White;
            this.pnl_Body.Controls.Add(this.txt_oldcheckno);
            this.pnl_Body.Controls.Add(this.txt_note);
            this.pnl_Body.Controls.Add(this.txt_newcheckno);
            this.pnl_Body.Controls.Add(this.txt_paymentno);
            this.pnl_Body.Controls.Add(this.metroLabel2);
            this.pnl_Body.Controls.Add(this.metroLabel1);
            this.pnl_Body.Controls.Add(this.pnl_Buttons);
            this.pnl_Body.Controls.Add(this.lbl_Schedule);
            this.pnl_Body.Controls.Add(this.lbl_CVNo);
            this.pnl_Body.Controls.Add(this.pnl_Seperator);
            this.pnl_Body.Controls.Add(this.lbl_Title);
            this.pnl_Body.Location = new System.Drawing.Point(3, 3);
            this.pnl_Body.Name = "pnl_Body";
            this.pnl_Body.Size = new System.Drawing.Size(409, 283);
            this.pnl_Body.TabIndex = 2;
            // 
            // txt_note
            // 
            // 
            // 
            // 
            this.txt_note.CustomButton.Image = null;
            this.txt_note.CustomButton.Location = new System.Drawing.Point(130, 2);
            this.txt_note.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_note.CustomButton.Name = "";
            this.txt_note.CustomButton.Size = new System.Drawing.Size(87, 87);
            this.txt_note.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_note.CustomButton.TabIndex = 1;
            this.txt_note.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_note.CustomButton.UseSelectable = true;
            this.txt_note.CustomButton.Visible = false;
            this.txt_note.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_note.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_note.Lines = new string[0];
            this.txt_note.Location = new System.Drawing.Point(177, 131);
            this.txt_note.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_note.MaxLength = 32767;
            this.txt_note.Multiline = true;
            this.txt_note.Name = "txt_note";
            this.txt_note.PasswordChar = '\0';
            this.txt_note.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_note.SelectedText = "";
            this.txt_note.SelectionLength = 0;
            this.txt_note.SelectionStart = 0;
            this.txt_note.ShortcutsEnabled = true;
            this.txt_note.Size = new System.Drawing.Size(220, 92);
            this.txt_note.TabIndex = 12;
            this.txt_note.Tag = "";
            this.txt_note.UseSelectable = true;
            this.txt_note.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_note.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txt_newcheckno
            // 
            // 
            // 
            // 
            this.txt_newcheckno.CustomButton.Image = null;
            this.txt_newcheckno.CustomButton.Location = new System.Drawing.Point(192, 1);
            this.txt_newcheckno.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_newcheckno.CustomButton.Name = "";
            this.txt_newcheckno.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_newcheckno.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_newcheckno.CustomButton.TabIndex = 1;
            this.txt_newcheckno.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_newcheckno.CustomButton.UseSelectable = true;
            this.txt_newcheckno.CustomButton.Visible = false;
            this.txt_newcheckno.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_newcheckno.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_newcheckno.Lines = new string[0];
            this.txt_newcheckno.Location = new System.Drawing.Point(177, 103);
            this.txt_newcheckno.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_newcheckno.MaxLength = 32767;
            this.txt_newcheckno.Name = "txt_newcheckno";
            this.txt_newcheckno.PasswordChar = '\0';
            this.txt_newcheckno.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_newcheckno.SelectedText = "";
            this.txt_newcheckno.SelectionLength = 0;
            this.txt_newcheckno.SelectionStart = 0;
            this.txt_newcheckno.ShortcutsEnabled = true;
            this.txt_newcheckno.Size = new System.Drawing.Size(220, 29);
            this.txt_newcheckno.TabIndex = 10;
            this.txt_newcheckno.Tag = "";
            this.txt_newcheckno.UseSelectable = true;
            this.txt_newcheckno.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_newcheckno.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txt_oldcheckno
            // 
            // 
            // 
            // 
            this.txt_oldcheckno.CustomButton.Image = null;
            this.txt_oldcheckno.CustomButton.Location = new System.Drawing.Point(192, 1);
            this.txt_oldcheckno.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_oldcheckno.CustomButton.Name = "";
            this.txt_oldcheckno.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_oldcheckno.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_oldcheckno.CustomButton.TabIndex = 1;
            this.txt_oldcheckno.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_oldcheckno.CustomButton.UseSelectable = true;
            this.txt_oldcheckno.CustomButton.Visible = false;
            this.txt_oldcheckno.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_oldcheckno.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_oldcheckno.Lines = new string[0];
            this.txt_oldcheckno.Location = new System.Drawing.Point(177, 75);
            this.txt_oldcheckno.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_oldcheckno.MaxLength = 32767;
            this.txt_oldcheckno.Name = "txt_oldcheckno";
            this.txt_oldcheckno.PasswordChar = '\0';
            this.txt_oldcheckno.ReadOnly = true;
            this.txt_oldcheckno.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_oldcheckno.SelectedText = "";
            this.txt_oldcheckno.SelectionLength = 0;
            this.txt_oldcheckno.SelectionStart = 0;
            this.txt_oldcheckno.ShortcutsEnabled = true;
            this.txt_oldcheckno.Size = new System.Drawing.Size(220, 29);
            this.txt_oldcheckno.TabIndex = 9;
            this.txt_oldcheckno.Tag = "";
            this.txt_oldcheckno.UseSelectable = true;
            this.txt_oldcheckno.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_oldcheckno.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txt_paymentno
            // 
            // 
            // 
            // 
            this.txt_paymentno.CustomButton.Image = null;
            this.txt_paymentno.CustomButton.Location = new System.Drawing.Point(192, 1);
            this.txt_paymentno.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_paymentno.CustomButton.Name = "";
            this.txt_paymentno.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_paymentno.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_paymentno.CustomButton.TabIndex = 1;
            this.txt_paymentno.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_paymentno.CustomButton.UseSelectable = true;
            this.txt_paymentno.CustomButton.Visible = false;
            this.txt_paymentno.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_paymentno.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_paymentno.Lines = new string[0];
            this.txt_paymentno.Location = new System.Drawing.Point(177, 47);
            this.txt_paymentno.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_paymentno.MaxLength = 32767;
            this.txt_paymentno.Name = "txt_paymentno";
            this.txt_paymentno.PasswordChar = '\0';
            this.txt_paymentno.ReadOnly = true;
            this.txt_paymentno.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_paymentno.SelectedText = "";
            this.txt_paymentno.SelectionLength = 0;
            this.txt_paymentno.SelectionStart = 0;
            this.txt_paymentno.ShortcutsEnabled = true;
            this.txt_paymentno.Size = new System.Drawing.Size(220, 29);
            this.txt_paymentno.TabIndex = 5;
            this.txt_paymentno.Tag = "";
            this.txt_paymentno.UseSelectable = true;
            this.txt_paymentno.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_paymentno.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel2
            // 
            this.metroLabel2.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel2.Location = new System.Drawing.Point(13, 131);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(165, 92);
            this.metroLabel2.TabIndex = 11;
            this.metroLabel2.Text = "Note:";
            this.metroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            // 
            // metroLabel1
            // 
            this.metroLabel1.BackColor = System.Drawing.Color.Transparent;
            this.metroLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.metroLabel1.Location = new System.Drawing.Point(13, 103);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(165, 29);
            this.metroLabel1.TabIndex = 8;
            this.metroLabel1.Text = "New Check No:";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // pnl_Buttons
            // 
            this.pnl_Buttons.Controls.Add(this.btn_Cancel);
            this.pnl_Buttons.Controls.Add(this.btn_Save);
            this.pnl_Buttons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Buttons.Location = new System.Drawing.Point(0, 243);
            this.pnl_Buttons.Name = "pnl_Buttons";
            this.pnl_Buttons.Size = new System.Drawing.Size(409, 40);
            this.pnl_Buttons.TabIndex = 7;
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
            this.btn_Cancel.Location = new System.Drawing.Point(197, 0);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(212, 40);
            this.btn_Cancel.TabIndex = 2;
            this.btn_Cancel.Text = "CANCEL";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_Save.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Save.FlatAppearance.BorderSize = 0;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Location = new System.Drawing.Point(0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(197, 40);
            this.btn_Save.TabIndex = 1;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // lbl_Schedule
            // 
            this.lbl_Schedule.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Schedule.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Schedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Schedule.Location = new System.Drawing.Point(13, 75);
            this.lbl_Schedule.Name = "lbl_Schedule";
            this.lbl_Schedule.Size = new System.Drawing.Size(165, 29);
            this.lbl_Schedule.TabIndex = 4;
            this.lbl_Schedule.Text = "Old Check No:";
            this.lbl_Schedule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Schedule.UseCustomBackColor = true;
            this.lbl_Schedule.UseCustomForeColor = true;
            // 
            // lbl_CVNo
            // 
            this.lbl_CVNo.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CVNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CVNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CVNo.Location = new System.Drawing.Point(13, 47);
            this.lbl_CVNo.Name = "lbl_CVNo";
            this.lbl_CVNo.Size = new System.Drawing.Size(165, 29);
            this.lbl_CVNo.TabIndex = 3;
            this.lbl_CVNo.Text = "Payment Number:";
            this.lbl_CVNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CVNo.UseCustomBackColor = true;
            this.lbl_CVNo.UseCustomForeColor = true;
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
            this.lbl_Title.Size = new System.Drawing.Size(409, 35);
            this.lbl_Title.TabIndex = 1;
            this.lbl_Title.Text = "Check No. Override";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // frmChkOverride
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(415, 289);
            this.Controls.Add(this.pnl_Body);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmChkOverride";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Check No. Override";
            this.Load += new System.EventHandler(this.frmChkOverride_Load);
            this.pnl_Body.ResumeLayout(false);
            this.pnl_Buttons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Body;
        private MetroFramework.Controls.MetroTextBox txt_note;
        private MetroFramework.Controls.MetroTextBox txt_newcheckno;
        private MetroFramework.Controls.MetroTextBox txt_oldcheckno;
        private MetroFramework.Controls.MetroTextBox txt_paymentno;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private System.Windows.Forms.Panel pnl_Buttons;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_Save;
        private MetroFramework.Controls.MetroLabel lbl_Schedule;
        private MetroFramework.Controls.MetroLabel lbl_CVNo;
        private System.Windows.Forms.Panel pnl_Seperator;
        private System.Windows.Forms.Label lbl_Title;
        private System.ComponentModel.BackgroundWorker BGWorker;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
    }
}