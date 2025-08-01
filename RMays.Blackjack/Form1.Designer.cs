namespace RMays.Blackjack
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt17 = new System.Windows.Forms.TextBox();
            this.txt18 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt19 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt20 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt21 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt22 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.txtBJ = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.txtTrace = new System.Windows.Forms.TextBox();
            this.chkTrace = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.lblTotalHands = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(34, 71);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Go";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Dealer\'s ending points, assuming an infinite deck";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(40, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(19, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "17";
            // 
            // txt17
            // 
            this.txt17.Location = new System.Drawing.Point(65, 151);
            this.txt17.Name = "txt17";
            this.txt17.Size = new System.Drawing.Size(100, 20);
            this.txt17.TabIndex = 4;
            this.txt17.Text = "0";
            // 
            // txt18
            // 
            this.txt18.Location = new System.Drawing.Point(65, 177);
            this.txt18.Name = "txt18";
            this.txt18.Size = new System.Drawing.Size(100, 20);
            this.txt18.TabIndex = 6;
            this.txt18.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(19, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "18";
            // 
            // txt19
            // 
            this.txt19.Location = new System.Drawing.Point(65, 203);
            this.txt19.Name = "txt19";
            this.txt19.Size = new System.Drawing.Size(100, 20);
            this.txt19.TabIndex = 8;
            this.txt19.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(40, 206);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(19, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "19";
            // 
            // txt20
            // 
            this.txt20.Location = new System.Drawing.Point(65, 229);
            this.txt20.Name = "txt20";
            this.txt20.Size = new System.Drawing.Size(100, 20);
            this.txt20.TabIndex = 10;
            this.txt20.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(40, 232);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(19, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "20";
            // 
            // txt21
            // 
            this.txt21.Location = new System.Drawing.Point(65, 255);
            this.txt21.Name = "txt21";
            this.txt21.Size = new System.Drawing.Size(100, 20);
            this.txt21.TabIndex = 12;
            this.txt21.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(40, 258);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "21";
            // 
            // txt22
            // 
            this.txt22.Location = new System.Drawing.Point(65, 281);
            this.txt22.Name = "txt22";
            this.txt22.Size = new System.Drawing.Size(100, 20);
            this.txt22.TabIndex = 14;
            this.txt22.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(31, 284);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Bust";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(31, 37);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Dealer\'s up card:";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "T",
            "J",
            "Q",
            "K",
            "A",
            "15",
            "16",
            "17"});
            this.comboBox1.Location = new System.Drawing.Point(124, 34);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(41, 21);
            this.comboBox1.TabIndex = 17;
            this.comboBox1.Text = "2";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtBJ
            // 
            this.txtBJ.Location = new System.Drawing.Point(65, 125);
            this.txtBJ.Name = "txtBJ";
            this.txtBJ.Size = new System.Drawing.Size(100, 20);
            this.txtBJ.TabIndex = 19;
            this.txtBJ.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(5, 128);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 13);
            this.label9.TabIndex = 18;
            this.label9.Text = "Blackjack";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // txtTrace
            // 
            this.txtTrace.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTrace.Location = new System.Drawing.Point(205, 74);
            this.txtTrace.Multiline = true;
            this.txtTrace.Name = "txtTrace";
            this.txtTrace.Size = new System.Drawing.Size(228, 287);
            this.txtTrace.TabIndex = 20;
            // 
            // chkTrace
            // 
            this.chkTrace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkTrace.AutoSize = true;
            this.chkTrace.Location = new System.Drawing.Point(379, 51);
            this.chkTrace.Name = "chkTrace";
            this.chkTrace.Size = new System.Drawing.Size(54, 17);
            this.chkTrace.TabIndex = 21;
            this.chkTrace.Text = "Trace";
            this.chkTrace.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(12, 314);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 13);
            this.label10.TabIndex = 22;
            this.label10.Text = "Total hands:";
            // 
            // lblTotalHands
            // 
            this.lblTotalHands.AutoSize = true;
            this.lblTotalHands.Location = new System.Drawing.Point(84, 314);
            this.lblTotalHands.Name = "lblTotalHands";
            this.lblTotalHands.Size = new System.Drawing.Size(13, 13);
            this.lblTotalHands.TabIndex = 23;
            this.lblTotalHands.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(445, 377);
            this.Controls.Add(this.lblTotalHands);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.chkTrace);
            this.Controls.Add(this.txtTrace);
            this.Controls.Add(this.txtBJ);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt22);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt21);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt20);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt19);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt18);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt17);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt17;
        private System.Windows.Forms.TextBox txt18;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt19;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt20;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt21;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt22;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox txtBJ;
        private System.Windows.Forms.Label label9;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TextBox txtTrace;
        private System.Windows.Forms.CheckBox chkTrace;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblTotalHands;
    }
}

