namespace SPASv1.Forms.AR
{
    partial class pnlCustomer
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pnlCustomer));
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.CustomerTabControl = new MaterialSkin.Controls.MaterialTabControl();
            this.Tab_Customer = new System.Windows.Forms.TabPage();
            this.pnl_BasicInfo = new System.Windows.Forms.Panel();
            this.lbl_CustomerCode = new MetroFramework.Controls.MetroLabel();
            this.txt_CustomerCode = new MetroFramework.Controls.MetroTextBox();
            this.lbl_CustomerBranch = new MetroFramework.Controls.MetroLabel();
            this.txt_CustomerBranch = new MetroFramework.Controls.MetroTextBox();
            this.lbl_CustomerMN = new MetroFramework.Controls.MetroLabel();
            this.txt_CustomerMN = new MetroFramework.Controls.MetroTextBox();
            this.lbl_CustomerFN = new MetroFramework.Controls.MetroLabel();
            this.txt_CustomerFN = new MetroFramework.Controls.MetroTextBox();
            this.lbl_CustomerLN = new MetroFramework.Controls.MetroLabel();
            this.txt_CustomerLN = new MetroFramework.Controls.MetroTextBox();
            this.lbl_CustomerID = new MetroFramework.Controls.MetroLabel();
            this.txt_CustomerID = new MetroFramework.Controls.MetroTextBox();
            this.lbl_BasicInfoTitle = new System.Windows.Forms.Label();
            this.pnl_CustomerOptions = new System.Windows.Forms.Panel();
            this.btn_CustomerOptSave = new System.Windows.Forms.Button();
            this.btn_CustomerOptDelete = new System.Windows.Forms.Button();
            this.btn_CustomerOptEdit = new System.Windows.Forms.Button();
            this.btn_CustomerOptAdd = new System.Windows.Forms.Button();
            this.btn_CustomerOptSearch = new System.Windows.Forms.Button();
            this.pnl_CustomerTabSelector = new System.Windows.Forms.Panel();
            this.CustomerTabSelector = new MaterialSkin.Controls.MaterialTabSelector();
            this.pnl_Body = new MetroFramework.Controls.MetroPanel();
            this.pnl_CustomerHeader = new MetroFramework.Controls.MetroPanel();
            this.pnl_CustomerHeaderSeperator = new MetroFramework.Controls.MetroPanel();
            this.btn_CustomerHeaderBack = new MetroFramework.Controls.MetroLink();
            this.lbl_CMDMHeaderTitle = new MetroFramework.Controls.MetroLabel();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.CustomerTabControl.SuspendLayout();
            this.Tab_Customer.SuspendLayout();
            this.pnl_BasicInfo.SuspendLayout();
            this.pnl_CustomerOptions.SuspendLayout();
            this.pnl_CustomerTabSelector.SuspendLayout();
            this.pnl_Body.SuspendLayout();
            this.pnl_CustomerHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // CustomerTabControl
            // 
            this.CustomerTabControl.Controls.Add(this.Tab_Customer);
            this.CustomerTabControl.Depth = 0;
            this.CustomerTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CustomerTabControl.Location = new System.Drawing.Point(41, 49);
            this.CustomerTabControl.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.CustomerTabControl.MouseState = MaterialSkin.MouseState.HOVER;
            this.CustomerTabControl.Name = "CustomerTabControl";
            this.CustomerTabControl.SelectedIndex = 0;
            this.CustomerTabControl.Size = new System.Drawing.Size(1247, 627);
            this.CustomerTabControl.TabIndex = 11;
            // 
            // Tab_Customer
            // 
            this.Tab_Customer.Controls.Add(this.pnl_BasicInfo);
            this.Tab_Customer.Controls.Add(this.pnl_CustomerOptions);
            this.Tab_Customer.Location = new System.Drawing.Point(4, 22);
            this.Tab_Customer.Name = "Tab_Customer";
            this.Tab_Customer.Size = new System.Drawing.Size(1239, 601);
            this.Tab_Customer.TabIndex = 0;
            this.Tab_Customer.Text = "Customer Information";
            this.Tab_Customer.UseVisualStyleBackColor = true;
            // 
            // pnl_BasicInfo
            // 
            this.pnl_BasicInfo.Controls.Add(this.lbl_CustomerCode);
            this.pnl_BasicInfo.Controls.Add(this.txt_CustomerCode);
            this.pnl_BasicInfo.Controls.Add(this.lbl_CustomerBranch);
            this.pnl_BasicInfo.Controls.Add(this.txt_CustomerBranch);
            this.pnl_BasicInfo.Controls.Add(this.lbl_CustomerMN);
            this.pnl_BasicInfo.Controls.Add(this.txt_CustomerMN);
            this.pnl_BasicInfo.Controls.Add(this.lbl_CustomerFN);
            this.pnl_BasicInfo.Controls.Add(this.txt_CustomerFN);
            this.pnl_BasicInfo.Controls.Add(this.lbl_CustomerLN);
            this.pnl_BasicInfo.Controls.Add(this.txt_CustomerLN);
            this.pnl_BasicInfo.Controls.Add(this.lbl_CustomerID);
            this.pnl_BasicInfo.Controls.Add(this.txt_CustomerID);
            this.pnl_BasicInfo.Controls.Add(this.lbl_BasicInfoTitle);
            this.pnl_BasicInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_BasicInfo.Location = new System.Drawing.Point(0, 50);
            this.pnl_BasicInfo.Name = "pnl_BasicInfo";
            this.pnl_BasicInfo.Size = new System.Drawing.Size(600, 551);
            this.pnl_BasicInfo.TabIndex = 2;
            // 
            // lbl_CustomerCode
            // 
            this.lbl_CustomerCode.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CustomerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CustomerCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CustomerCode.Location = new System.Drawing.Point(18, 61);
            this.lbl_CustomerCode.Name = "lbl_CustomerCode";
            this.lbl_CustomerCode.Size = new System.Drawing.Size(180, 29);
            this.lbl_CustomerCode.TabIndex = 3;
            this.lbl_CustomerCode.Text = "Company Name :";
            this.lbl_CustomerCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CustomerCode.UseCustomBackColor = true;
            this.lbl_CustomerCode.UseCustomForeColor = true;
            // 
            // txt_CustomerCode
            // 
            this.txt_CustomerCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txt_CustomerCode.CustomButton.Image = null;
            this.txt_CustomerCode.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_CustomerCode.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerCode.CustomButton.Name = "";
            this.txt_CustomerCode.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CustomerCode.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CustomerCode.CustomButton.TabIndex = 1;
            this.txt_CustomerCode.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CustomerCode.CustomButton.UseSelectable = true;
            this.txt_CustomerCode.CustomButton.Visible = false;
            this.txt_CustomerCode.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CustomerCode.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CustomerCode.Lines = new string[0];
            this.txt_CustomerCode.Location = new System.Drawing.Point(197, 61);
            this.txt_CustomerCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerCode.MaxLength = 250;
            this.txt_CustomerCode.Name = "txt_CustomerCode";
            this.txt_CustomerCode.PasswordChar = '\0';
            this.txt_CustomerCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CustomerCode.SelectedText = "";
            this.txt_CustomerCode.SelectionLength = 0;
            this.txt_CustomerCode.SelectionStart = 0;
            this.txt_CustomerCode.ShortcutsEnabled = true;
            this.txt_CustomerCode.Size = new System.Drawing.Size(229, 29);
            this.txt_CustomerCode.TabIndex = 4;
            this.txt_CustomerCode.Tag = "ID";
            this.txt_CustomerCode.UseSelectable = true;
            this.txt_CustomerCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CustomerCode.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lbl_CustomerBranch
            // 
            this.lbl_CustomerBranch.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CustomerBranch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CustomerBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CustomerBranch.Location = new System.Drawing.Point(18, 173);
            this.lbl_CustomerBranch.Name = "lbl_CustomerBranch";
            this.lbl_CustomerBranch.Size = new System.Drawing.Size(180, 29);
            this.lbl_CustomerBranch.TabIndex = 11;
            this.lbl_CustomerBranch.Text = "Department :";
            this.lbl_CustomerBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CustomerBranch.UseCustomBackColor = true;
            this.lbl_CustomerBranch.UseCustomForeColor = true;
            // 
            // txt_CustomerBranch
            // 
            this.txt_CustomerBranch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txt_CustomerBranch.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.txt_CustomerBranch.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_CustomerBranch.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerBranch.CustomButton.Name = "";
            this.txt_CustomerBranch.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CustomerBranch.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CustomerBranch.CustomButton.TabIndex = 1;
            this.txt_CustomerBranch.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CustomerBranch.CustomButton.UseSelectable = true;
            this.txt_CustomerBranch.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CustomerBranch.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CustomerBranch.Lines = new string[0];
            this.txt_CustomerBranch.Location = new System.Drawing.Point(197, 173);
            this.txt_CustomerBranch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerBranch.MaxLength = 32767;
            this.txt_CustomerBranch.Name = "txt_CustomerBranch";
            this.txt_CustomerBranch.PasswordChar = '\0';
            this.txt_CustomerBranch.ReadOnly = true;
            this.txt_CustomerBranch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CustomerBranch.SelectedText = "";
            this.txt_CustomerBranch.SelectionLength = 0;
            this.txt_CustomerBranch.SelectionStart = 0;
            this.txt_CustomerBranch.ShortcutsEnabled = true;
            this.txt_CustomerBranch.ShowButton = true;
            this.txt_CustomerBranch.Size = new System.Drawing.Size(229, 29);
            this.txt_CustomerBranch.TabIndex = 12;
            this.txt_CustomerBranch.Tag = "BRANCH";
            this.txt_CustomerBranch.UseSelectable = true;
            this.txt_CustomerBranch.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CustomerBranch.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt_CustomerBranch.ButtonClick += new MetroFramework.Controls.MetroTextBox.ButClick(this.txt_CustomerBranch_ButtonClick);
            this.txt_CustomerBranch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_CustomerBranch_KeyDown);
            // 
            // lbl_CustomerMN
            // 
            this.lbl_CustomerMN.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CustomerMN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CustomerMN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CustomerMN.Location = new System.Drawing.Point(18, 145);
            this.lbl_CustomerMN.Name = "lbl_CustomerMN";
            this.lbl_CustomerMN.Size = new System.Drawing.Size(180, 29);
            this.lbl_CustomerMN.TabIndex = 9;
            this.lbl_CustomerMN.Text = "Middle Name :";
            this.lbl_CustomerMN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CustomerMN.UseCustomBackColor = true;
            this.lbl_CustomerMN.UseCustomForeColor = true;
            // 
            // txt_CustomerMN
            // 
            this.txt_CustomerMN.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txt_CustomerMN.CustomButton.Image = null;
            this.txt_CustomerMN.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_CustomerMN.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerMN.CustomButton.Name = "";
            this.txt_CustomerMN.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CustomerMN.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CustomerMN.CustomButton.TabIndex = 1;
            this.txt_CustomerMN.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CustomerMN.CustomButton.UseSelectable = true;
            this.txt_CustomerMN.CustomButton.Visible = false;
            this.txt_CustomerMN.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CustomerMN.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CustomerMN.Lines = new string[0];
            this.txt_CustomerMN.Location = new System.Drawing.Point(197, 145);
            this.txt_CustomerMN.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerMN.MaxLength = 32767;
            this.txt_CustomerMN.Name = "txt_CustomerMN";
            this.txt_CustomerMN.PasswordChar = '\0';
            this.txt_CustomerMN.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CustomerMN.SelectedText = "";
            this.txt_CustomerMN.SelectionLength = 0;
            this.txt_CustomerMN.SelectionStart = 0;
            this.txt_CustomerMN.ShortcutsEnabled = true;
            this.txt_CustomerMN.Size = new System.Drawing.Size(229, 29);
            this.txt_CustomerMN.TabIndex = 10;
            this.txt_CustomerMN.Tag = "JVNo";
            this.txt_CustomerMN.UseSelectable = true;
            this.txt_CustomerMN.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CustomerMN.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lbl_CustomerFN
            // 
            this.lbl_CustomerFN.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CustomerFN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CustomerFN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CustomerFN.Location = new System.Drawing.Point(18, 117);
            this.lbl_CustomerFN.Name = "lbl_CustomerFN";
            this.lbl_CustomerFN.Size = new System.Drawing.Size(180, 29);
            this.lbl_CustomerFN.TabIndex = 7;
            this.lbl_CustomerFN.Text = "First Name :";
            this.lbl_CustomerFN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CustomerFN.UseCustomBackColor = true;
            this.lbl_CustomerFN.UseCustomForeColor = true;
            // 
            // txt_CustomerFN
            // 
            this.txt_CustomerFN.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txt_CustomerFN.CustomButton.Image = null;
            this.txt_CustomerFN.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_CustomerFN.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerFN.CustomButton.Name = "";
            this.txt_CustomerFN.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CustomerFN.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CustomerFN.CustomButton.TabIndex = 1;
            this.txt_CustomerFN.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CustomerFN.CustomButton.UseSelectable = true;
            this.txt_CustomerFN.CustomButton.Visible = false;
            this.txt_CustomerFN.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CustomerFN.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CustomerFN.Lines = new string[0];
            this.txt_CustomerFN.Location = new System.Drawing.Point(197, 117);
            this.txt_CustomerFN.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerFN.MaxLength = 32767;
            this.txt_CustomerFN.Name = "txt_CustomerFN";
            this.txt_CustomerFN.PasswordChar = '\0';
            this.txt_CustomerFN.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CustomerFN.SelectedText = "";
            this.txt_CustomerFN.SelectionLength = 0;
            this.txt_CustomerFN.SelectionStart = 0;
            this.txt_CustomerFN.ShortcutsEnabled = true;
            this.txt_CustomerFN.Size = new System.Drawing.Size(229, 29);
            this.txt_CustomerFN.TabIndex = 8;
            this.txt_CustomerFN.Tag = "JVNo";
            this.txt_CustomerFN.UseSelectable = true;
            this.txt_CustomerFN.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CustomerFN.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lbl_CustomerLN
            // 
            this.lbl_CustomerLN.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CustomerLN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CustomerLN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CustomerLN.Location = new System.Drawing.Point(18, 89);
            this.lbl_CustomerLN.Name = "lbl_CustomerLN";
            this.lbl_CustomerLN.Size = new System.Drawing.Size(180, 29);
            this.lbl_CustomerLN.TabIndex = 5;
            this.lbl_CustomerLN.Text = "Last Name :";
            this.lbl_CustomerLN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CustomerLN.UseCustomBackColor = true;
            this.lbl_CustomerLN.UseCustomForeColor = true;
            // 
            // txt_CustomerLN
            // 
            this.txt_CustomerLN.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txt_CustomerLN.CustomButton.Image = null;
            this.txt_CustomerLN.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_CustomerLN.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerLN.CustomButton.Name = "";
            this.txt_CustomerLN.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CustomerLN.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CustomerLN.CustomButton.TabIndex = 1;
            this.txt_CustomerLN.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CustomerLN.CustomButton.UseSelectable = true;
            this.txt_CustomerLN.CustomButton.Visible = false;
            this.txt_CustomerLN.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CustomerLN.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CustomerLN.Lines = new string[0];
            this.txt_CustomerLN.Location = new System.Drawing.Point(197, 89);
            this.txt_CustomerLN.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerLN.MaxLength = 32767;
            this.txt_CustomerLN.Name = "txt_CustomerLN";
            this.txt_CustomerLN.PasswordChar = '\0';
            this.txt_CustomerLN.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CustomerLN.SelectedText = "";
            this.txt_CustomerLN.SelectionLength = 0;
            this.txt_CustomerLN.SelectionStart = 0;
            this.txt_CustomerLN.ShortcutsEnabled = true;
            this.txt_CustomerLN.Size = new System.Drawing.Size(229, 29);
            this.txt_CustomerLN.TabIndex = 6;
            this.txt_CustomerLN.Tag = "JVNo";
            this.txt_CustomerLN.UseSelectable = true;
            this.txt_CustomerLN.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CustomerLN.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lbl_CustomerID
            // 
            this.lbl_CustomerID.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CustomerID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CustomerID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CustomerID.Location = new System.Drawing.Point(18, 33);
            this.lbl_CustomerID.Name = "lbl_CustomerID";
            this.lbl_CustomerID.Size = new System.Drawing.Size(180, 29);
            this.lbl_CustomerID.TabIndex = 1;
            this.lbl_CustomerID.Text = "Customer ID :";
            this.lbl_CustomerID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CustomerID.UseCustomBackColor = true;
            this.lbl_CustomerID.UseCustomForeColor = true;
            // 
            // txt_CustomerID
            // 
            this.txt_CustomerID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            // 
            // 
            // 
            this.txt_CustomerID.CustomButton.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.txt_CustomerID.CustomButton.Location = new System.Drawing.Point(201, 1);
            this.txt_CustomerID.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerID.CustomButton.Name = "";
            this.txt_CustomerID.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CustomerID.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CustomerID.CustomButton.TabIndex = 1;
            this.txt_CustomerID.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CustomerID.CustomButton.UseSelectable = true;
            this.txt_CustomerID.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CustomerID.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CustomerID.Lines = new string[0];
            this.txt_CustomerID.Location = new System.Drawing.Point(197, 33);
            this.txt_CustomerID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CustomerID.MaxLength = 32767;
            this.txt_CustomerID.Name = "txt_CustomerID";
            this.txt_CustomerID.PasswordChar = '\0';
            this.txt_CustomerID.ReadOnly = true;
            this.txt_CustomerID.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CustomerID.SelectedText = "";
            this.txt_CustomerID.SelectionLength = 0;
            this.txt_CustomerID.SelectionStart = 0;
            this.txt_CustomerID.ShortcutsEnabled = true;
            this.txt_CustomerID.ShowButton = true;
            this.txt_CustomerID.Size = new System.Drawing.Size(229, 29);
            this.txt_CustomerID.TabIndex = 2;
            this.txt_CustomerID.Tag = "ID";
            this.txt_CustomerID.UseSelectable = true;
            this.txt_CustomerID.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CustomerID.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txt_CustomerID.ButtonClick += new MetroFramework.Controls.MetroTextBox.ButClick(this.txt_CustomerID_ButtonClick);
            // 
            // lbl_BasicInfoTitle
            // 
            this.lbl_BasicInfoTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_BasicInfoTitle.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_BasicInfoTitle.ForeColor = System.Drawing.Color.OrangeRed;
            this.lbl_BasicInfoTitle.Location = new System.Drawing.Point(0, 0);
            this.lbl_BasicInfoTitle.Name = "lbl_BasicInfoTitle";
            this.lbl_BasicInfoTitle.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.lbl_BasicInfoTitle.Size = new System.Drawing.Size(600, 28);
            this.lbl_BasicInfoTitle.TabIndex = 1;
            this.lbl_BasicInfoTitle.Text = "Basic Information";
            this.lbl_BasicInfoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_CustomerOptions
            // 
            this.pnl_CustomerOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_CustomerOptions.Controls.Add(this.btn_CustomerOptSave);
            this.pnl_CustomerOptions.Controls.Add(this.btn_CustomerOptDelete);
            this.pnl_CustomerOptions.Controls.Add(this.btn_CustomerOptEdit);
            this.pnl_CustomerOptions.Controls.Add(this.btn_CustomerOptAdd);
            this.pnl_CustomerOptions.Controls.Add(this.btn_CustomerOptSearch);
            this.pnl_CustomerOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_CustomerOptions.Location = new System.Drawing.Point(0, 0);
            this.pnl_CustomerOptions.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnl_CustomerOptions.Name = "pnl_CustomerOptions";
            this.pnl_CustomerOptions.Size = new System.Drawing.Size(1239, 50);
            this.pnl_CustomerOptions.TabIndex = 1;
            // 
            // btn_CustomerOptSave
            // 
            this.btn_CustomerOptSave.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CustomerOptSave.FlatAppearance.BorderSize = 0;
            this.btn_CustomerOptSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CustomerOptSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CustomerOptSave.Image = ((System.Drawing.Image)(resources.GetObject("btn_CustomerOptSave.Image")));
            this.btn_CustomerOptSave.Location = new System.Drawing.Point(208, 0);
            this.btn_CustomerOptSave.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_CustomerOptSave.Name = "btn_CustomerOptSave";
            this.btn_CustomerOptSave.Size = new System.Drawing.Size(52, 50);
            this.btn_CustomerOptSave.TabIndex = 4;
            this.btn_CustomerOptSave.UseVisualStyleBackColor = true;
            this.btn_CustomerOptSave.Click += new System.EventHandler(this.btn_CustomerOptSave_Click);
            // 
            // btn_CustomerOptDelete
            // 
            this.btn_CustomerOptDelete.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CustomerOptDelete.FlatAppearance.BorderSize = 0;
            this.btn_CustomerOptDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CustomerOptDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CustomerOptDelete.Image = ((System.Drawing.Image)(resources.GetObject("btn_CustomerOptDelete.Image")));
            this.btn_CustomerOptDelete.Location = new System.Drawing.Point(156, 0);
            this.btn_CustomerOptDelete.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_CustomerOptDelete.Name = "btn_CustomerOptDelete";
            this.btn_CustomerOptDelete.Size = new System.Drawing.Size(52, 50);
            this.btn_CustomerOptDelete.TabIndex = 3;
            this.btn_CustomerOptDelete.UseVisualStyleBackColor = true;
            this.btn_CustomerOptDelete.Click += new System.EventHandler(this.btn_CustomerOptDelete_Click);
            // 
            // btn_CustomerOptEdit
            // 
            this.btn_CustomerOptEdit.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CustomerOptEdit.FlatAppearance.BorderSize = 0;
            this.btn_CustomerOptEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CustomerOptEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CustomerOptEdit.Image = ((System.Drawing.Image)(resources.GetObject("btn_CustomerOptEdit.Image")));
            this.btn_CustomerOptEdit.Location = new System.Drawing.Point(104, 0);
            this.btn_CustomerOptEdit.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_CustomerOptEdit.Name = "btn_CustomerOptEdit";
            this.btn_CustomerOptEdit.Size = new System.Drawing.Size(52, 50);
            this.btn_CustomerOptEdit.TabIndex = 2;
            this.btn_CustomerOptEdit.UseVisualStyleBackColor = true;
            this.btn_CustomerOptEdit.Click += new System.EventHandler(this.btn_CustomerOptEdit_Click);
            // 
            // btn_CustomerOptAdd
            // 
            this.btn_CustomerOptAdd.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CustomerOptAdd.FlatAppearance.BorderSize = 0;
            this.btn_CustomerOptAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CustomerOptAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CustomerOptAdd.Image = ((System.Drawing.Image)(resources.GetObject("btn_CustomerOptAdd.Image")));
            this.btn_CustomerOptAdd.Location = new System.Drawing.Point(52, 0);
            this.btn_CustomerOptAdd.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_CustomerOptAdd.Name = "btn_CustomerOptAdd";
            this.btn_CustomerOptAdd.Size = new System.Drawing.Size(52, 50);
            this.btn_CustomerOptAdd.TabIndex = 1;
            this.btn_CustomerOptAdd.UseVisualStyleBackColor = true;
            this.btn_CustomerOptAdd.Click += new System.EventHandler(this.btn_CustomerOptAdd_Click);
            // 
            // btn_CustomerOptSearch
            // 
            this.btn_CustomerOptSearch.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_CustomerOptSearch.FlatAppearance.BorderSize = 0;
            this.btn_CustomerOptSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_CustomerOptSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CustomerOptSearch.Image = ((System.Drawing.Image)(resources.GetObject("btn_CustomerOptSearch.Image")));
            this.btn_CustomerOptSearch.Location = new System.Drawing.Point(0, 0);
            this.btn_CustomerOptSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_CustomerOptSearch.Name = "btn_CustomerOptSearch";
            this.btn_CustomerOptSearch.Size = new System.Drawing.Size(52, 50);
            this.btn_CustomerOptSearch.TabIndex = 6;
            this.btn_CustomerOptSearch.UseVisualStyleBackColor = true;
            this.btn_CustomerOptSearch.Click += new System.EventHandler(this.btn_CustomerOptSearch_Click);
            // 
            // pnl_CustomerTabSelector
            // 
            this.pnl_CustomerTabSelector.Controls.Add(this.CustomerTabSelector);
            this.pnl_CustomerTabSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_CustomerTabSelector.Location = new System.Drawing.Point(41, 0);
            this.pnl_CustomerTabSelector.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_CustomerTabSelector.Name = "pnl_CustomerTabSelector";
            this.pnl_CustomerTabSelector.Size = new System.Drawing.Size(1247, 49);
            this.pnl_CustomerTabSelector.TabIndex = 10;
            // 
            // CustomerTabSelector
            // 
            this.CustomerTabSelector.BaseTabControl = this.CustomerTabControl;
            this.CustomerTabSelector.Depth = 0;
            this.CustomerTabSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CustomerTabSelector.Location = new System.Drawing.Point(0, 0);
            this.CustomerTabSelector.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.CustomerTabSelector.MouseState = MaterialSkin.MouseState.HOVER;
            this.CustomerTabSelector.Name = "CustomerTabSelector";
            this.CustomerTabSelector.Size = new System.Drawing.Size(1247, 49);
            this.CustomerTabSelector.TabIndex = 8;
            this.CustomerTabSelector.Text = "materialTabSelector1";
            // 
            // pnl_Body
            // 
            this.pnl_Body.Controls.Add(this.CustomerTabControl);
            this.pnl_Body.Controls.Add(this.pnl_CustomerTabSelector);
            this.pnl_Body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Body.HorizontalScrollbarBarColor = true;
            this.pnl_Body.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_Body.HorizontalScrollbarSize = 12;
            this.pnl_Body.Location = new System.Drawing.Point(0, 62);
            this.pnl_Body.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_Body.Name = "pnl_Body";
            this.pnl_Body.Padding = new System.Windows.Forms.Padding(41, 0, 41, 0);
            this.pnl_Body.Size = new System.Drawing.Size(1329, 676);
            this.pnl_Body.TabIndex = 8;
            this.pnl_Body.VerticalScrollbarBarColor = true;
            this.pnl_Body.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_Body.VerticalScrollbarSize = 12;
            // 
            // pnl_CustomerHeader
            // 
            this.pnl_CustomerHeader.BackColor = System.Drawing.Color.White;
            this.pnl_CustomerHeader.Controls.Add(this.pnl_CustomerHeaderSeperator);
            this.pnl_CustomerHeader.Controls.Add(this.btn_CustomerHeaderBack);
            this.pnl_CustomerHeader.Controls.Add(this.lbl_CMDMHeaderTitle);
            this.pnl_CustomerHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_CustomerHeader.HorizontalScrollbarBarColor = true;
            this.pnl_CustomerHeader.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_CustomerHeader.HorizontalScrollbarSize = 12;
            this.pnl_CustomerHeader.Location = new System.Drawing.Point(0, 0);
            this.pnl_CustomerHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_CustomerHeader.Name = "pnl_CustomerHeader";
            this.pnl_CustomerHeader.Size = new System.Drawing.Size(1329, 62);
            this.pnl_CustomerHeader.TabIndex = 7;
            this.pnl_CustomerHeader.UseCustomBackColor = true;
            this.pnl_CustomerHeader.VerticalScrollbarBarColor = true;
            this.pnl_CustomerHeader.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_CustomerHeader.VerticalScrollbarSize = 12;
            // 
            // pnl_CustomerHeaderSeperator
            // 
            this.pnl_CustomerHeaderSeperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_CustomerHeaderSeperator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnl_CustomerHeaderSeperator.HorizontalScrollbarBarColor = true;
            this.pnl_CustomerHeaderSeperator.HorizontalScrollbarHighlightOnWheel = false;
            this.pnl_CustomerHeaderSeperator.HorizontalScrollbarSize = 12;
            this.pnl_CustomerHeaderSeperator.Location = new System.Drawing.Point(3, 4);
            this.pnl_CustomerHeaderSeperator.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_CustomerHeaderSeperator.Name = "pnl_CustomerHeaderSeperator";
            this.pnl_CustomerHeaderSeperator.Size = new System.Drawing.Size(1322, 6);
            this.pnl_CustomerHeaderSeperator.TabIndex = 2;
            this.pnl_CustomerHeaderSeperator.UseCustomBackColor = true;
            this.pnl_CustomerHeaderSeperator.VerticalScrollbarBarColor = true;
            this.pnl_CustomerHeaderSeperator.VerticalScrollbarHighlightOnWheel = false;
            this.pnl_CustomerHeaderSeperator.VerticalScrollbarSize = 12;
            // 
            // btn_CustomerHeaderBack
            // 
            this.btn_CustomerHeaderBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_CustomerHeaderBack.FontSize = MetroFramework.MetroLinkSize.Medium;
            this.btn_CustomerHeaderBack.FontWeight = MetroFramework.MetroLinkWeight.Regular;
            this.btn_CustomerHeaderBack.Image = ((System.Drawing.Image)(resources.GetObject("btn_CustomerHeaderBack.Image")));
            this.btn_CustomerHeaderBack.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_CustomerHeaderBack.ImageSize = 40;
            this.btn_CustomerHeaderBack.Location = new System.Drawing.Point(1211, 7);
            this.btn_CustomerHeaderBack.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_CustomerHeaderBack.Name = "btn_CustomerHeaderBack";
            this.btn_CustomerHeaderBack.NoFocusImage = ((System.Drawing.Image)(resources.GetObject("btn_CustomerHeaderBack.NoFocusImage")));
            this.btn_CustomerHeaderBack.Size = new System.Drawing.Size(114, 52);
            this.btn_CustomerHeaderBack.TabIndex = 4;
            this.btn_CustomerHeaderBack.Text = "Back";
            this.btn_CustomerHeaderBack.UseCustomBackColor = true;
            this.btn_CustomerHeaderBack.UseSelectable = true;
            this.btn_CustomerHeaderBack.Click += new System.EventHandler(this.btn_CustomerHeaderBack_Click);
            // 
            // lbl_CMDMHeaderTitle
            // 
            this.lbl_CMDMHeaderTitle.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lbl_CMDMHeaderTitle.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lbl_CMDMHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(34)))), ((int)(((byte)(34)))));
            this.lbl_CMDMHeaderTitle.Location = new System.Drawing.Point(21, 7);
            this.lbl_CMDMHeaderTitle.Name = "lbl_CMDMHeaderTitle";
            this.lbl_CMDMHeaderTitle.Size = new System.Drawing.Size(254, 52);
            this.lbl_CMDMHeaderTitle.TabIndex = 3;
            this.lbl_CMDMHeaderTitle.Text = "CUSTOMER";
            this.lbl_CMDMHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CMDMHeaderTitle.UseCustomBackColor = true;
            this.lbl_CMDMHeaderTitle.UseCustomForeColor = true;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // pnlCustomer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnl_Body);
            this.Controls.Add(this.pnl_CustomerHeader);
            this.Name = "pnlCustomer";
            this.Size = new System.Drawing.Size(1329, 738);
            this.Load += new System.EventHandler(this.pnlCustomer_Load);
            this.CustomerTabControl.ResumeLayout(false);
            this.Tab_Customer.ResumeLayout(false);
            this.pnl_BasicInfo.ResumeLayout(false);
            this.pnl_CustomerOptions.ResumeLayout(false);
            this.pnl_CustomerTabSelector.ResumeLayout(false);
            this.pnl_Body.ResumeLayout(false);
            this.pnl_CustomerHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnl_Body;
        private MetroFramework.Controls.MetroPanel pnl_CustomerHeader;
        private MetroFramework.Controls.MetroPanel pnl_CustomerHeaderSeperator;
        private MetroFramework.Controls.MetroLink btn_CustomerHeaderBack;
        private MetroFramework.Controls.MetroLabel lbl_CMDMHeaderTitle;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.Windows.Forms.Panel pnl_CustomerTabSelector;
        private MaterialSkin.Controls.MaterialTabSelector CustomerTabSelector;
        private MaterialSkin.Controls.MaterialTabControl CustomerTabControl;
        private System.Windows.Forms.TabPage Tab_Customer;
        private System.Windows.Forms.Panel pnl_CustomerOptions;
        private System.Windows.Forms.Button btn_CustomerOptSave;
        private System.Windows.Forms.Button btn_CustomerOptDelete;
        private System.Windows.Forms.Button btn_CustomerOptEdit;
        private System.Windows.Forms.Button btn_CustomerOptAdd;
        private System.Windows.Forms.Panel pnl_BasicInfo;
        private System.Windows.Forms.Label lbl_BasicInfoTitle;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private MetroFramework.Controls.MetroLabel lbl_CustomerID;
        private MetroFramework.Controls.MetroTextBox txt_CustomerID;
        private MetroFramework.Controls.MetroLabel lbl_CustomerMN;
        private MetroFramework.Controls.MetroTextBox txt_CustomerMN;
        private MetroFramework.Controls.MetroLabel lbl_CustomerFN;
        private MetroFramework.Controls.MetroTextBox txt_CustomerFN;
        private MetroFramework.Controls.MetroLabel lbl_CustomerLN;
        private MetroFramework.Controls.MetroTextBox txt_CustomerLN;
        private MetroFramework.Controls.MetroLabel lbl_CustomerBranch;
        private MetroFramework.Controls.MetroTextBox txt_CustomerBranch;
        private System.Windows.Forms.Button btn_CustomerOptSearch;
        private MetroFramework.Controls.MetroLabel lbl_CustomerCode;
        private MetroFramework.Controls.MetroTextBox txt_CustomerCode;
    }
}
