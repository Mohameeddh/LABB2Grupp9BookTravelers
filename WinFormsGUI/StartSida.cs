using BookTravelersEntiteter;
using ServiceLagerKontroller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WinFormsGUI
{
    public partial class StartSida : Form
    {

        private ServiceLayerKontroller serviceLager = new ServiceLayerKontroller();
        private Maskin valdMaskin;
        private Betalning prenumerant;
        public StartSida()
        {
            InitializeComponent();
            serviceLager.Seed();
        }

        private void Btn_Maskin1Valdes_Click(object sender, EventArgs e)
        {
            var maskin = serviceLager.HämtaMaskiner().FirstOrDefault(m => m.PositionsID == 9);
            if (maskin != null)
            {
                VäljFunktionAttUtföra väljFunktionMaskin1 = new VäljFunktionAttUtföra(maskin, prenumerant, serviceLager);
                väljFunktionMaskin1.Show();
               
            }
            else
            {
                MessageBox.Show("Det finns ingen maskin");
            }
        }

        private void Btn_Maskin2Valdes_Click(object sender, EventArgs e)
        {
            var maskin = serviceLager.HämtaMaskiner().FirstOrDefault(m => m.PositionsID == 5);
            if (maskin != null)
            {
                VäljFunktionAttUtföra väljFunktionMaskin1 = new VäljFunktionAttUtföra(maskin, prenumerant, serviceLager);
                väljFunktionMaskin1.Show();

            }
            else
            {
                MessageBox.Show("Det finns ingen maskin");
            }
        }

        private void Btn_Maskin3Valdes_Click(object sender, EventArgs e)
        {
            var maskin = serviceLager.HämtaMaskiner().FirstOrDefault(m => m.PositionsID == 3);
            if (maskin != null)
            {
                VäljFunktionAttUtföra väljFunktionMaskin1 = new VäljFunktionAttUtföra(maskin, prenumerant, serviceLager);
                väljFunktionMaskin1.Show();

            }
            else
            {
                MessageBox.Show("Det finns ingen maskin");
            }
        }

        private void Btn_Avbryt_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
