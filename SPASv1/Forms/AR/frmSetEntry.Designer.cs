namespace SPASv1.Forms.AR
{
    partial class frmSetEntry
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSetEntry));
            this.pnl_Body = new System.Windows.Forms.Panel();
            this.pnl_Input = new System.Windows.Forms.Panel();
            this.btn_AddHF = new System.Windows.Forms.Button();
            this.txt_HandlingFeeCode = new MetroFramework.Controls.MetroTextBox();
            this.txt_HandlingFee = new MetroFramework.Controls.MetroTextBox();
            this.txt_CreditCode = new MetroFramework.Controls.MetroTextBox();
            this.cmb_Credit = new System.Windows.Forms.ComboBox();
            this.txt_DebitCode = new MetroFramework.Controls.MetroTextBox();
            this.cmb_Debit = new System.Windows.Forms.ComboBox();
            this.txt_EntryDesc = new MetroFramework.Controls.MetroTextBox();
            this.cmb_CMDMType = new System.Windows.Forms.ComboBox();
            this.txt_EntryCode = new MetroFramework.Controls.MetroTextBox();
            this.lbl_HandlingFeeCode = new MetroFramework.Controls.MetroLabel();
            this.lbl_HandlingFee = new MetroFramework.Controls.MetroLabel();
            this.lbl_CreditCode = new MetroFramework.Controls.MetroLabel();
            this.lbl_Credit = new MetroFramework.Controls.MetroLabel();
            this.lbl_DebitCode = new MetroFramework.Controls.MetroLabel();
            this.lbl_Debit = new MetroFramework.Controls.MetroLabel();
            this.lbl_EntryDesc = new MetroFramework.Controls.MetroLabel();
            this.lbl_CMDMType = new MetroFramework.Controls.MetroLabel();
            this.lbl_EntryCode = new MetroFramework.Controls.MetroLabel();
            this.border_Credit = new MetroFramework.Controls.MetroLabel();
            this.border_Debit = new MetroFramework.Controls.MetroLabel();
            this.border_CMDMType = new MetroFramework.Controls.MetroLabel();
            this.pnl_Options = new System.Windows.Forms.Panel();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.btn_New = new System.Windows.Forms.Button();
            this.btn_Search = new System.Windows.Forms.Button();
            this.pnl_Title = new System.Windows.Forms.Panel();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.btn_Close = new System.Windows.Forms.Button();
            this.metroToolTip1 = new MetroFramework.Components.MetroToolTip();
            this.metroStyleManager1 = new MetroFramework.Components.MetroStyleManager(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.pnl_Body.SuspendLayout();
            this.pnl_Input.SuspendLayout();
            this.pnl_Options.SuspendLayout();
            this.pnl_Title.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_Body
            // 
            this.pnl_Body.BackColor = System.Drawing.Color.White;
            this.pnl_Body.Controls.Add(this.pnl_Input);
            this.pnl_Body.Controls.Add(this.pnl_Options);
            this.pnl_Body.Controls.Add(this.pnl_Title);
            this.pnl_Body.Location = new System.Drawing.Point(2, 2);
            this.pnl_Body.Name = "pnl_Body";
            this.pnl_Body.Size = new System.Drawing.Size(384, 405);
            this.pnl_Body.TabIndex = 0;
            // 
            // pnl_Input
            // 
            this.pnl_Input.Controls.Add(this.btn_AddHF);
            this.pnl_Input.Controls.Add(this.txt_HandlingFeeCode);
            this.pnl_Input.Controls.Add(this.txt_HandlingFee);
            this.pnl_Input.Controls.Add(this.txt_CreditCode);
            this.pnl_Input.Controls.Add(this.cmb_Credit);
            this.pnl_Input.Controls.Add(this.txt_DebitCode);
            this.pnl_Input.Controls.Add(this.cmb_Debit);
            this.pnl_Input.Controls.Add(this.txt_EntryDesc);
            this.pnl_Input.Controls.Add(this.cmb_CMDMType);
            this.pnl_Input.Controls.Add(this.txt_EntryCode);
            this.pnl_Input.Controls.Add(this.lbl_HandlingFeeCode);
            this.pnl_Input.Controls.Add(this.lbl_HandlingFee);
            this.pnl_Input.Controls.Add(this.lbl_CreditCode);
            this.pnl_Input.Controls.Add(this.lbl_Credit);
            this.pnl_Input.Controls.Add(this.lbl_DebitCode);
            this.pnl_Input.Controls.Add(this.lbl_Debit);
            this.pnl_Input.Controls.Add(this.lbl_EntryDesc);
            this.pnl_Input.Controls.Add(this.lbl_CMDMType);
            this.pnl_Input.Controls.Add(this.lbl_EntryCode);
            this.pnl_Input.Controls.Add(this.border_Credit);
            this.pnl_Input.Controls.Add(this.border_Debit);
            this.pnl_Input.Controls.Add(this.border_CMDMType);
            this.pnl_Input.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Input.Location = new System.Drawing.Point(0, 85);
            this.pnl_Input.Name = "pnl_Input";
            this.pnl_Input.Size = new System.Drawing.Size(384, 320);
            this.pnl_Input.TabIndex = 3;
            // 
            // btn_AddHF
            // 
            this.btn_AddHF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(135)))), ((int)(((byte)(77)))));
            this.btn_AddHF.FlatAppearance.BorderSize = 0;
            this.btn_AddHF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AddHF.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_AddHF.ForeColor = System.Drawing.Color.White;
            this.btn_AddHF.Location = new System.Drawing.Point(9, 272);
            this.btn_AddHF.Name = "btn_AddHF";
            this.btn_AddHF.Size = new System.Drawing.Size(364, 40);
            this.btn_AddHF.TabIndex = 22;
            this.btn_AddHF.Text = "Add Handling Fee";
            this.btn_AddHF.UseVisualStyleBackColor = false;
            this.btn_AddHF.Click += new System.EventHandler(this.btn_AddHF_Click);
            // 
            // txt_HandlingFeeCode
            // 
            // 
            // 
            // 
            this.txt_HandlingFeeCode.CustomButton.Image = null;
            this.txt_HandlingFeeCode.CustomButton.Location = new System.Drawing.Point(172, 1);
            this.txt_HandlingFeeCode.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_HandlingFeeCode.CustomButton.Name = "";
            this.txt_HandlingFeeCode.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_HandlingFeeCode.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_HandlingFeeCode.CustomButton.TabIndex = 1;
            this.txt_HandlingFeeCode.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_HandlingFeeCode.CustomButton.UseSelectable = true;
            this.txt_HandlingFeeCode.CustomButton.Visible = false;
            this.txt_HandlingFeeCode.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_HandlingFeeCode.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_HandlingFeeCode.Lines = new string[0];
            this.txt_HandlingFeeCode.Location = new System.Drawing.Point(174, 235);
            this.txt_HandlingFeeCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_HandlingFeeCode.MaxLength = 32767;
            this.txt_HandlingFeeCode.Name = "txt_HandlingFeeCode";
            this.txt_HandlingFeeCode.PasswordChar = '\0';
            this.txt_HandlingFeeCode.ReadOnly = true;
            this.txt_HandlingFeeCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_HandlingFeeCode.SelectedText = "";
            this.txt_HandlingFeeCode.SelectionLength = 0;
            this.txt_HandlingFeeCode.SelectionStart = 0;
            this.txt_HandlingFeeCode.ShortcutsEnabled = true;
            this.txt_HandlingFeeCode.Size = new System.Drawing.Size(200, 29);
            this.txt_HandlingFeeCode.TabIndex = 21;
            this.txt_HandlingFeeCode.TabStop = false;
            this.txt_HandlingFeeCode.UseSelectable = true;
            this.txt_HandlingFeeCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_HandlingFeeCode.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txt_HandlingFee
            // 
            // 
            // 
            // 
            this.txt_HandlingFee.CustomButton.Image = null;
            this.txt_HandlingFee.CustomButton.Location = new System.Drawing.Point(172, 1);
            this.txt_HandlingFee.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_HandlingFee.CustomButton.Name = "";
            this.txt_HandlingFee.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_HandlingFee.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_HandlingFee.CustomButton.TabIndex = 1;
            this.txt_HandlingFee.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_HandlingFee.CustomButton.UseSelectable = true;
            this.txt_HandlingFee.CustomButton.Visible = false;
            this.txt_HandlingFee.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_HandlingFee.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_HandlingFee.Lines = new string[0];
            this.txt_HandlingFee.Location = new System.Drawing.Point(174, 207);
            this.txt_HandlingFee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_HandlingFee.MaxLength = 32767;
            this.txt_HandlingFee.Name = "txt_HandlingFee";
            this.txt_HandlingFee.PasswordChar = '\0';
            this.txt_HandlingFee.ReadOnly = true;
            this.txt_HandlingFee.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_HandlingFee.SelectedText = "";
            this.txt_HandlingFee.SelectionLength = 0;
            this.txt_HandlingFee.SelectionStart = 0;
            this.txt_HandlingFee.ShortcutsEnabled = true;
            this.txt_HandlingFee.Size = new System.Drawing.Size(200, 29);
            this.txt_HandlingFee.TabIndex = 20;
            this.txt_HandlingFee.TabStop = false;
            this.txt_HandlingFee.UseSelectable = true;
            this.txt_HandlingFee.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_HandlingFee.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txt_CreditCode
            // 
            // 
            // 
            // 
            this.txt_CreditCode.CustomButton.Image = null;
            this.txt_CreditCode.CustomButton.Location = new System.Drawing.Point(172, 1);
            this.txt_CreditCode.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CreditCode.CustomButton.Name = "";
            this.txt_CreditCode.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_CreditCode.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_CreditCode.CustomButton.TabIndex = 1;
            this.txt_CreditCode.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_CreditCode.CustomButton.UseSelectable = true;
            this.txt_CreditCode.CustomButton.Visible = false;
            this.txt_CreditCode.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_CreditCode.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_CreditCode.Lines = new string[0];
            this.txt_CreditCode.Location = new System.Drawing.Point(174, 179);
            this.txt_CreditCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_CreditCode.MaxLength = 32767;
            this.txt_CreditCode.Name = "txt_CreditCode";
            this.txt_CreditCode.PasswordChar = '\0';
            this.txt_CreditCode.ReadOnly = true;
            this.txt_CreditCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_CreditCode.SelectedText = "";
            this.txt_CreditCode.SelectionLength = 0;
            this.txt_CreditCode.SelectionStart = 0;
            this.txt_CreditCode.ShortcutsEnabled = true;
            this.txt_CreditCode.Size = new System.Drawing.Size(200, 29);
            this.txt_CreditCode.TabIndex = 19;
            this.txt_CreditCode.TabStop = false;
            this.txt_CreditCode.UseSelectable = true;
            this.txt_CreditCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_CreditCode.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // cmb_Credit
            // 
            this.cmb_Credit.DropDownWidth = 225;
            this.cmb_Credit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_Credit.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Credit.FormattingEnabled = true;
            this.cmb_Credit.IntegralHeight = false;
            this.cmb_Credit.ItemHeight = 17;
            this.cmb_Credit.Location = new System.Drawing.Point(176, 153);
            this.cmb_Credit.MaxDropDownItems = 10;
            this.cmb_Credit.Name = "cmb_Credit";
            this.cmb_Credit.Size = new System.Drawing.Size(195, 25);
            this.cmb_Credit.TabIndex = 18;
            this.cmb_Credit.SelectedIndexChanged += new System.EventHandler(this.cmb_Credit_SelectedIndexChanged);
            // 
            // txt_DebitCode
            // 
            // 
            // 
            // 
            this.txt_DebitCode.CustomButton.Image = null;
            this.txt_DebitCode.CustomButton.Location = new System.Drawing.Point(172, 1);
            this.txt_DebitCode.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_DebitCode.CustomButton.Name = "";
            this.txt_DebitCode.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_DebitCode.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_DebitCode.CustomButton.TabIndex = 1;
            this.txt_DebitCode.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_DebitCode.CustomButton.UseSelectable = true;
            this.txt_DebitCode.CustomButton.Visible = false;
            this.txt_DebitCode.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_DebitCode.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_DebitCode.Lines = new string[0];
            this.txt_DebitCode.Location = new System.Drawing.Point(174, 123);
            this.txt_DebitCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_DebitCode.MaxLength = 32767;
            this.txt_DebitCode.Name = "txt_DebitCode";
            this.txt_DebitCode.PasswordChar = '\0';
            this.txt_DebitCode.ReadOnly = true;
            this.txt_DebitCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_DebitCode.SelectedText = "";
            this.txt_DebitCode.SelectionLength = 0;
            this.txt_DebitCode.SelectionStart = 0;
            this.txt_DebitCode.ShortcutsEnabled = true;
            this.txt_DebitCode.Size = new System.Drawing.Size(200, 29);
            this.txt_DebitCode.TabIndex = 17;
            this.txt_DebitCode.TabStop = false;
            this.txt_DebitCode.UseSelectable = true;
            this.txt_DebitCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_DebitCode.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // cmb_Debit
            // 
            this.cmb_Debit.DropDownWidth = 225;
            this.cmb_Debit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_Debit.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Debit.FormattingEnabled = true;
            this.cmb_Debit.IntegralHeight = false;
            this.cmb_Debit.ItemHeight = 17;
            this.cmb_Debit.Location = new System.Drawing.Point(176, 97);
            this.cmb_Debit.MaxDropDownItems = 10;
            this.cmb_Debit.Name = "cmb_Debit";
            this.cmb_Debit.Size = new System.Drawing.Size(195, 25);
            this.cmb_Debit.TabIndex = 16;
            this.cmb_Debit.SelectedIndexChanged += new System.EventHandler(this.cmb_Debit_SelectedIndexChanged);
            // 
            // txt_EntryDesc
            // 
            // 
            // 
            // 
            this.txt_EntryDesc.CustomButton.Image = null;
            this.txt_EntryDesc.CustomButton.Location = new System.Drawing.Point(172, 1);
            this.txt_EntryDesc.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_EntryDesc.CustomButton.Name = "";
            this.txt_EntryDesc.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_EntryDesc.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_EntryDesc.CustomButton.TabIndex = 1;
            this.txt_EntryDesc.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_EntryDesc.CustomButton.UseSelectable = true;
            this.txt_EntryDesc.CustomButton.Visible = false;
            this.txt_EntryDesc.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_EntryDesc.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_EntryDesc.Lines = new string[0];
            this.txt_EntryDesc.Location = new System.Drawing.Point(174, 67);
            this.txt_EntryDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_EntryDesc.MaxLength = 32767;
            this.txt_EntryDesc.Name = "txt_EntryDesc";
            this.txt_EntryDesc.PasswordChar = '\0';
            this.txt_EntryDesc.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_EntryDesc.SelectedText = "";
            this.txt_EntryDesc.SelectionLength = 0;
            this.txt_EntryDesc.SelectionStart = 0;
            this.txt_EntryDesc.ShortcutsEnabled = true;
            this.txt_EntryDesc.Size = new System.Drawing.Size(200, 29);
            this.txt_EntryDesc.TabIndex = 15;
            this.txt_EntryDesc.UseSelectable = true;
            this.txt_EntryDesc.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_EntryDesc.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // cmb_CMDMType
            // 
            this.cmb_CMDMType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_CMDMType.DropDownWidth = 193;
            this.cmb_CMDMType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_CMDMType.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_CMDMType.FormattingEnabled = true;
            this.cmb_CMDMType.IntegralHeight = false;
            this.cmb_CMDMType.ItemHeight = 17;
            this.cmb_CMDMType.Location = new System.Drawing.Point(176, 41);
            this.cmb_CMDMType.MaxDropDownItems = 10;
            this.cmb_CMDMType.Name = "cmb_CMDMType";
            this.cmb_CMDMType.Size = new System.Drawing.Size(195, 25);
            this.cmb_CMDMType.TabIndex = 14;
            // 
            // txt_EntryCode
            // 
            // 
            // 
            // 
            this.txt_EntryCode.CustomButton.Image = null;
            this.txt_EntryCode.CustomButton.Location = new System.Drawing.Point(172, 1);
            this.txt_EntryCode.CustomButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_EntryCode.CustomButton.Name = "";
            this.txt_EntryCode.CustomButton.Size = new System.Drawing.Size(27, 27);
            this.txt_EntryCode.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txt_EntryCode.CustomButton.TabIndex = 1;
            this.txt_EntryCode.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txt_EntryCode.CustomButton.UseSelectable = true;
            this.txt_EntryCode.CustomButton.Visible = false;
            this.txt_EntryCode.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txt_EntryCode.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            this.txt_EntryCode.Lines = new string[0];
            this.txt_EntryCode.Location = new System.Drawing.Point(174, 11);
            this.txt_EntryCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt_EntryCode.MaxLength = 32767;
            this.txt_EntryCode.Name = "txt_EntryCode";
            this.txt_EntryCode.PasswordChar = '\0';
            this.txt_EntryCode.ReadOnly = true;
            this.txt_EntryCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txt_EntryCode.SelectedText = "";
            this.txt_EntryCode.SelectionLength = 0;
            this.txt_EntryCode.SelectionStart = 0;
            this.txt_EntryCode.ShortcutsEnabled = true;
            this.txt_EntryCode.Size = new System.Drawing.Size(200, 29);
            this.txt_EntryCode.TabIndex = 13;
            this.txt_EntryCode.TabStop = false;
            this.txt_EntryCode.UseSelectable = true;
            this.txt_EntryCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txt_EntryCode.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lbl_HandlingFeeCode
            // 
            this.lbl_HandlingFeeCode.BackColor = System.Drawing.Color.Transparent;
            this.lbl_HandlingFeeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_HandlingFeeCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_HandlingFeeCode.Location = new System.Drawing.Point(10, 235);
            this.lbl_HandlingFeeCode.Name = "lbl_HandlingFeeCode";
            this.lbl_HandlingFeeCode.Size = new System.Drawing.Size(165, 29);
            this.lbl_HandlingFeeCode.TabIndex = 12;
            this.lbl_HandlingFeeCode.Text = "Account Code :";
            this.lbl_HandlingFeeCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_HandlingFeeCode.UseCustomBackColor = true;
            this.lbl_HandlingFeeCode.UseCustomForeColor = true;
            // 
            // lbl_HandlingFee
            // 
            this.lbl_HandlingFee.BackColor = System.Drawing.Color.Transparent;
            this.lbl_HandlingFee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_HandlingFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_HandlingFee.Location = new System.Drawing.Point(10, 207);
            this.lbl_HandlingFee.Name = "lbl_HandlingFee";
            this.lbl_HandlingFee.Size = new System.Drawing.Size(165, 29);
            this.lbl_HandlingFee.TabIndex = 11;
            this.lbl_HandlingFee.Text = "Handling Fee :";
            this.lbl_HandlingFee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_HandlingFee.UseCustomBackColor = true;
            this.lbl_HandlingFee.UseCustomForeColor = true;
            // 
            // lbl_CreditCode
            // 
            this.lbl_CreditCode.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CreditCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CreditCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CreditCode.Location = new System.Drawing.Point(10, 179);
            this.lbl_CreditCode.Name = "lbl_CreditCode";
            this.lbl_CreditCode.Size = new System.Drawing.Size(165, 29);
            this.lbl_CreditCode.TabIndex = 10;
            this.lbl_CreditCode.Text = "Account Code :";
            this.lbl_CreditCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CreditCode.UseCustomBackColor = true;
            this.lbl_CreditCode.UseCustomForeColor = true;
            // 
            // lbl_Credit
            // 
            this.lbl_Credit.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Credit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Credit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Credit.Location = new System.Drawing.Point(10, 151);
            this.lbl_Credit.Name = "lbl_Credit";
            this.lbl_Credit.Size = new System.Drawing.Size(165, 29);
            this.lbl_Credit.TabIndex = 9;
            this.lbl_Credit.Text = "Credit :";
            this.lbl_Credit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Credit.UseCustomBackColor = true;
            this.lbl_Credit.UseCustomForeColor = true;
            // 
            // lbl_DebitCode
            // 
            this.lbl_DebitCode.BackColor = System.Drawing.Color.Transparent;
            this.lbl_DebitCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_DebitCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_DebitCode.Location = new System.Drawing.Point(10, 123);
            this.lbl_DebitCode.Name = "lbl_DebitCode";
            this.lbl_DebitCode.Size = new System.Drawing.Size(165, 29);
            this.lbl_DebitCode.TabIndex = 8;
            this.lbl_DebitCode.Text = "Account Code :";
            this.lbl_DebitCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_DebitCode.UseCustomBackColor = true;
            this.lbl_DebitCode.UseCustomForeColor = true;
            // 
            // lbl_Debit
            // 
            this.lbl_Debit.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Debit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Debit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Debit.Location = new System.Drawing.Point(10, 95);
            this.lbl_Debit.Name = "lbl_Debit";
            this.lbl_Debit.Size = new System.Drawing.Size(165, 29);
            this.lbl_Debit.TabIndex = 7;
            this.lbl_Debit.Text = "Debit :";
            this.lbl_Debit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Debit.UseCustomBackColor = true;
            this.lbl_Debit.UseCustomForeColor = true;
            // 
            // lbl_EntryDesc
            // 
            this.lbl_EntryDesc.BackColor = System.Drawing.Color.Transparent;
            this.lbl_EntryDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_EntryDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_EntryDesc.Location = new System.Drawing.Point(10, 67);
            this.lbl_EntryDesc.Name = "lbl_EntryDesc";
            this.lbl_EntryDesc.Size = new System.Drawing.Size(165, 29);
            this.lbl_EntryDesc.TabIndex = 6;
            this.lbl_EntryDesc.Text = "Description :";
            this.lbl_EntryDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_EntryDesc.UseCustomBackColor = true;
            this.lbl_EntryDesc.UseCustomForeColor = true;
            // 
            // lbl_CMDMType
            // 
            this.lbl_CMDMType.BackColor = System.Drawing.Color.Transparent;
            this.lbl_CMDMType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_CMDMType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_CMDMType.Location = new System.Drawing.Point(10, 39);
            this.lbl_CMDMType.Name = "lbl_CMDMType";
            this.lbl_CMDMType.Size = new System.Drawing.Size(165, 29);
            this.lbl_CMDMType.TabIndex = 5;
            this.lbl_CMDMType.Text = "CMDM Type :";
            this.lbl_CMDMType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_CMDMType.UseCustomBackColor = true;
            this.lbl_CMDMType.UseCustomForeColor = true;
            // 
            // lbl_EntryCode
            // 
            this.lbl_EntryCode.BackColor = System.Drawing.Color.Transparent;
            this.lbl_EntryCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_EntryCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_EntryCode.Location = new System.Drawing.Point(10, 11);
            this.lbl_EntryCode.Name = "lbl_EntryCode";
            this.lbl_EntryCode.Size = new System.Drawing.Size(165, 29);
            this.lbl_EntryCode.TabIndex = 4;
            this.lbl_EntryCode.Text = "Default Entry Code :";
            this.lbl_EntryCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_EntryCode.UseCustomBackColor = true;
            this.lbl_EntryCode.UseCustomForeColor = true;
            // 
            // border_Credit
            // 
            this.border_Credit.BackColor = System.Drawing.Color.Transparent;
            this.border_Credit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.border_Credit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.border_Credit.Location = new System.Drawing.Point(173, 151);
            this.border_Credit.Name = "border_Credit";
            this.border_Credit.Size = new System.Drawing.Size(200, 29);
            this.border_Credit.TabIndex = 2;
            this.border_Credit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.border_Credit.UseCustomBackColor = true;
            this.border_Credit.UseCustomForeColor = true;
            // 
            // border_Debit
            // 
            this.border_Debit.BackColor = System.Drawing.Color.Transparent;
            this.border_Debit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.border_Debit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.border_Debit.Location = new System.Drawing.Point(173, 95);
            this.border_Debit.Name = "border_Debit";
            this.border_Debit.Size = new System.Drawing.Size(200, 29);
            this.border_Debit.TabIndex = 1;
            this.border_Debit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.border_Debit.UseCustomBackColor = true;
            this.border_Debit.UseCustomForeColor = true;
            // 
            // border_CMDMType
            // 
            this.border_CMDMType.BackColor = System.Drawing.Color.Transparent;
            this.border_CMDMType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.border_CMDMType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.border_CMDMType.Location = new System.Drawing.Point(173, 39);
            this.border_CMDMType.Name = "border_CMDMType";
            this.border_CMDMType.Size = new System.Drawing.Size(200, 29);
            this.border_CMDMType.TabIndex = 0;
            this.border_CMDMType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.border_CMDMType.UseCustomBackColor = true;
            this.border_CMDMType.UseCustomForeColor = true;
            // 
            // pnl_Options
            // 
            this.pnl_Options.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.pnl_Options.Controls.Add(this.btn_Save);
            this.pnl_Options.Controls.Add(this.btn_Delete);
            this.pnl_Options.Controls.Add(this.btn_Edit);
            this.pnl_Options.Controls.Add(this.btn_New);
            this.pnl_Options.Controls.Add(this.btn_Search);
            this.pnl_Options.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Options.Location = new System.Drawing.Point(0, 35);
            this.pnl_Options.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnl_Options.Name = "pnl_Options";
            this.pnl_Options.Size = new System.Drawing.Size(384, 50);
            this.pnl_Options.TabIndex = 2;
            // 
            // btn_Save
            // 
            this.btn_Save.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Save.FlatAppearance.BorderSize = 0;
            this.btn_Save.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Image = ((System.Drawing.Image)(resources.GetObject("btn_Save.Image")));
            this.btn_Save.Location = new System.Drawing.Point(208, 0);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(52, 50);
            this.btn_Save.TabIndex = 5;
            this.metroToolTip1.SetToolTip(this.btn_Save, "Save");
            this.btn_Save.UseVisualStyleBackColor = true;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Delete
            // 
            this.btn_Delete.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Delete.FlatAppearance.BorderSize = 0;
            this.btn_Delete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Delete.Image = ((System.Drawing.Image)(resources.GetObject("btn_Delete.Image")));
            this.btn_Delete.Location = new System.Drawing.Point(156, 0);
            this.btn_Delete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(52, 50);
            this.btn_Delete.TabIndex = 4;
            this.metroToolTip1.SetToolTip(this.btn_Delete, "Delete");
            this.btn_Delete.UseVisualStyleBackColor = true;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Edit.FlatAppearance.BorderSize = 0;
            this.btn_Edit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_Edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Edit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Edit.Image")));
            this.btn_Edit.Location = new System.Drawing.Point(104, 0);
            this.btn_Edit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(52, 50);
            this.btn_Edit.TabIndex = 3;
            this.metroToolTip1.SetToolTip(this.btn_Edit, "Edit");
            this.btn_Edit.UseVisualStyleBackColor = true;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_New
            // 
            this.btn_New.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_New.FlatAppearance.BorderSize = 0;
            this.btn_New.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_New.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_New.Image = ((System.Drawing.Image)(resources.GetObject("btn_New.Image")));
            this.btn_New.Location = new System.Drawing.Point(52, 0);
            this.btn_New.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_New.Name = "btn_New";
            this.btn_New.Size = new System.Drawing.Size(52, 50);
            this.btn_New.TabIndex = 2;
            this.metroToolTip1.SetToolTip(this.btn_New, "New");
            this.btn_New.UseVisualStyleBackColor = true;
            this.btn_New.Click += new System.EventHandler(this.btn_New_Click);
            // 
            // btn_Search
            // 
            this.btn_Search.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_Search.FlatAppearance.BorderSize = 0;
            this.btn_Search.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_Search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Search.Image = ((System.Drawing.Image)(resources.GetObject("btn_Search.Image")));
            this.btn_Search.Location = new System.Drawing.Point(0, 0);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(52, 50);
            this.btn_Search.TabIndex = 1;
            this.metroToolTip1.SetToolTip(this.btn_Search, "Look Up");
            this.btn_Search.UseVisualStyleBackColor = true;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // pnl_Title
            // 
            this.pnl_Title.Controls.Add(this.lbl_Title);
            this.pnl_Title.Controls.Add(this.btn_Close);
            this.pnl_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Title.Location = new System.Drawing.Point(0, 0);
            this.pnl_Title.Name = "pnl_Title";
            this.pnl_Title.Size = new System.Drawing.Size(384, 35);
            this.pnl_Title.TabIndex = 1;
            // 
            // lbl_Title
            // 
            this.lbl_Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.Black;
            this.lbl_Title.Location = new System.Drawing.Point(0, 0);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Title.Size = new System.Drawing.Size(344, 35);
            this.lbl_Title.TabIndex = 1;
            this.lbl_Title.Text = "Set Default Entry";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Close
            // 
            this.btn_Close.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Close.FlatAppearance.BorderSize = 0;
            this.btn_Close.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Image = ((System.Drawing.Image)(resources.GetObject("btn_Close.Image")));
            this.btn_Close.Location = new System.Drawing.Point(344, 0);
            this.btn_Close.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(40, 35);
            this.btn_Close.TabIndex = 2;
            this.btn_Close.UseVisualStyleBackColor = true;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // metroToolTip1
            // 
            this.metroToolTip1.Style = MetroFramework.MetroColorStyle.Black;
            this.metroToolTip1.StyleManager = null;
            this.metroToolTip1.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // metroStyleManager1
            // 
            this.metroStyleManager1.Owner = this;
            this.metroStyleManager1.Style = MetroFramework.MetroColorStyle.Orange;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);
            // 
            // frmSetEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(388, 409);
            this.Controls.Add(this.pnl_Body);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSetEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmSetEntry";
            this.pnl_Body.ResumeLayout(false);
            this.pnl_Input.ResumeLayout(false);
            this.pnl_Options.ResumeLayout(false);
            this.pnl_Title.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.metroStyleManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Body;
        private System.Windows.Forms.Label lbl_Title;
        private MetroFramework.Controls.MetroTextBox txt_EntryCode;
        private MetroFramework.Controls.MetroLabel lbl_EntryDesc;
        private MetroFramework.Controls.MetroTextBox txt_EntryDesc;
        private MetroFramework.Controls.MetroLabel lbl_EntryCode;
        private System.Windows.Forms.Button btn_AddHF;
        private System.Windows.Forms.Panel pnl_Title;
        private System.Windows.Forms.Button btn_Close;
        private MetroFramework.Controls.MetroLabel lbl_HandlingFeeCode;
        private MetroFramework.Controls.MetroTextBox txt_HandlingFeeCode;
        private MetroFramework.Controls.MetroLabel lbl_HandlingFee;
        private MetroFramework.Controls.MetroTextBox txt_HandlingFee;
        private MetroFramework.Controls.MetroLabel lbl_CreditCode;
        private MetroFramework.Controls.MetroTextBox txt_CreditCode;
        private MetroFramework.Controls.MetroLabel lbl_Credit;
        private MetroFramework.Controls.MetroLabel lbl_DebitCode;
        private MetroFramework.Controls.MetroTextBox txt_DebitCode;
        private MetroFramework.Controls.MetroLabel lbl_Debit;
        private System.Windows.Forms.Panel pnl_Options;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.Button btn_New;
        private System.Windows.Forms.Button btn_Search;
        private MetroFramework.Components.MetroToolTip metroToolTip1;
        private MetroFramework.Controls.MetroLabel border_CMDMType;
        private MetroFramework.Controls.MetroLabel lbl_CMDMType;
        private System.Windows.Forms.ComboBox cmb_CMDMType;
        private MetroFramework.Components.MetroStyleManager metroStyleManager1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ComboBox cmb_Credit;
        private System.Windows.Forms.ComboBox cmb_Debit;
        private MetroFramework.Controls.MetroLabel border_Credit;
        private MetroFramework.Controls.MetroLabel border_Debit;
        private System.Windows.Forms.Panel pnl_Input;
    }
}