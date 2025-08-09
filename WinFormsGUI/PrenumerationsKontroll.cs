using ServiceLagerKontroller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsGUI
{
    public partial class PrenumerationsKontroll : Form
    {
        private ServiceLayerKontroller ServiceLager;
        public PrenumerationsKontroll(ServiceLayerKontroller serviceLayer)
        {
            InitializeComponent();
            ServiceLayer = serviceLayer;
        }
        public ServiceLayerKontroller ServiceLayer { get; }

        private void btn_Avbryt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Fortsätt_Click(object sender, EventArgs e)
        {
            var betalning = ServiceLayer.VisaPrenumeration(txt1.Text);

            if (betalning != null && betalning.BetalningsId.ToString() == txt1.Text)
            {
                MessageBox.Show($"Välkommen {betalning.Resenär.Förnamn} välj bok att låna eller återlämna ");
                this.Close();
                
            }
            else
            {
                MessageBox.Show("Du har tyvärr ingen prenumeration!");
            }

            
        }
    }
    
}
