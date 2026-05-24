<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AdSoyad.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
   <form id="form1" runat="server">
    <div>
        <h2>İş Başvuru Formu</h2>
        
        Ad: <asp:TextBox ID="txtAd" runat="server"></asp:TextBox><br /><br />
        Soyad: <asp:TextBox ID="txtSoyad" runat="server"></asp:TextBox><br /><br />
        
        Cinsiyet: 
        <asp:RadioButtonList ID="rblCinsiyet" runat="server" RepeatDirection="Horizontal">
            <asp:ListItem Text="Bay" Value="Bay"></asp:ListItem>
            <asp:ListItem Text="Bayan" Value="Bayan"></asp:ListItem>
        </asp:RadioButtonList><br />
        
        Pozisyon: 
        <asp:DropDownList ID="ddlPozisyon" runat="server">
            <asp:ListItem Text="Satış" Value="Satış"></asp:ListItem>
            <asp:ListItem Text="Muhasebe" Value="Muhasebe"></asp:ListItem>
            <asp:ListItem Text="Reklam" Value="Reklam"></asp:ListItem>
            <asp:ListItem Text="Personel" Value="Personel"></asp:ListItem>
        </asp:DropDownList><br /><br />
        
        Ücret: <asp:TextBox ID="txtUcret" runat="server"></asp:TextBox><br /><br />
        
        <asp:Button ID="btnGonder" runat="server" Text="Gönder" OnClick="btnGonder_Click" />
        <br /><br />
        <asp:Label ID="lblSonuc" runat="server"></asp:Label>
    </div>
</form>
</body>
</html>
