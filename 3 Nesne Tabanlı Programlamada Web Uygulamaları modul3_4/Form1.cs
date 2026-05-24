using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hesap2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                
                ServiceReference1.ServiceClient client = new ServiceReference1.ServiceClient();

                
                int anaPara = int.Parse(txtAnaPara.Text);
                int vade = int.Parse(txtTur.Text);

                int tur = cmbKrediTuru.SelectedIndex;

                
                double aylikOdeme = client.KrediAylikTutar(anaPara, tur, vade);
                double toplamOdeme = aylikOdeme * vade;

               
                lblAylikOdeme.Text = "Aylık Ödeme Tutan: " + aylikOdeme.ToString("F2") + " TL";
                lblToplamOdeme.Text = "Toplam Ödeme Tutan: " + toplamOdeme.ToString("F2") + " TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz ve geçerli sayısal değerler giriniz!");
            }
        }
    }
}
