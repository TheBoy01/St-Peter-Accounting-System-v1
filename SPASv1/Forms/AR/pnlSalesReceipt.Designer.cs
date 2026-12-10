namespace SPASv1.Forms.AR
{
    partial class pnlSalesReceipt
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlSalesReceipt));
            this.pnl_ModuleHeader = new System.Windows.Forms.Panel();
            this.btn_JVHeaderBack = new MetroFramework.Controls.MetroLink();
            this.pnl_JVHeaderSeperator = new MetroFramework.Controls.MetroPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.JVTabControl = new MaterialSkin.Controls.MaterialTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.pnl_JVTabSelector = new System.Windows.Forms.Panel();
            this.JVTabSelector = new MaterialSkin.Controls.MaterialTabSelector();
            this.lbl_JVHeaderTitle = new MetroFramework.Controls.MetroLabel();
            this.pnl_ModuleHeader.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.JVTabControl.SuspendLayout();
            this.pnl_JVTabSelector.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_ModuleHeader
            // 
            this.pnl_ModuleHeader.BackColor = System.Drawing.Color.White;
            this.pnl_ModuleHeader.Controls.Add(this.lbl_JVHeaderTitle);
            this.pnl_ModuleHeader.Controls.Add(this.btn_JVHeaderBack);
            this.pnl_ModuleHeader.Controls.Add(this.pnl_JVHeaderSeperator);
            this.pnl_ModuleHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_ModuleHeader.Location = new System.Drawing.Point(0, 0);
            this.pnl_ModuleHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_ModuleHeader.Name = "pnl_ModuleHeader";
            this.pnl_ModuleHeader.Size = new System.Drawing.Size(1329, 60);
            this.pnl_ModuleHeader.TabIndex = 2;
            // 
            // btn_JVHeaderBack
            // 
            this.btn_JVHeaderBack.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_JVHeaderBack.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btn_JVHeaderBack.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btn_JVHeaderBack.Image = ((System.Drawing.Image)(resources.GetObject("btn_JVHeaderBack.Image")));
            this.btn_JVHeaderBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_JVHeaderBack.ImageSize = 40;
            this.btn_JVHeaderBack.Location = new System.Drawing.Point(1215, 6);
            this.btn_JVHeaderBack.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_JVHeaderBack.Name = "btn_JVHeaderBack";
            this.btn_JVHeaderBack.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btn_JVHeaderBack.NoFocusImage")));
            this.btn_JVHeaderBack.Size = new System.Drawing.Size(114, 54);
            this.btn_JVHeaderBack.TabIndex = 5;
            this.btn_JVHeaderBack.Text = "Back";
            this.btn_JVHeaderBack.UseCustomBackColor = true;
            this.btn_JVHeaderBack.UseSelectable = true;
            // 
            // pnl_JVHeaderSeperator
            // 
            this.pnl_JVHeaderSeperator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnl_JVHeaderSeperator.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_JVHeaderSeperator.HorizontalScrollbarBarColor = true;
            this.pnl_JVHeaderSeperator.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_JVHeaderSeperator.HorizontalScrollbarSize = 15;
            this.pnl_JVHeaderSeperator.Location = new System.Drawing.Point(0, 0);
            this.pnl_JVHeaderSeperator.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_JVHeaderSeperator.Name = "pnl_JVHeaderSeperator";
            this.pnl_JVHeaderSeperator.Size = new System.Drawing.Size(1329, 6);
            this.pnl_JVHeaderSeperator.TabIndex = 6;
            this.pnl_JVHeaderSeperator.UseCustomBackColor = true;
            this.pnl_JVHeaderSeperator.VerticalScrollbarBarColor = true;
            this.pnl_JVHeaderSeperator.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_JVHeaderSeperator.VerticalScrollbarSize = 14;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 60);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1329, 678);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.JVTabControl);
            this.panel1.Controls.Add(this.pnl_JVTabSelector);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(41, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1247, 672);
            this.panel1.TabIndex = 0;
            // 
            // JVTabControl
            // 
            this.JVTabControl.Controls.Add(this.tabPage1);
            this.JVTabControl.Depth = 0;
            this.JVTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JVTabControl.Location = new System.Drawing.Point(0, 49);
            this.JVTabControl.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.JVTabControl.MouseState = MaterialSkin.MouseState.HOVER;
            this.JVTabControl.Name = "JVTabControl";
            this.JVTabControl.SelectedIndex = 0;
            this.JVTabControl.Size = new System.Drawing.Size(1247, 623);
            this.JVTabControl.TabIndex = 10;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1239, 597);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // pnl_JVTabSelector
            // 
            this.pnl_JVTabSelector.Controls.Add(this.JVTabSelector);
            this.pnl_JVTabSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_JVTabSelector.Location = new System.Drawing.Point(0, 0);
            this.pnl_JVTabSelector.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_JVTabSelector.Name = "pnl_JVTabSelector";
            this.pnl_JVTabSelector.Size = new System.Drawing.Size(1247, 49);
            this.pnl_JVTabSelector.TabIndex = 8;
            // 
            // JVTabSelector
            // 
            this.JVTabSelector.BaseTabControl = this.JVTabControl;
            this.JVTabSelector.Depth = 0;
            this.JVTabSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JVTabSelector.Location = new System.Drawing.Point(0, 0);
            this.JVTabSelector.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.JVTabSelector.MouseState = MaterialSkin.MouseState.HOVER;
            this.JVTabSelector.Name = "JVTabSelector";
            this.JVTabSelector.Size = new System.Drawing.Size(1247, 49);
            this.JVTabSelector.TabIndex = 8;
            this.JVTabSelector.Text = "materialTabSelector1";
            // 
            // lbl_JVHeaderTitle
            // 
            this.lbl_JVHeaderTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbl_JVHeaderTitle.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lbl_JVHeaderTitle.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lbl_JVHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.lbl_JVHeaderTitle.Location = new System.Drawing.Point(0, 6);
            this.lbl_JVHeaderTitle.Name = "lbl_JVHeaderTitle";
            this.lbl_JVHeaderTitle.Size = new System.Drawing.Size(201, 54);
            this.lbl_JVHeaderTitle.TabIndex = 4;
            this.lbl_JVHeaderTitle.Text = "SALES RECEIPT";
            this.lbl_JVHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_JVHeaderTitle.UseCustomBackColor = true;
            this.lbl_JVHeaderTitle.UseCustomForeColor = true;
            // 
            // pnlSalesReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.pnl_ModuleHeader);
            this.Name = "pnlSalesReceipt";
            this.Size = new System.Drawing.Size(1329, 738);
            this.pnl_ModuleHeader.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.JVTabControl.ResumeLayout(false);
            this.pnl_JVTabSelector.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_ModuleHeader;
        private MetroFramework.Controls.MetroLink btn_JVHeaderBack;
        private MetroFramework.Controls.MetroPanel pnl_JVHeaderSeperator;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_JVTabSelector;
        private MaterialSkin.Controls.MaterialTabSelector JVTabSelector;
        private MaterialSkin.Controls.MaterialTabControl JVTabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private MetroFramework.Controls.MetroLabel lbl_JVHeaderTitle;
    }
}
