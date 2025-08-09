using BookTravelersEntiteter;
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
    public partial class MaskinLoggaInForm : Form
    {
        private readonly Maskin maskin;
        private ServiceLayerKontroller ServiceLager;

        public MaskinLoggaInForm(ServiceLayerKontroller serviceLayer, Maskin maskin)
        {
            InitializeComponent();
            ServiceLager = serviceLayer;
            this.maskin = maskin;
        }
        public ServiceLayerKontroller ServiceLayer { get; }
       

        private void btnAvbrytInLogg_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnLoggaIn_Click(object sender, EventArgs e)
        {
            var hämtadMaskin = ServiceLayer.HämtaMaskin(maskin.PositionsID);
            if (hämtadMaskin.Lösenord.ToString() == textBox1.Text)
            {
                MessageBox.Show($"Välkommen {hämtadMaskin.MaskinAnsvariga.Förnamn} lägg till informationen om den nya boken!");
                FyllPåMaskin formFyllPåMaskin = new FyllPåMaskin(ServiceLayer, hämtadMaskin);
                formFyllPåMaskin.Show();
                this.Close();
            }

            else
            {
                MessageBox.Show("Fel lösenord!");
            }

           
            
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
