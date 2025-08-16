namespace KanjiDirrerenceHunt
{
    partial class FormGame
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            textHunt = new TextBox();
            textTimer = new TextBox();
            buttonStart = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button21 = new Button();
            button22 = new Button();
            button23 = new Button();
            button24 = new Button();
            button25 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            button20 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(textHunt);
            splitContainer1.Panel1.Controls.Add(textTimer);
            splitContainer1.Panel1.Controls.Add(buttonStart);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(button21);
            splitContainer1.Panel2.Controls.Add(button22);
            splitContainer1.Panel2.Controls.Add(button23);
            splitContainer1.Panel2.Controls.Add(button24);
            splitContainer1.Panel2.Controls.Add(button25);
            splitContainer1.Panel2.Controls.Add(button16);
            splitContainer1.Panel2.Controls.Add(button17);
            splitContainer1.Panel2.Controls.Add(button18);
            splitContainer1.Panel2.Controls.Add(button19);
            splitContainer1.Panel2.Controls.Add(button20);
            splitContainer1.Panel2.Controls.Add(button11);
            splitContainer1.Panel2.Controls.Add(button12);
            splitContainer1.Panel2.Controls.Add(button13);
            splitContainer1.Panel2.Controls.Add(button14);
            splitContainer1.Panel2.Controls.Add(button15);
            splitContainer1.Panel2.Controls.Add(button6);
            splitContainer1.Panel2.Controls.Add(button7);
            splitContainer1.Panel2.Controls.Add(button8);
            splitContainer1.Panel2.Controls.Add(button9);
            splitContainer1.Panel2.Controls.Add(button10);
            splitContainer1.Panel2.Controls.Add(button5);
            splitContainer1.Panel2.Controls.Add(button4);
            splitContainer1.Panel2.Controls.Add(button3);
            splitContainer1.Panel2.Controls.Add(button2);
            splitContainer1.Panel2.Controls.Add(button1);
            splitContainer1.Size = new Size(678, 694);
            splitContainer1.SplitterDistance = 70;
            splitContainer1.TabIndex = 0;
            // 
            // textHunt
            // 
            textHunt.Font = new Font("メイリオ", 16F);
            textHunt.Location = new Point(12, 8);
            textHunt.Name = "textHunt";
            textHunt.Size = new Size(55, 55);
            textHunt.TabIndex = 5;
            textHunt.TextAlign = HorizontalAlignment.Center;
            // 
            // textTimer
            // 
            textTimer.Font = new Font("メイリオ", 16F, FontStyle.Regular, GraphicsUnit.Point, 128);
            textTimer.Location = new Point(217, 8);
            textTimer.Multiline = true;
            textTimer.Name = "textTimer";
            textTimer.Size = new Size(160, 55);
            textTimer.TabIndex = 4;
            textTimer.TextAlign = HorizontalAlignment.Right;
            // 
            // buttonStart
            // 
            buttonStart.Font = new Font("メイリオ", 16F, FontStyle.Regular, GraphicsUnit.Point, 128);
            buttonStart.Location = new Point(450, 7);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(211, 55);
            buttonStart.TabIndex = 3;
            buttonStart.Text = "スタート";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(73, 23);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 2;
            label3.Text = "を探せ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(152, 23);
            label2.Name = "label2";
            label2.Size = new Size(66, 25);
            label2.TabIndex = 1;
            label2.Text = "記録：";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(386, 23);
            label1.Name = "label1";
            label1.Size = new Size(30, 25);
            label1.TabIndex = 0;
            label1.Text = "秒";
            // 
            // button21
            // 
            button21.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button21.Location = new Point(143, 138);
            button21.Name = "button21";
            button21.Size = new Size(125, 100);
            button21.TabIndex = 30;
            button21.UseVisualStyleBackColor = true;
            button21.Click += button_Click;
            // 
            // button22
            // 
            button22.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button22.Location = new Point(274, 138);
            button22.Name = "button22";
            button22.Size = new Size(125, 100);
            button22.TabIndex = 29;
            button22.UseVisualStyleBackColor = true;
            button22.Click += button_Click;
            // 
            // button23
            // 
            button23.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button23.Location = new Point(405, 138);
            button23.Name = "button23";
            button23.Size = new Size(125, 100);
            button23.TabIndex = 28;
            button23.UseVisualStyleBackColor = true;
            button23.Click += button_Click;
            // 
            // button24
            // 
            button24.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button24.Location = new Point(536, 138);
            button24.Name = "button24";
            button24.Size = new Size(125, 100);
            button24.TabIndex = 27;
            button24.UseVisualStyleBackColor = true;
            button24.Click += button_Click;
            // 
            // button25
            // 
            button25.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button25.Location = new Point(12, 138);
            button25.Name = "button25";
            button25.Size = new Size(125, 100);
            button25.TabIndex = 26;
            button25.UseVisualStyleBackColor = true;
            button25.Click += button_Click;
            // 
            // button16
            // 
            button16.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button16.Location = new Point(143, 261);
            button16.Name = "button16";
            button16.Size = new Size(125, 100);
            button16.TabIndex = 25;
            button16.UseVisualStyleBackColor = true;
            button16.Click += button_Click;
            // 
            // button17
            // 
            button17.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button17.Location = new Point(274, 261);
            button17.Name = "button17";
            button17.Size = new Size(125, 100);
            button17.TabIndex = 24;
            button17.UseVisualStyleBackColor = true;
            button17.Click += button_Click;
            // 
            // button18
            // 
            button18.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button18.Location = new Point(405, 261);
            button18.Name = "button18";
            button18.Size = new Size(125, 100);
            button18.TabIndex = 23;
            button18.UseVisualStyleBackColor = true;
            button18.Click += button_Click;
            // 
            // button19
            // 
            button19.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button19.Location = new Point(536, 261);
            button19.Name = "button19";
            button19.Size = new Size(125, 100);
            button19.TabIndex = 22;
            button19.UseVisualStyleBackColor = true;
            button19.Click += button_Click;
            // 
            // button20
            // 
            button20.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button20.Location = new Point(12, 261);
            button20.Name = "button20";
            button20.Size = new Size(125, 100);
            button20.TabIndex = 21;
            button20.UseVisualStyleBackColor = true;
            button20.Click += button_Click;
            // 
            // button11
            // 
            button11.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button11.Location = new Point(146, 507);
            button11.Name = "button11";
            button11.Size = new Size(125, 100);
            button11.TabIndex = 20;
            button11.UseVisualStyleBackColor = true;
            button11.Click += button_Click;
            // 
            // button12
            // 
            button12.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button12.Location = new Point(277, 507);
            button12.Name = "button12";
            button12.Size = new Size(125, 100);
            button12.TabIndex = 19;
            button12.UseVisualStyleBackColor = true;
            button12.Click += button_Click;
            // 
            // button13
            // 
            button13.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button13.Location = new Point(408, 507);
            button13.Name = "button13";
            button13.Size = new Size(125, 100);
            button13.TabIndex = 18;
            button13.UseVisualStyleBackColor = true;
            button13.Click += button_Click;
            // 
            // button14
            // 
            button14.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button14.Location = new Point(539, 507);
            button14.Name = "button14";
            button14.Size = new Size(125, 100);
            button14.TabIndex = 17;
            button14.UseVisualStyleBackColor = true;
            button14.Click += button_Click;
            // 
            // button15
            // 
            button15.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button15.Location = new Point(15, 507);
            button15.Name = "button15";
            button15.Size = new Size(125, 100);
            button15.TabIndex = 16;
            button15.UseVisualStyleBackColor = true;
            button15.Click += button_Click;
            // 
            // button6
            // 
            button6.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button6.Location = new Point(146, 384);
            button6.Name = "button6";
            button6.Size = new Size(125, 100);
            button6.TabIndex = 15;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button_Click;
            // 
            // button7
            // 
            button7.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button7.Location = new Point(277, 384);
            button7.Name = "button7";
            button7.Size = new Size(125, 100);
            button7.TabIndex = 14;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button_Click;
            // 
            // button8
            // 
            button8.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button8.Location = new Point(408, 384);
            button8.Name = "button8";
            button8.Size = new Size(125, 100);
            button8.TabIndex = 13;
            button8.UseVisualStyleBackColor = true;
            button8.Click += button_Click;
            // 
            // button9
            // 
            button9.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button9.Location = new Point(539, 384);
            button9.Name = "button9";
            button9.Size = new Size(125, 100);
            button9.TabIndex = 12;
            button9.UseVisualStyleBackColor = true;
            button9.Click += button_Click;
            // 
            // button10
            // 
            button10.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button10.Location = new Point(15, 384);
            button10.Name = "button10";
            button10.Size = new Size(125, 100);
            button10.TabIndex = 11;
            button10.UseVisualStyleBackColor = true;
            button10.Click += button_Click;
            // 
            // button5
            // 
            button5.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button5.Location = new Point(143, 15);
            button5.Name = "button5";
            button5.Size = new Size(125, 100);
            button5.TabIndex = 10;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button_Click;
            // 
            // button4
            // 
            button4.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button4.Location = new Point(274, 15);
            button4.Name = "button4";
            button4.Size = new Size(125, 100);
            button4.TabIndex = 9;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button_Click;
            // 
            // button3
            // 
            button3.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button3.Location = new Point(405, 15);
            button3.Name = "button3";
            button3.Size = new Size(125, 100);
            button3.TabIndex = 8;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button_Click;
            // 
            // button2
            // 
            button2.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button2.Location = new Point(536, 15);
            button2.Name = "button2";
            button2.Size = new Size(125, 100);
            button2.TabIndex = 7;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button_Click;
            // 
            // button1
            // 
            button1.Font = new Font("メイリオ", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button1.Location = new Point(12, 15);
            button1.Name = "button1";
            button1.Size = new Size(125, 100);
            button1.TabIndex = 6;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button_Click;
            // 
            // timer1
            // 
            timer1.Interval = 20;
            timer1.Tick += timer1_Tick;
            // 
            // FormGame
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(678, 694);
            Controls.Add(splitContainer1);
            Name = "FormGame";
            Text = "間違い探し";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TextBox textHunt;
        private TextBox textTimer;
        private Button buttonStart;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button1;
        private Button button21;
        private Button button22;
        private Button button23;
        private Button button24;
        private Button button25;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
        private Button button20;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private System.Windows.Forms.Timer timer1;
    }
}
