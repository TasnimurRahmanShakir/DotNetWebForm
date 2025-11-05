<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Test.aspx.cs" Inherits="WebForm.Test" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Label ID="Label1" runat="server"></asp:Label>
        <asp:Label ID="Label2" runat="server"></asp:Label>
        <div>
        </div>
        &nbsp;<asp:Button ID="Button1" runat="server" OnClick="Button1_Click1" Text="Increment" Width="75px" />
        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Decrement" Width="75px" />
        <p>
            &nbsp;</p>
    </form>
</body>
</html>
