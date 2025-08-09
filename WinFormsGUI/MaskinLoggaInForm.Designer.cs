
namespace WinFormsGUI
{
    partial class MaskinLoggaInForm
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
            this.btnLoggaIn = new System.Windows.Forms.Button();
            this.btnAvbrytInLogg = new System.Windows.Forms.Button();
            this.lblLösenord = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnLoggaIn
            // 
            this.btnLoggaIn.Location = new System.Drawing.Point(186, 82);
            this.btnLoggaIn.Name = "btnLoggaIn";
            this.btnLoggaIn.Size = new System.Drawing.Size(75, 23);
            this.btnLoggaIn.TabIndex = 0;
            this.btnLoggaIn.Text = "Logga in";
            this.btnLoggaIn.UseVisualStyleBackColor = true;
            this.btnLoggaIn.Click += new System.EventHandler(this.btnLoggaIn_Click);
            // 
            // btnAvbrytInLogg
            // 
            this.btnAvbrytInLogg.Location = new System.Drawing.Point(12, 82);
            this.btnAvbrytInLogg.Name = "btnAvbrytInLogg";
            this.btnAvbrytInLogg.Size = new System.Drawing.Size(75, 23);
            this.btnAvbrytInLogg.TabIndex = 1;
            this.btnAvbrytInLogg.Text = "Avbryt";
            this.btnAvbrytInLogg.UseVisualStyleBackColor = true;
            this.btnAvbrytInLogg.Click += new System.EventHandler(this.btnAvbrytInLogg_Click);
            // 
            // lblLösenord
            // 
            this.lblLösenord.AutoSize = true;
            this.lblLösenord.Location = new System.Drawing.Point(12, 32);
            this.lblLösenord.Name = "lblLösenord";
            this.lblLösenord.Size = new System.Drawing.Size(56, 15);
            this.lblLösenord.TabIndex = 2;
            this.lblLösenord.Text = "Lösenord";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(118, 29);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(162, 23);
            this.textBox1.TabIndex = 3;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // MaskinLoggaInForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 168);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblLösenord);
            this.Controls.Add(this.btnAvbrytInLogg);
            this.Controls.Add(this.btnLoggaIn);
            this.Name = "MaskinLoggaInForm";
            this.Text = "MaskinLoggaInForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoggaIn;
        private System.Windows.Forms.Button btnAvbrytInLogg;
        private System.Windows.Forms.Label lblLösenord;
        private System.Windows.Forms.TextBox textBox1;
    }
}