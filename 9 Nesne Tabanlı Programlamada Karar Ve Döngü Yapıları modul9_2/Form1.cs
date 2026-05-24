using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YerlesimPilani
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGoster_Click(object sender, EventArgs e)
        {
            // Listeyi her basışta temizleyelim ki üst üste binmesin
            lstSonuc.Items.Clear();

            // Kullanıcının girdiği kat numarasını alalım
            string kat = txtKatNo.Text;

            if (kat == "0")
            {
                lstSonuc.Items.Add("Zemin Kat: Kantin, Güvenlik, Danışma");
            }
            else if (kat == "1")
            {
                lstSonuc.Items.Add("1. Kat: Müdür Odası, Öğretmenler Odası, 9-A Sınıfı");
            }
            else if (kat == "2")
            {
                lstSonuc.Items.Add("2. Kat: Muhasebe Lab., 10-A, 10-B, 10-C Sınıfları");
            }
            else if (kat == "3")
            {
                lstSonuc.Items.Add("3. Kat: Kütüphane, Bilgisayar Laboratuvarı, 12-A Sınıfı");
            }
            else
            {
                // Kullanıcı 0-3 dışında bir şey girerse uyaralım
                MessageBox.Show("Lütfen 0-3 arasında bir kat numarası giriniz.");
            }
        }
    }
}
