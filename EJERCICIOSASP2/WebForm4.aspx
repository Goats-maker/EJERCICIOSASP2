<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm4.aspx.cs" Inherits="EJERCICIOSASP2.WebForm4" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:Label runat="server" Font-Bold="true" Text="Category" /><br />
<asp:TextBox runat="server" ID="txtCategory" />
<asp:CustomValidator runat="server" ID="cuvCategory"
    ControlToValidate="txtCategory" Display="Dynamic" ForeColor="Red"
    OnServerValidate="cuvCategory_ServerValidate" SetFocusOnError="true"
    Text=" * Category is invalid. Please enter Clothing, Footwear, or Accessories." /><br />
<asp:Button runat="server" ID="btnSave" OnClick="btnSave_Click"
    Text="Save" />
    </form>
</body>
</html>
