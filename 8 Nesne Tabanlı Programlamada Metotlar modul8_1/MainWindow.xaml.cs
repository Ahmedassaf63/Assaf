using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HesaplamaUygulamasi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, RoutedEventArgs e)
        {
            // Metodu çağırıyoruz
            islem();
        }

        // Özel islem metodunu buraya, parantezlerin dışına ekliyoruz
        public void islem()
        {
            // 1.sayı ve 2.sayı kutularından değerleri alıp topluyoruz
            double sayi1 = double.Parse(textBox1.Text);
            double sayi2 = double.Parse(textBox2.Text);

            double sonuc = sayi1 + sayi2;

            // Sonucu 3. kutuya yazdırıyoruz
            textBox3.Text = sonuc.ToString();
        }
    }
}