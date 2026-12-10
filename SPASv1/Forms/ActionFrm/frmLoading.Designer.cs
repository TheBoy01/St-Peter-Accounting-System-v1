namespace SPASv1.Forms.AR
{
    partial class frmLoading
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoading));
            this.pnl_LoadingBody = new System.Windows.Forms.Panel();
            this.lbl_Loading = new System.Windows.Forms.Label();
            this.LoadingProgress = new DevComponents.DotNetBar.Controls.CircularProgress();
            this.pnl_LoadingBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_LoadingBody
            // 
            this.pnl_LoadingBody.BackColor = System.Drawing.Color.White;
            this.pnl_LoadingBody.Controls.Add(this.lbl_Loading);
            this.pnl_LoadingBody.Controls.Add(this.LoadingProgress);
            this.pnl_LoadingBody.Location = new System.Drawing.Point(1, 1);
            this.pnl_LoadingBody.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_LoadingBody.Name = "pnl_LoadingBody";
            this.pnl_LoadingBody.Size = new System.Drawing.Size(298, 248);
            this.pnl_LoadingBody.TabIndex = 0;
            // 
            // lbl_Loading
            // 
            this.lbl_Loading.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbl_Loading.Location = new System.Drawing.Point(0, 188);
            this.lbl_Loading.Name = "lbl_Loading";
            this.lbl_Loading.Size = new System.Drawing.Size(298, 60);
            this.lbl_Loading.TabIndex = 2;
            this.lbl_Loading.Text = "Loading 0 %";
            this.lbl_Loading.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LoadingProgress
            // 
            // 
            // 
            // 
            this.LoadingProgress.BackgroundStyle.Class = "";
            this.LoadingProgress.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.LoadingProgress.Location = new System.Drawing.Point(74, 26);
            this.LoadingProgress.Name = "LoadingProgress";
            this.LoadingProgress.ProgressBarType = DevComponents.DotNetBar.eCircularProgressType.Dot;
            this.LoadingProgress.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.LoadingProgress.Size = new System.Drawing.Size(150, 150);
            this.LoadingProgress.Style = DevComponents.DotNetBar.eDotNetBarStyle.OfficeXP;
            this.LoadingProgress.TabIndex = 1;
            // 
            // frmLoading
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            this.ClientSize = new System.Drawing.Size(300, 250);
            this.Controls.Add(this.pnl_LoadingBody);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmLoading";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SPAS-Loading";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmLoading_FormClosed);
            this.Load += new System.EventHandler(this.frmLoading_Load);
            this.pnl_LoadingBody.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_LoadingBody;
        private System.Windows.Forms.Label lbl_Loading;
        private DevComponents.DotNetBar.Controls.CircularProgress LoadingProgress;
    }
}