using System.Windows.Forms;

namespace GitNetUzdevums
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox myGroupBox;
        private System.Windows.Forms.Button drawButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.myGroupBox = new System.Windows.Forms.GroupBox();
            this.drawButton = new System.Windows.Forms.Button();
            this.myGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // myGroupBox
            // 
            this.myGroupBox.Controls.Add(this.drawButton);
            this.myGroupBox.Location = new System.Drawing.Point(126, 11);
            this.myGroupBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.myGroupBox.Name = "myGroupBox";
            this.myGroupBox.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.myGroupBox.Size = new System.Drawing.Size(159, 80);
            this.myGroupBox.TabIndex = 0;
            this.myGroupBox.TabStop = false;
            this.myGroupBox.Text = "Dana Naumane";
            // 
            // drawButton
            // 
            this.drawButton.Location = new System.Drawing.Point(30, 24);
            this.drawButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.drawButton.Name = "drawButton";
            this.drawButton.Size = new System.Drawing.Size(100, 24);
            this.drawButton.TabIndex = 0;
            this.drawButton.Text = "Uzzīmē apli";
            this.drawButton.UseVisualStyleBackColor = true;
            this.drawButton.Click += new System.EventHandler(this.DrawCircleButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 403);
            this.Controls.Add(this.myGroupBox);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "GitNet Uzdevums";
            this.myGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }


    }
}
