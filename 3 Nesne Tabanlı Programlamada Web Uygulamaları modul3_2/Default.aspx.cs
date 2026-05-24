using System;
using System.Web.UI;

namespace AdSoyad
{
    
    public partial class Default : System.Web.UI.Page
    {
      
   
protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGonder_Click(object sender, EventArgs e)
        {
            lblSonuc.Text = "Başvurunuz alındı: " + txtAd.Text + " " + txtSoyad.Text +
                            "<br/>Pozisyon: " + ddlPozisyon.SelectedValue +
                            "<br/>Cinsiyet: " + rblCinsiyet.SelectedValue +
                            "<br/>Ücret: " + txtUcret.Text + " TL";
        }
    }
}