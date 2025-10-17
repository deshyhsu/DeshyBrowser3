namespace DeshyBrowser
{
    partial class MainForm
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
            button1 = new Button();
            bnCloseAllBrowser = new Button();
            labelRemain = new Label();
            labelSigned = new Label();
            lbgotime = new Label();
            lbdevicename = new Label();
            lbID = new Label();
            lbPWD = new Label();
            lborders = new Label();
            txtCount = new TextBox();
            lbcount = new Label();
            button2 = new Button();
            bnOpenOrderManager = new Button();
            cbisclicked = new CheckBox();
            cbisorderfile = new CheckBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(8, 20);
            button1.Name = "button1";
            button1.Size = new Size(119, 29);
            button1.TabIndex = 0;
            button1.Text = "開啟德興瀏覽器";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // bnCloseAllBrowser
            // 
            bnCloseAllBrowser.Location = new Point(8, 55);
            bnCloseAllBrowser.Name = "bnCloseAllBrowser";
            bnCloseAllBrowser.Size = new Size(119, 29);
            bnCloseAllBrowser.TabIndex = 1;
            bnCloseAllBrowser.Text = "關閉德興瀏覽器";
            bnCloseAllBrowser.UseVisualStyleBackColor = true;
            bnCloseAllBrowser.Click += bnCloseAllBrowser_Click;
            // 
            // labelRemain
            // 
            labelRemain.AutoSize = true;
            labelRemain.Location = new Point(8, 87);
            labelRemain.Name = "labelRemain";
            labelRemain.Size = new Size(42, 15);
            labelRemain.TabIndex = 2;
            labelRemain.Text = "label1";
            labelRemain.Visible = false;
            // 
            // labelSigned
            // 
            labelSigned.AutoSize = true;
            labelSigned.Location = new Point(8, 105);
            labelSigned.Name = "labelSigned";
            labelSigned.Size = new Size(42, 15);
            labelSigned.TabIndex = 3;
            labelSigned.Text = "label1";
            labelSigned.Visible = false;
            // 
            // lbgotime
            // 
            lbgotime.AutoSize = true;
            lbgotime.Location = new Point(8, 2);
            lbgotime.Name = "lbgotime";
            lbgotime.Size = new Size(31, 15);
            lbgotime.TabIndex = 4;
            lbgotime.Text = "###";
            // 
            // lbdevicename
            // 
            lbdevicename.AutoSize = true;
            lbdevicename.Location = new Point(133, 9);
            lbdevicename.Name = "lbdevicename";
            lbdevicename.Size = new Size(58, 15);
            lbdevicename.TabIndex = 5;
            lbdevicename.Text = "裝置名稱:";
            // 
            // lbID
            // 
            lbID.AutoSize = true;
            lbID.Location = new Point(135, 31);
            lbID.Name = "lbID";
            lbID.Size = new Size(19, 15);
            lbID.TabIndex = 6;
            lbID.Text = "ID";
            // 
            // lbPWD
            // 
            lbPWD.AutoSize = true;
            lbPWD.Location = new Point(135, 48);
            lbPWD.Name = "lbPWD";
            lbPWD.Size = new Size(35, 15);
            lbPWD.TabIndex = 7;
            lbPWD.Text = "PWD";
            // 
            // lborders
            // 
            lborders.AutoSize = true;
            lborders.Location = new Point(59, 123);
            lborders.Name = "lborders";
            lborders.Size = new Size(31, 15);
            lborders.TabIndex = 8;
            lborders.Text = "###";
            // 
            // txtCount
            // 
            txtCount.Location = new Point(11, 120);
            txtCount.Name = "txtCount";
            txtCount.Size = new Size(42, 23);
            txtCount.TabIndex = 9;
            txtCount.Text = "1";
            txtCount.TextAlign = HorizontalAlignment.Center;
            txtCount.TextChanged += txtCount_TextChanged;
            // 
            // lbcount
            // 
            lbcount.AutoSize = true;
            lbcount.Location = new Point(71, 103);
            lbcount.Name = "lbcount";
            lbcount.Size = new Size(31, 15);
            lbcount.TabIndex = 10;
            lbcount.Text = "###";
            // 
            // button2
            // 
            button2.Location = new Point(11, 152);
            button2.Name = "button2";
            button2.Size = new Size(39, 27);
            button2.TabIndex = 11;
            button2.Text = "Q";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // bnOpenOrderManager
            // 
            bnOpenOrderManager.Location = new Point(133, 86);
            bnOpenOrderManager.Name = "bnOpenOrderManager";
            bnOpenOrderManager.Size = new Size(77, 32);
            bnOpenOrderManager.TabIndex = 12;
            bnOpenOrderManager.Text = "單號設定";
            bnOpenOrderManager.UseVisualStyleBackColor = true;
            bnOpenOrderManager.Click += bnOpenOrderManager_Click;
            // 
            // cbisclicked
            // 
            cbisclicked.AutoSize = true;
            cbisclicked.Location = new Point(136, 65);
            cbisclicked.Name = "cbisclicked";
            cbisclicked.Size = new Size(50, 19);
            cbisclicked.TabIndex = 13;
            cbisclicked.Text = "不按";
            cbisclicked.UseVisualStyleBackColor = true;
            cbisclicked.CheckedChanged += cbisclicked_CheckedChanged;
            // 
            // cbisorderfile
            // 
            cbisorderfile.AutoSize = true;
            cbisorderfile.Location = new Point(192, 65);
            cbisorderfile.Name = "cbisorderfile";
            cbisorderfile.Size = new Size(62, 19);
            cbisorderfile.TabIndex = 14;
            cbisorderfile.Text = "檔案單";
            cbisorderfile.UseVisualStyleBackColor = true;
            cbisorderfile.CheckedChanged += cbisorderfile_CheckedChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(275, 561);
            Controls.Add(cbisorderfile);
            Controls.Add(cbisclicked);
            Controls.Add(bnOpenOrderManager);
            Controls.Add(button2);
            Controls.Add(lbcount);
            Controls.Add(txtCount);
            Controls.Add(lborders);
            Controls.Add(lbPWD);
            Controls.Add(lbID);
            Controls.Add(lbdevicename);
            Controls.Add(lbgotime);
            Controls.Add(labelSigned);
            Controls.Add(labelRemain);
            Controls.Add(bnCloseAllBrowser);
            Controls.Add(button1);
            KeyPreview = true;
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            Click += MainForm_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button bnCloseAllBrowser;
        private Label labelRemain;
        private Label labelSigned;
        private Label lbgotime;
        private Label lbdevicename;
        private Label lbID;
        private Label lbPWD;
        private Label lborders;
        private TextBox txtCount;
        private Label lbcount;
        private Button button2;
        private Button bnOpenOrderManager;
        private CheckBox cbisclicked;
        private CheckBox cbisorderfile;
    }
}