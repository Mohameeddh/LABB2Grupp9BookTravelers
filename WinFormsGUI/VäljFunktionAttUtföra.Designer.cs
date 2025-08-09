
namespace WinFormsGUI
{
    partial class VäljFunktionAttUtföra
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
            this.btnÅterlämnaBok = new System.Windows.Forms.Button();
            this.dataGridViewAllaBöcker = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLånaBok = new System.Windows.Forms.Button();
            this.btnUppdatera = new System.Windows.Forms.Button();
            this.btnFyllpåmaskin = new System.Windows.Forms.Button();
            this.Btn_UtlånadTill = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAllaBöcker)).BeginInit();
            this.SuspendLayout();
            // 
            // btnÅterlämnaBok
            // 
            this.btnÅterlämnaBok.Location = new System.Drawing.Point(24, 28);
            this.btnÅterlämnaBok.Name = "btnÅterlämnaBok";
            this.btnÅterlämnaBok.Size = new System.Drawing.Size(112, 23);
            this.btnÅterlämnaBok.TabIndex = 0;
            this.btnÅterlämnaBok.Text = "Återlämna bok";
            this.btnÅterlämnaBok.UseVisualStyleBackColor = true;
            this.btnÅterlämnaBok.Click += new System.EventHandler(this.btnÅterlämnaBok_Click);
            // 
            // dataGridViewAllaBöcker
            // 
            this.dataGridViewAllaBöcker.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewAllaBöcker.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAllaBöcker.Location = new System.Drawing.Point(152, 25);
            this.dataGridViewAllaBöcker.Name = "dataGridViewAllaBöcker";
            this.dataGridViewAllaBöcker.RowTemplate.Height = 25;
            this.dataGridViewAllaBöcker.Size = new System.Drawing.Size(512, 401);
            this.dataGridViewAllaBöcker.TabIndex = 2;
            this.dataGridViewAllaBöcker.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewAllaBöcker_CellClick_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(152, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Böcker";
            // 
            // btnLånaBok
            // 
            this.btnLånaBok.Location = new System.Drawing.Point(24, 74);
            this.btnLånaBok.Name = "btnLånaBok";
            this.btnLånaBok.Size = new System.Drawing.Size(112, 25);
            this.btnLånaBok.TabIndex = 4;
            this.btnLånaBok.Text = "Låna bok";
            this.btnLånaBok.UseVisualStyleBackColor = true;
            this.btnLånaBok.Click += new System.EventHandler(this.btnLånaBok_Click);
            // 
            // btnUppdatera
            // 
            this.btnUppdatera.Location = new System.Drawing.Point(194, 439);
            this.btnUppdatera.Name = "btnUppdatera";
            this.btnUppdatera.Size = new System.Drawing.Size(161, 23);
            this.btnUppdatera.TabIndex = 5;
            this.btnUppdatera.Text = "Visa alla böcker";
            this.btnUppdatera.UseVisualStyleBackColor = true;
            this.btnUppdatera.Click += new System.EventHandler(this.btnUppdateraMaskinen_Click);
            // 
            // btnFyllpåmaskin
            // 
            this.btnFyllpåmaskin.Location = new System.Drawing.Point(470, 439);
            this.btnFyllpåmaskin.Name = "btnFyllpåmaskin";
            this.btnFyllpåmaskin.Size = new System.Drawing.Size(141, 23);
            this.btnFyllpåmaskin.TabIndex = 6;
            this.btnFyllpåmaskin.Text = "Fyll på maskin";
            this.btnFyllpåmaskin.UseVisualStyleBackColor = true;
            this.btnFyllpåmaskin.Click += new System.EventHandler(this.btnFyllpåmaskin_Click);
            // 
            // Btn_UtlånadTill
            // 
            this.Btn_UtlånadTill.Location = new System.Drawing.Point(24, 122);
            this.Btn_UtlånadTill.Name = "Btn_UtlånadTill";
            this.Btn_UtlånadTill.Size = new System.Drawing.Size(112, 23);
            this.Btn_UtlånadTill.TabIndex = 7;
            this.Btn_UtlånadTill.Text = "Utlånad till";
            this.Btn_UtlånadTill.UseVisualStyleBackColor = true;
            this.Btn_UtlånadTill.Click += new System.EventHandler(this.Btn_UtlånadTill_Click);
            // 
            // VäljFunktionAttUtföra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(701, 474);
            this.Controls.Add(this.Btn_UtlånadTill);
            this.Controls.Add(this.btnFyllpåmaskin);
            this.Controls.Add(this.btnUppdatera);
            this.Controls.Add(this.btnLånaBok);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewAllaBöcker);
            this.Controls.Add(this.btnÅterlämnaBok);
            this.Name = "VäljFunktionAttUtföra";
            this.Text = "Bok Maskin";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAllaBöcker)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnÅterlämnaBok;
        private System.Windows.Forms.DataGridView dataGridViewAllaBöcker;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLånaBok;
        private System.Windows.Forms.Button btnUppdateraMaskinen;
        private System.Windows.Forms.Button btnUppdatera;
        private System.Windows.Forms.Button btnFyllpåmaskin;
        private System.Windows.Forms.Button Btn_UtlånadTill;
    }
}

