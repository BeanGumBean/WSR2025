<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WEBTRAIN4.MyForms.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Content runat="server" ID="Content1" ContentPlaceHolderID="MainContent">
                <!-- Встроенный PDF-ридер 
                <object data="<%= ResolveUrl("~/path/to/contract.pdf") %>" type="application/pdf" height="600" width="100"></object> -->

                <!-- Поле для подписи -->
                <textarea id="signatureField" name="signature" rows="4" cols="50"></textarea>

                <!-- Кнопка подписания -->
                <button type="submit" id="signButton" runat="server">Подписать договор</button>

                <!-- Уведомление об успешном подписании -->
                <div id="successMessage" style="display:none;">
                    <p>Договор успешно подписан!</p>
                </div>
            </asp:Content>
        </div>
    </form>
</body>
</html>
