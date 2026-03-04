<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="EJERCICIOSASP2.WebForm3" %>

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
        <asp:Label runat="server" Font-Bold="true" Text="Customer" /><br />
<asp:Table runat="server">
    <%-- 01: Zip Code --%>
    <asp:TableRow>
        <asp:TableCell>
            <asp:Label runat="server" Text="Zip Code" />
        </asp:TableCell>
        <asp:TableCell>
            <asp:TextBox runat="server" ID="txtZipCode" />
            <asp:RegularExpressionValidator runat="server"
                ControlToValidate="txtZipCode" Display="Dynamic"
                ForeColor="Red" SetFocusOnError="true"
                Text="* Zip code is invalid. Please enter a zip code of the form: #####."
                ValidationExpression="\d{5}" />
        </asp:TableCell>
    </asp:TableRow>

    <%-- 02: Phone --%>
    <asp:TableRow>
        <asp:TableCell>
            <asp:Label runat="server" Text="Phone" />
        </asp:TableCell>
        <asp:TableCell>
            <asp:TextBox runat="server" ID="txtPhone" />
            <asp:RegularExpressionValidator runat="server"
                ControlToValidate="txtPhone" Display="Dynamic"
                ForeColor="Red" SetFocusOnError="true"
                Text="* Phone number is invalid. Please enter a phone number of the form: ###-###-####."
                ValidationExpression="\d{3}-\d{3}-\d{4}" />
        </asp:TableCell>
    </asp:TableRow>

    <%-- 03: Email Address --%>
    <asp:TableRow>
        <asp:TableCell>
            <asp:Label runat="server" Text="Email Address" />
        </asp:TableCell>
        <asp:TableCell>
            <asp:TextBox runat="server" ID="txtEmailAddress" />
            <asp:RegularExpressionValidator runat="server"
                ControlToValidate="txtEmailAddress" Display="Dynamic"
                ForeColor="Red" SetFocusOnError="true"
                Text="* Email address is invalid. Please enter an email address of the form: xxx@yyy.zzz."
                ValidationExpression="\S+@\S+\.\S+" />
        </asp:TableCell>
    </asp:TableRow>

    <%-- 04: Password --%>
    <asp:TableRow>
        <asp:TableCell>
            <asp:Label runat="server" Text="Password" />
        </asp:TableCell>
        <asp:TableCell>
            <asp:TextBox runat="server" ID="txtPassword" />
            <asp:RegularExpressionValidator runat="server"
                ControlToValidate="txtPassword" Display="Dynamic"
                ForeColor="Red" SetFocusOnError="true"
                Text="* Password is invalid. Please enter a password between 5 and 10 characters in length."
                ValidationExpression="\S{5,10}" />
        </asp:TableCell>
    </asp:TableRow>
</asp:Table>

<asp:Button runat="server" ID="btnSave" OnClick="btnSave_Click" Text="Save" />
    </form>
</body>
</html>
