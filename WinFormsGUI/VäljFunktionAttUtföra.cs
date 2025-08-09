using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BookTravelersEntiteter;
using ServiceLagerKontroller;

namespace WinFormsGUI
{
    public partial class VäljFunktionAttUtföra : Form
    {
        private ServiceLayerKontroller ServiceLager;
        private Böcker SelectedBöcker;
        private Maskin valdMaskin;
        private Betalning prenumerant;


        public VäljFunktionAttUtföra(Maskin ValMaskin, Betalning prenumerant, ServiceLayerKontroller serviceLager)
        {
            InitializeComponent();
            ServiceLager = serviceLager;
            valdMaskin = ValMaskin;
            prenumerant = prenumerant;
        }

        private void btnUppdateraMaskinen_Click(object sender, EventArgs e)
        {
            UppdateraMaskinen();
        }

        private void UppdateraMaskinen()
        {  
           dataGridViewAllaBöcker.DataSource = new BindingList<Böcker>(ServiceLager.VisaAllaBöcker().Where(b=>b.Maskinen.PositionsID==valdMaskin.PositionsID).ToList());
        }

        private void btnLånaBok_Click(object sender, EventArgs e)
        {
            
            PrenumerationsKontroll prenumeration = new PrenumerationsKontroll(ServiceLager);
            prenumeration.Show();

            if (SelectedBöcker != null && !SelectedBöcker.Tillgänglig)
            {
                MessageBox.Show("Denna bok är ej tillgänglig");
                prenumeration.Close();
            }
            else if (SelectedBöcker != null && SelectedBöcker.Tillgänglig)
            {
                prenumeration.Close();
                SelectedBöcker.Tillgänglig = false;

            }
                UppdateraMaskinen();
        }

        private void btnÅterlämnaBok_Click(object sender, EventArgs e)
        {
            PrenumerationsKontroll preunumeration = new PrenumerationsKontroll(ServiceLager);

            preunumeration.Show();
            if (SelectedBöcker != null && SelectedBöcker.Tillgänglig != true)
            {
                preunumeration.Close();
                MessageBox.Show("Denna bok är nu returnerad och tillgänglig");

                SelectedBöcker.Tillgänglig = true;
            }

            else if (SelectedBöcker != null && SelectedBöcker.Tillgänglig)
            {

                MessageBox.Show("Går inte att återlämna en tillgänglig bok");
                preunumeration.Close();


            }
            UppdateraMaskinen();
        }

        private void dataGridViewAllaBöcker_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            SelectedBöcker = dataGridViewAllaBöcker.SelectedRows[0].DataBoundItem as Böcker;
           
            PrenumerationsKontroll BeOmPrenumeration = new PrenumerationsKontroll(ServiceLager);
            BeOmPrenumeration.Show();
            
        }

        private void btnFyllpåmaskin_Click(object sender, EventArgs e)
        {
            MaskinLoggaInForm maskinLoggaInForm = new MaskinLoggaInForm(ServiceLager, valdMaskin);
            maskinLoggaInForm.Show();
            UppdateraMaskinen();
        }

        private void Btn_UtlånadTill_Click(object sender, EventArgs e)
        {
            //LÄÄÄGG TILL LOGGAINFORM FÖR MASKINANSVARIG????
            //MaskinLoggaInForm maskinLoggaInFormen = new MaskinLoggaInForm(ServiceLager, valdMaskin);!!!!!!
            //maskinLoggaInFormen.Show();!!!!!
            UppdateraMaskinen();
            var UtlånadTill = ServiceLager.VisaUtlånadeBöcker(false);
            if (UtlånadTill != null && UtlånadTill.Count > 0)
            {
                if (SelectedBöcker != null && SelectedBöcker.Tillgänglig != true)
                {
                    string resenär = SelectedBöcker.Resenär != null
                        ? SelectedBöcker.Resenär.Förnamn + " " + SelectedBöcker.Resenär.Efternamn : "Okänd resenär";
                    MessageBox.Show($"{SelectedBöcker.Titel}  är utlånad till {resenär}");
                   // maskinLoggaInFormen.Show();!!!!!!!!!!!
                }
                else if(SelectedBöcker != null && SelectedBöcker.Tillgänglig != false)
                {
                    MessageBox.Show("Denna bok är ej utlånad");
                }
            }

            /*else
            {
                MessageBox.Show("Alla böcker är tillgängliga");
            }
            UppdateraMaskinen();*/
        }
    }
}
