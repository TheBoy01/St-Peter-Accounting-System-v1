namespace SPASv1.Panels
{
    partial class pnlReports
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlReports));
            this.pnlReportMainPanel = new MetroFramework.Controls.MetroPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_GL = new System.Windows.Forms.Panel();
            this.btn_GL = new System.Windows.Forms.Button();
            this.pnl_TF = new System.Windows.Forms.Panel();
            this.btn_TF = new System.Windows.Forms.Button();
            this.pnl_Advances = new System.Windows.Forms.Panel();
            this.btn_Advances = new System.Windows.Forms.Button();
            this.pnl_BIR = new System.Windows.Forms.Panel();
            this.btn_BIR = new System.Windows.Forms.Button();
            this.HeaderPanel = new MetroFramework.Controls.MetroPanel();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.btnbk = new MetroFramework.Controls.MetroLink();
            this.pnlReportMainPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnl_GL.SuspendLayout();
            this.pnl_TF.SuspendLayout();
            this.pnl_Advances.SuspendLayout();
            this.pnl_BIR.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlReportMainPanel
            // 
            this.pnlReportMainPanel.Controls.Add(this.panel1);
            this.pnlReportMainPanel.Controls.Add(this.HeaderPanel);
            this.pnlReportMainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportMainPanel.HorizontalScrollbarBarColor = true;
            this.pnlReportMainPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlReportMainPanel.HorizontalScrollbarSize = 10;
            this.pnlReportMainPanel.Location = new System.Drawing.Point(0, 0);
            this.pnlReportMainPanel.Name = "pnlReportMainPanel";
            this.pnlReportMainPanel.Size = new System.Drawing.Size(1139, 630);
            this.pnlReportMainPanel.TabIndex = 0;
            this.pnlReportMainPanel.VerticalScrollbarBarColor = true;
            this.pnlReportMainPanel.VerticalScrollbarHighlightOnWheel = false;
            this.pnlReportMainPanel.VerticalScrollbarSize = 10;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pnl_GL);
            this.panel1.Controls.Add(this.pnl_BIR);
            this.panel1.Controls.Add(this.pnl_TF);
            this.panel1.Controls.Add(this.pnl_Advances);
            this.panel1.Location = new System.Drawing.Point(315, 202);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(465, 315);
            this.panel1.TabIndex = 40;
            // 
            // pnl_GL
            // 
            this.pnl_GL.Controls.Add(this.btn_GL);
            this.pnl_GL.Location = new System.Drawing.Point(230, 0);
            this.pnl_GL.Name = "pnl_GL";
            this.pnl_GL.Padding = new System.Windows.Forms.Padding(5);
            this.pnl_GL.Size = new System.Drawing.Size(234, 160);
            this.pnl_GL.TabIndex = 6;
            this.pnl_GL.TabStop = true;
            // 
            // btn_GL
            // 
            this.btn_GL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_GL.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_GL.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_GL.FlatAppearance.BorderSize = 0;
            this.btn_GL.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkOrange;
            this.btn_GL.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkOrange;
            this.btn_GL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GL.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_GL.ForeColor = System.Drawing.Color.White;
            this.btn_GL.Image = ((System.Drawing.Image)(resources.GetObject("btn_GL.Image")));
            this.btn_GL.Location = new System.Drawing.Point(5, 5);
            this.btn_GL.Name = "btn_GL";
            this.btn_GL.Padding = new System.Windows.Forms.Padding(5);
            this.btn_GL.Size = new System.Drawing.Size(224, 150);
            this.btn_GL.TabIndex = 1;
            this.btn_GL.Tag = "GL";
            this.btn_GL.Text = "General Ledger";
            this.btn_GL.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btn_GL.UseVisualStyleBackColor = false;
            this.btn_GL.Click += new System.EventHandler(this.btnModule_Click);
            // 
            // pnl_TF
            // 
            this.pnl_TF.Controls.Add(this.btn_TF);
            this.pnl_TF.Location = new System.Drawing.Point(230, 154);
            this.pnl_TF.Name = "pnl_TF";
            this.pnl_TF.Padding = new System.Windows.Forms.Padding(5);
            this.pnl_TF.Size = new System.Drawing.Size(234, 160);
            this.pnl_TF.TabIndex = 5;
            this.pnl_TF.TabStop = true;
            // 
            // btn_TF
            // 
            this.btn_TF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_TF.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_TF.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_TF.FlatAppearance.BorderSize = 0;
            this.btn_TF.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkOrange;
            this.btn_TF.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkOrange;
            this.btn_TF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_TF.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TF.ForeColor = System.Drawing.Color.White;
            this.btn_TF.Image = ((System.Drawing.Image)(resources.GetObject("btn_TF.Image")));
            this.btn_TF.Location = new System.Drawing.Point(5, -19);
            this.btn_TF.Name = "btn_TF";
            this.btn_TF.Padding = new System.Windows.Forms.Padding(5);
            this.btn_TF.Size = new System.Drawing.Size(224, 174);
            this.btn_TF.TabIndex = 1;
            this.btn_TF.Tag = "TF";
            this.btn_TF.Text = "Trust Fund\r\nWithdrawal Report";
            this.btn_TF.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btn_TF.UseVisualStyleBackColor = false;
            this.btn_TF.Click += new System.EventHandler(this.btnModule_Click);
            // 
            // pnl_Advances
            // 
            this.pnl_Advances.Controls.Add(this.btn_Advances);
            this.pnl_Advances.Location = new System.Drawing.Point(3, 154);
            this.pnl_Advances.Name = "pnl_Advances";
            this.pnl_Advances.Padding = new System.Windows.Forms.Padding(5);
            this.pnl_Advances.Size = new System.Drawing.Size(234, 160);
            this.pnl_Advances.TabIndex = 4;
            this.pnl_Advances.TabStop = true;
            // 
            // btn_Advances
            // 
            this.btn_Advances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_Advances.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_Advances.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_Advances.FlatAppearance.BorderSize = 0;
            this.btn_Advances.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkOrange;
            this.btn_Advances.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkOrange;
            this.btn_Advances.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Advances.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Advances.ForeColor = System.Drawing.Color.White;
            this.btn_Advances.Image = ((System.Drawing.Image)(resources.GetObject("btn_Advances.Image")));
            this.btn_Advances.Location = new System.Drawing.Point(5, 5);
            this.btn_Advances.Name = "btn_Advances";
            this.btn_Advances.Padding = new System.Windows.Forms.Padding(5, 5, 50, 5);
            this.btn_Advances.Size = new System.Drawing.Size(224, 150);
            this.btn_Advances.TabIndex = 1;
            this.btn_Advances.Tag = "ADVANCES";
            this.btn_Advances.Text = "Advances Report";
            this.btn_Advances.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btn_Advances.UseVisualStyleBackColor = false;
            this.btn_Advances.Click += new System.EventHandler(this.btnModule_Click);
            // 
            // pnl_BIR
            // 
            this.pnl_BIR.Controls.Add(this.btn_BIR);
            this.pnl_BIR.Location = new System.Drawing.Point(3, 0);
            this.pnl_BIR.Name = "pnl_BIR";
            this.pnl_BIR.Padding = new System.Windows.Forms.Padding(5);
            this.pnl_BIR.Size = new System.Drawing.Size(234, 160);
            this.pnl_BIR.TabIndex = 2;
            this.pnl_BIR.TabStop = true;
            // 
            // btn_BIR
            // 
            this.btn_BIR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_BIR.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_BIR.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(116)))), ((int)(((byte)(52)))));
            this.btn_BIR.FlatAppearance.BorderSize = 0;
            this.btn_BIR.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkOrange;
            this.btn_BIR.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkOrange;
            this.btn_BIR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_BIR.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_BIR.ForeColor = System.Drawing.Color.White;
            this.btn_BIR.Image = ((System.Drawing.Image)(resources.GetObject("btn_BIR.Image")));
            this.btn_BIR.Location = new System.Drawing.Point(5, 5);
            this.btn_BIR.Name = "btn_BIR";
            this.btn_BIR.Padding = new System.Windows.Forms.Padding(5, 5, 50, 5);
            this.btn_BIR.Size = new System.Drawing.Size(224, 150);
            this.btn_BIR.TabIndex = 1;
            this.btn_BIR.Tag = "BIR";
            this.btn_BIR.Text = "BIR Report";
            this.btn_BIR.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btn_BIR.UseVisualStyleBackColor = false;
            this.btn_BIR.Click += new System.EventHandler(this.btnModule_Click);
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = System.Drawing.Color.White;
            this.HeaderPanel.Controls.Add(this.metroPanel2);
            this.HeaderPanel.Controls.Add(this.metroLabel1);
            this.HeaderPanel.Controls.Add(this.btnbk);
            this.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.HeaderPanel.HorizontalScrollbarBarColor = true;
            this.HeaderPanel.HorizontalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.HorizontalScrollbarSize = 12;
            this.HeaderPanel.Location = new System.Drawing.Point(0, 0);
            this.HeaderPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Size = new System.Drawing.Size(1139, 62);
            this.HeaderPanel.TabIndex = 37;
            this.HeaderPanel.UseCustomBackColor = true;
            this.HeaderPanel.VerticalScrollbarBarColor = true;
            this.HeaderPanel.VerticalScrollbarHighlightOnWheel = false;
            this.HeaderPanel.VerticalScrollbarSize = 12;
            // 
            // metroPanel2
            // 
            this.metroPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.metroPanel2.BackColor = System.Drawing.Color.DarkOrange;
            this.metroPanel2.HorizontalScrollbarBarColor = true;
            this.metroPanel2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel2.HorizontalScrollbarSize = 12;
            this.metroPanel2.Location = new System.Drawing.Point(3, 4);
            this.metroPanel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.metroPanel2.Name = "metroPanel2";
            this.metroPanel2.Size = new System.Drawing.Size(1132, 6);
            this.metroPanel2.TabIndex = 4;
            this.metroPanel2.UseCustomBackColor = true;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 12;
            // 
            // metroLabel1
            // 
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.metroLabel1.Location = new System.Drawing.Point(21, 7);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(254, 52);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "&REPORTS";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            // 
            // btnbk
            // 
            this.btnbk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnbk.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btnbk.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btnbk.Image = ((System.Drawing.Image)(resources.GetObject("btnbk.Image")));
            this.btnbk.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnbk.ImageSize = 40;
            this.btnbk.Location = new System.Drawing.Point(1025, 10);
            this.btnbk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnbk.Name = "btnbk";
            this.btnbk.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btnbk.NoFocusImage")));
            this.btnbk.Size = new System.Drawing.Size(114, 52);
            this.btnbk.TabIndex = 45;
            this.btnbk.Text = "Back";
            this.btnbk.UseCustomBackColor = true;
            this.btnbk.UseSelectable = true;
            this.btnbk.Click += new System.EventHandler(this.btnbk_Click);
            // 
            // pnlReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlReportMainPanel);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "pnlReports";
            this.Size = new System.Drawing.Size(1139, 630);
            this.Tag = "REPORTS";
            this.Resize += new System.EventHandler(this.pnlReports_Resize);
            this.pnlReportMainPanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnl_GL.ResumeLayout(false);
            this.pnl_TF.ResumeLayout(false);
            this.pnl_Advances.ResumeLayout(false);
            this.pnl_BIR.ResumeLayout(false);
            this.HeaderPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnlReportMainPanel;
        private MetroFramework.Controls.MetroPanel HeaderPanel;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroLink btnbk;
        private System.Windows.Forms.Panel pnl_GL;
        private System.Windows.Forms.Button btn_GL;
        private System.Windows.Forms.Panel pnl_TF;
        private System.Windows.Forms.Button btn_TF;
        private System.Windows.Forms.Panel pnl_Advances;
        private System.Windows.Forms.Button btn_Advances;
        private System.Windows.Forms.Panel pnl_BIR;
        private System.Windows.Forms.Button btn_BIR;
        private System.Windows.Forms.Panel panel1;

    }
}
