using System;

namespace ShilanMiniräknare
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
            this.ResultBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.EqualButton = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ResultBox
            // 
            this.ResultBox.Location = new System.Drawing.Point(12, 29);
            this.ResultBox.Multiline = true;
            this.ResultBox.Name = "ResultBox";
            this.ResultBox.Size = new System.Drawing.Size(153, 32);
            this.ResultBox.TabIndex = 0;
            this.ResultBox.Tag = "Result";
            this.ResultBox.TextChanged += new System.EventHandler(this.ResultBox_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 67);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(47, 36);
            this.button1.TabIndex = 1;
            this.button1.Tag = "Nummer";
            this.button1.Text = "1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(65, 67);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(47, 36);
            this.button2.TabIndex = 2;
            this.button2.Tag = "Nummer";
            this.button2.Text = "2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(118, 67);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(47, 36);
            this.button3.TabIndex = 3;
            this.button3.Tag = "Nummer";
            this.button3.Text = "3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(171, 67);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(47, 36);
            this.button4.TabIndex = 4;
            this.button4.Tag = "Operator";
            this.button4.Text = "+";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.Operator_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(171, 109);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(47, 36);
            this.button5.TabIndex = 8;
            this.button5.Tag = "Operator";
            this.button5.Text = "-";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.Operator_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(118, 109);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(47, 36);
            this.button6.TabIndex = 7;
            this.button6.Tag = "Nummer";
            this.button6.Text = "6";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(65, 109);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(47, 36);
            this.button7.TabIndex = 6;
            this.button7.Tag = "Nummer";
            this.button7.Text = "5";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(12, 109);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(47, 36);
            this.button8.TabIndex = 5;
            this.button8.Tag = "Nummer";
            this.button8.Text = "4";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(171, 151);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(47, 36);
            this.button9.TabIndex = 12;
            this.button9.Tag = "Operator";
            this.button9.Text = "x";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.Operator_Click);
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(118, 151);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(47, 36);
            this.button10.TabIndex = 11;
            this.button10.Tag = "Nummer";
            this.button10.Text = "9";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(65, 151);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(47, 36);
            this.button11.TabIndex = 10;
            this.button11.Tag = "Nummer";
            this.button11.Text = "8";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(12, 151);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(47, 36);
            this.button12.TabIndex = 9;
            this.button12.Tag = "Nummer";
            this.button12.Text = "7";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(171, 193);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(47, 36);
            this.button13.TabIndex = 16;
            this.button13.Tag = "Operator";
            this.button13.Text = "/";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.Operator_Click);
            // 
            // EqualButton
            // 
            this.EqualButton.Location = new System.Drawing.Point(118, 193);
            this.EqualButton.Name = "EqualButton";
            this.EqualButton.Size = new System.Drawing.Size(47, 36);
            this.EqualButton.TabIndex = 15;
            this.EqualButton.Tag = "Equal";
            this.EqualButton.Text = "=";
            this.EqualButton.UseVisualStyleBackColor = true;
            this.EqualButton.Click += new System.EventHandler(this.EqualButton_Click);
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(65, 193);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(47, 36);
            this.button15.TabIndex = 14;
            this.button15.Tag = "Nummer";
            this.button15.Text = "0";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.Nummer_Click);
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(12, 193);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(47, 36);
            this.button16.TabIndex = 13;
            this.button16.Tag = "Reset";
            this.button16.Text = "C";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(225, 240);
            this.Controls.Add(this.button13);
            this.Controls.Add(this.EqualButton);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.button16);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ResultBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        

        #endregion

        private System.Windows.Forms.TextBox ResultBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button EqualButton;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button button16;
    }
}

