namespace SPASv1.Forms.ActionFrm
{
    partial class frmMessageBox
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMessageBox));
            this.pnl_MessageBox = new System.Windows.Forms.Panel();
            this.pnl_Message = new System.Windows.Forms.Panel();
            this.lbl_Message = new System.Windows.Forms.Label();
            this.pnl_Button = new System.Windows.Forms.Panel();
            this.btn_Yes = new System.Windows.Forms.Button();
            this.btn_No = new System.Windows.Forms.Button();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.pnl_MessageBox.SuspendLayout();
            this.pnl_Message.SuspendLayout();
            this.pnl_Button.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_MessageBox
            // 
            this.pnl_MessageBox.BackColor = System.Drawing.Color.White;
            this.pnl_MessageBox.Controls.Add(this.pnl_Message);
            this.pnl_MessageBox.Controls.Add(this.pnl_Button);
            this.pnl_MessageBox.Controls.Add(this.lbl_Title);
            this.pnl_MessageBox.Location = new System.Drawing.Point(2, 2);
            this.pnl_MessageBox.Name = "pnl_MessageBox";
            this.pnl_MessageBox.Size = new System.Drawing.Size(400, 200);
            this.pnl_MessageBox.TabIndex = 0;
            // 
            // pnl_Message
            // 
            this.pnl_Message.AutoScroll = true;
            this.pnl_Message.Controls.Add(this.lbl_Message);
            this.pnl_Message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Message.Location = new System.Drawing.Point(0, 35);
            this.pnl_Message.Name = "pnl_Message";
            this.pnl_Message.Size = new System.Drawing.Size(400, 125);
            this.pnl_Message.TabIndex = 2;
            // 
            // lbl_Message
            // 
            this.lbl_Message.AutoEllipsis = true;
            this.lbl_Message.AutoSize = true;
            this.lbl_Message.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Message.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Message.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lbl_Message.Location = new System.Drawing.Point(0, 0);
            this.lbl_Message.MaximumSize = new System.Drawing.Size(400, 0);
            this.lbl_Message.Name = "lbl_Message";
            this.lbl_Message.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.lbl_Message.Size = new System.Drawing.Size(81, 27);
            this.lbl_Message.TabIndex = 1;
            this.lbl_Message.Text = "Message";
            this.lbl_Message.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Button
            // 
            this.pnl_Button.Controls.Add(this.btn_Yes);
            this.pnl_Button.Controls.Add(this.btn_No);
            this.pnl_Button.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Button.Location = new System.Drawing.Point(0, 160);
            this.pnl_Button.Name = "pnl_Button";
            this.pnl_Button.Size = new System.Drawing.Size(400, 40);
            this.pnl_Button.TabIndex = 1;
            // 
            // btn_Yes
            // 
            this.btn_Yes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(216)))), ((int)(((byte)(53)))));
            this.btn_Yes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Yes.FlatAppearance.BorderSize = 0;
            this.btn_Yes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Yes.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Yes.ForeColor = System.Drawing.Color.White;
            this.btn_Yes.Location = new System.Drawing.Point(0, 0);
            this.btn_Yes.Name = "btn_Yes";
            this.btn_Yes.Size = new System.Drawing.Size(200, 40);
            this.btn_Yes.TabIndex = 3;
            this.btn_Yes.Text = "YES";
            this.btn_Yes.UseVisualStyleBackColor = false;
            // 
            // btn_No
            // 
            this.btn_No.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(182)))), ((int)(((byte)(198)))));
            this.btn_No.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_No.FlatAppearance.BorderSize = 0;
            this.btn_No.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_No.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(192)))), ((int)(((byte)(206)))));
            this.btn_No.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_No.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_No.ForeColor = System.Drawing.Color.White;
            this.btn_No.Location = new System.Drawing.Point(200, 0);
            this.btn_No.Name = "btn_No";
            this.btn_No.Size = new System.Drawing.Size(200, 40);
            this.btn_No.TabIndex = 2;
            this.btn_No.Text = "NO";
            this.btn_No.UseVisualStyleBackColor = false;
            // 
            // lbl_Title
            // 
            this.lbl_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(137)))), ((int)(((byte)(176)))));
            this.lbl_Title.Location = new System.Drawing.Point(0, 0);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Title.Size = new System.Drawing.Size(400, 35);
            this.lbl_Title.TabIndex = 0;
            this.lbl_Title.Text = "Title";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmMessageBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(192)))), ((int)(((byte)(45)))));
            this.ClientSize = new System.Drawing.Size(404, 204);
            this.Controls.Add(this.pnl_MessageBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMessageBox";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SPAS-MessageBox";
            this.pnl_MessageBox.ResumeLayout(false);
            this.pnl_Message.ResumeLayout(false);
            this.pnl_Message.PerformLayout();
            this.pnl_Button.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_MessageBox;
        private System.Windows.Forms.Panel pnl_Button;
        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Panel pnl_Message;
        private System.Windows.Forms.Label lbl_Message;
        private System.Windows.Forms.Button btn_No;
        private System.Windows.Forms.Button btn_Yes;
    }
}