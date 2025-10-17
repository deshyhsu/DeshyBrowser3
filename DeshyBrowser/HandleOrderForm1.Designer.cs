namespace DeshyBrowser
{
    partial class HandleOrderForm1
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
            txtordernoList = new TextBox();
            listBox1 = new ListBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            button4 = new Button();
            SuspendLayout();
            // 
            // txtordernoList
            // 
            txtordernoList.Font = new Font("Microsoft JhengHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            txtordernoList.Location = new Point(8, 47);
            txtordernoList.Multiline = true;
            txtordernoList.Name = "txtordernoList";
            txtordernoList.Size = new Size(151, 160);
            txtordernoList.TabIndex = 0;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Microsoft JhengHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 14;
            listBox1.Location = new Point(165, 47);
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            listBox1.Size = new Size(151, 144);
            listBox1.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(12, 16);
            button1.Name = "button1";
            button1.Size = new Size(138, 28);
            button1.TabIndex = 2;
            button1.Text = "辨識單號";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(164, 15);
            button2.Name = "button2";
            button2.Size = new Size(73, 25);
            button2.TabIndex = 3;
            button2.Text = "範圍寫入";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 255, 192);
            button3.Location = new Point(243, 15);
            button3.Name = "button3";
            button3.Size = new Size(106, 25);
            button3.TabIndex = 4;
            button3.Text = "全部寫入資料庫";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(163, 198);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 5;
            label1.Text = "單號個數";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 213);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 6;
            label2.Text = "label2";
            // 
            // button4
            // 
            button4.Location = new Point(325, 161);
            button4.Name = "button4";
            button4.Size = new Size(32, 52);
            button4.TabIndex = 7;
            button4.Text = "網頁";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // HandleOrderForm1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 244);
            Controls.Add(button4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Controls.Add(txtordernoList);
            Name = "HandleOrderForm1";
            Text = "處理單號 HandleOrderForm1";
            Load += HandleOrderForm1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtordernoList;
        private ListBox listBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
        private Label label2;
        private Button button4;
    }
}