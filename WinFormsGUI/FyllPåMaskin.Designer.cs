
namespace WinFormsGUI
{
    partial class FyllPåMaskin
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
            this.txtTitel = new System.Windows.Forms.TextBox();
            this.txtFörfattare = new System.Windows.Forms.TextBox();
            this.lblTitel = new System.Windows.Forms.Label();
            this.lblFörfattare = new System.Windows.Forms.Label();
            this.btnSpara = new System.Windows.Forms.Button();
            this.btnAvbryt = new System.Windows.Forms.Button();
            this.lblGenre = new System.Windows.Forms.Label();
            this.txtGenre = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtTitel
            // 
            this.txtTitel.Location = new System.Drawing.Point(76, 10);
            this.txtTitel.Name = "txtTitel";
            this.txtTitel.Size = new System.Drawing.Size(197, 23);
            this.txtTitel.TabIndex = 0;
            // 
            // txtFörfattare
            // 
            this.txtFörfattare.Location = new System.Drawing.Point(76, 50);
            this.txtFörfattare.Name = "txtFörfattare";
            this.txtFörfattare.Size = new System.Drawing.Size(197, 23);
            this.txtFörfattare.TabIndex = 1;
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.Location = new System.Drawing.Point(7, 10);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(32, 15);
            this.lblTitel.TabIndex = 2;
            this.lblTitel.Text = "Titel:";
            // 
            // lblFörfattare
            // 
            this.lblFörfattare.AutoSize = true;
            this.lblFörfattare.Location = new System.Drawing.Point(7, 50);
            this.lblFörfattare.Name = "lblFörfattare";
            this.lblFörfattare.Size = new System.Drawing.Size(61, 15);
            this.lblFörfattare.TabIndex = 3;
            this.lblFörfattare.Text = "Författare:";
            // 
            // btnSpara
            // 
            this.btnSpara.Location = new System.Drawing.Point(76, 152);
            this.btnSpara.Name = "btnSpara";
            this.btnSpara.Size = new System.Drawing.Size(75, 23);
            this.btnSpara.TabIndex = 4;
            this.btnSpara.Text = "Spara";
            this.btnSpara.UseVisualStyleBackColor = true;
            this.btnSpara.Click += new System.EventHandler(this.btnSpara_Click);
            // 
            // btnAvbryt
            // 
            this.btnAvbryt.Location = new System.Drawing.Point(198, 152);
            this.btnAvbryt.Name = "btnAvbryt";
            this.btnAvbryt.Size = new System.Drawing.Size(75, 23);
            this.btnAvbryt.TabIndex = 5;
            this.btnAvbryt.Text = "Avbryt";
            this.btnAvbryt.UseVisualStyleBackColor = true;
            this.btnAvbryt.Click += new System.EventHandler(this.btnAvbryt_Click);
            // 
            // lblGenre
            // 
            this.lblGenre.AutoSize = true;
            this.lblGenre.Location = new System.Drawing.Point(7, 96);
            this.lblGenre.Name = "lblGenre";
            this.lblGenre.Size = new System.Drawing.Size(41, 15);
            this.lblGenre.TabIndex = 6;
            this.lblGenre.Text = "Genre:";
            // 
            // txtGenre
            // 
            this.txtGenre.Location = new System.Drawing.Point(76, 96);
            this.txtGenre.Name = "txtGenre";
            this.txtGenre.Size = new System.Drawing.Size(197, 23);
            this.txtGenre.TabIndex = 7;
            // 
            // FormÅterLämnaLånadBok
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 198);
            this.Controls.Add(this.txtGenre);
            this.Controls.Add(this.lblGenre);
            this.Controls.Add(this.btnAvbryt);
            this.Controls.Add(this.btnSpara);
            this.Controls.Add(this.lblFörfattare);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.txtFörfattare);
            this.Controls.Add(this.txtTitel);
            this.Name = "FormÅterLämnaLånadBok";
            this.Text = "FormÅterLämnaLånadBok";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTitel;
        private System.Windows.Forms.TextBox txtFörfattare;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblFörfattare;
        private System.Windows.Forms.Button btnSpara;
        private System.Windows.Forms.Button btnAvbryt;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.TextBox txtGenre;
    }
}