
namespace WinFormsGUI
{
    partial class StartSida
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
            this.Btn_Maskin1Valdes = new System.Windows.Forms.Button();
            this.Btn_Maskin2Valdes = new System.Windows.Forms.Button();
            this.Btn_Maskin3Valdes = new System.Windows.Forms.Button();
            this.Btn_Avbryt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Btn_Maskin1Valdes
            // 
            this.Btn_Maskin1Valdes.Location = new System.Drawing.Point(30, 29);
            this.Btn_Maskin1Valdes.Name = "Btn_Maskin1Valdes";
            this.Btn_Maskin1Valdes.Size = new System.Drawing.Size(75, 23);
            this.Btn_Maskin1Valdes.TabIndex = 0;
            this.Btn_Maskin1Valdes.Text = "Maskin 1";
            this.Btn_Maskin1Valdes.UseVisualStyleBackColor = true;
            this.Btn_Maskin1Valdes.Click += new System.EventHandler(this.Btn_Maskin1Valdes_Click);
            // 
            // Btn_Maskin2Valdes
            // 
            this.Btn_Maskin2Valdes.Location = new System.Drawing.Point(144, 29);
            this.Btn_Maskin2Valdes.Name = "Btn_Maskin2Valdes";
            this.Btn_Maskin2Valdes.Size = new System.Drawing.Size(75, 23);
            this.Btn_Maskin2Valdes.TabIndex = 1;
            this.Btn_Maskin2Valdes.Text = "Maskin 2";
            this.Btn_Maskin2Valdes.UseVisualStyleBackColor = true;
            this.Btn_Maskin2Valdes.Click += new System.EventHandler(this.Btn_Maskin2Valdes_Click);
            // 
            // Btn_Maskin3Valdes
            // 
            this.Btn_Maskin3Valdes.Location = new System.Drawing.Point(265, 29);
            this.Btn_Maskin3Valdes.Name = "Btn_Maskin3Valdes";
            this.Btn_Maskin3Valdes.Size = new System.Drawing.Size(75, 23);
            this.Btn_Maskin3Valdes.TabIndex = 2;
            this.Btn_Maskin3Valdes.Text = "Maskin 3";
            this.Btn_Maskin3Valdes.UseVisualStyleBackColor = true;
            this.Btn_Maskin3Valdes.Click += new System.EventHandler(this.Btn_Maskin3Valdes_Click);
            // 
            // Btn_Avbryt
            // 
            this.Btn_Avbryt.Location = new System.Drawing.Point(144, 130);
            this.Btn_Avbryt.Name = "Btn_Avbryt";
            this.Btn_Avbryt.Size = new System.Drawing.Size(75, 23);
            this.Btn_Avbryt.TabIndex = 3;
            this.Btn_Avbryt.Text = "Avbryt";
            this.Btn_Avbryt.UseVisualStyleBackColor = true;
            this.Btn_Avbryt.Click += new System.EventHandler(this.Btn_Avbryt_Click);
            // 
            // StartSida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 200);
            this.Controls.Add(this.Btn_Avbryt);
            this.Controls.Add(this.Btn_Maskin3Valdes);
            this.Controls.Add(this.Btn_Maskin2Valdes);
            this.Controls.Add(this.Btn_Maskin1Valdes);
            this.Name = "StartSida";
            this.Text = "Välj maskin";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Btn_Maskin1Valdes;
        private System.Windows.Forms.Button Btn_Maskin2Valdes;
        private System.Windows.Forms.Button Btn_Maskin3Valdes;
        private System.Windows.Forms.Button Btn_Avbryt;
        private string valdaMaskinen = "Maskin1";
    }
}