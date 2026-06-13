<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="hotelregp5.aspx.cs" Inherits="project1.hotelregp5" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <div>
            <asp:Label ID="Label1" runat="server" BackColor="#00CCFF" BorderColor="#0066FF" BorderStyle="Solid" Font-Bold="True" Font-Italic="True" Font-Names="Algerian" Font-Overline="False" Font-Size="X-Large" ForeColor="#FF0066" style="margin-left: 374px" Text="Hotel Registration     " Width="410px"></asp:Label>
            <br />
            <br />
            <br />
&nbsp;&nbsp;
            <asp:Label ID="Label2" runat="server" Text="Name"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <br />
            <br />
            <br />
&nbsp;&nbsp;
            <asp:Label ID="Label3" runat="server" Text="Room Type"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:RadioButton ID="RadioButton1" runat="server" Text="Delux" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:RadioButton ID="RadioButton2" runat="server" Text="Ordinary" />
            <br />
            <br />
&nbsp;&nbsp;
            <asp:Label ID="Label4" runat="server" Text="amenities"></asp:Label>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:CheckBox ID="CheckBox1" runat="server" Text="AC" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:CheckBox ID="CheckBox2" runat="server" Text="Computer" />
            <br />
            <br />
            <br />
            <asp:Label ID="Label5" runat="server" Text="output"></asp:Label>
            <br />
            <br />
        </div>
        <asp:Button ID="Button1" runat="server" Text="Register" OnClick="Button1_Click" />
    </form>
</body>
</html>
