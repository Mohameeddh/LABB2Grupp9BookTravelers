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
    public partial class FyllPåMaskin : Form
    {
        private ServiceLayerKontroller ServiceLager;
        private readonly Maskin maskin;


        public FyllPåMaskin(ServiceLayerKontroller serviceLayer, Maskin maskin)
        {
            InitializeComponent();
            ServiceLayer = serviceLayer;
            this.maskin = maskin;
        }

        public ServiceLayerKontroller ServiceLayer { get; }
        
        private void btnSpara_Click(object sender, EventArgs e)
        {
            Böcker NyBok = new Böcker();

            NyBok.Titel = txtTitel.Text;
            NyBok.Författare = txtFörfattare.Text;
            NyBok.Genre = txtGenre.Text;
            NyBok.Tillgänglig = true;
            NyBok.Maskinen = maskin;
            ServiceLayer.FyllPåMaskin(NyBok);
            
            this.Close();
        }

        private void btnAvbryt_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
