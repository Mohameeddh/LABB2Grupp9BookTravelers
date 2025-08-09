
namespace WinFormsGUI
{
    partial class PrenumerationsKontroll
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
            this.btn_Avbryt = new System.Windows.Forms.Button();
            this.btn_Fortsätt = new System.Windows.Forms.Button();
            this.txt1 = new System.Windows.Forms.TextBox();
            this.lblPrenumeration = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_Avbryt
            // 
            this.btn_Avbryt.Location = new System.Drawing.Point(85, 87);
            this.btn_Avbryt.Name = "btn_Avbryt";
            this.btn_Avbryt.Size = new System.Drawing.Size(69, 23);
            this.btn_Avbryt.TabIndex = 0;
            this.btn_Avbryt.Text = "Avbryt";
            this.btn_Avbryt.UseVisualStyleBackColor = true;
            this.btn_Avbryt.Click += new System.EventHandler(this.btn_Avbryt_Click);
            // 
            // btn_Fortsätt
            // 
            this.btn_Fortsätt.Location = new System.Drawing.Point(174, 87);
            this.btn_Fortsätt.Name = "btn_Fortsätt";
            this.btn_Fortsätt.Size = new System.Drawing.Size(69, 23);
            this.btn_Fortsätt.TabIndex = 1;
            this.btn_Fortsätt.Text = "Fortsätt";
            this.btn_Fortsätt.UseVisualStyleBackColor = true;
            this.btn_Fortsätt.Click += new System.EventHandler(this.btn_Fortsätt_Click);
            // 
            // txt1
            // 
            this.txt1.Location = new System.Drawing.Point(134, 38);
            this.txt1.Name = "txt1";
            this.txt1.Size = new System.Drawing.Size(57, 23);
            this.txt1.TabIndex = 2;
            this.txt1.TextChanged += new System.EventHandler(this.txt1_TextChanged);
            // 
            // lblPrenumeration
            // 
            this.lblPrenumeration.AutoSize = true;
            this.lblPrenumeration.Location = new System.Drawing.Point(21, 9);
            this.lblPrenumeration.Name = "lblPrenumeration";
            this.lblPrenumeration.Size = new System.Drawing.Size(301, 15);
            this.lblPrenumeration.TabIndex = 3;
            this.lblPrenumeration.Text = "Var god ange Prenumeration För att låna/återlämna bok";
            // 
            // PrenumerationsKontroll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(343, 132);
            this.Controls.Add(this.lblPrenumeration);
            this.Controls.Add(this.txt1);
            this.Controls.Add(this.btn_Fortsätt);
            this.Controls.Add(this.btn_Avbryt);
            this.Name = "PrenumerationsKontroll";
            this.Text = "PrenumerationsKontroll";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Avbryt;
        private System.Windows.Forms.Button btn_Fortsätt;
        private System.Windows.Forms.TextBox txt1;
        private System.Windows.Forms.Label lblPrenumeration;
    }
}