<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MainForm.aspx.cs" Inherits="WEBTRAIN4.MyForms.MainForm" Async="true" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form" runat="server">
        <div style="background-color:lightgreen">
            <asp:Image runat="server" ID="ImageLogo" ImageUrl="~/Resources/Logo.jpg" Width="100px" Height="100px"/>
            <asp:TextBox ID="SearchTB" runat="server" AutoPostBack="true" OnTextChanged="SearchTB_TextChanged"></asp:TextBox>
        </div>
        <h1>Сотрудники</h1>
        <div style="overflow-x:scroll">

            <asp:Label ID="NoWorker" runat="server" Text="Нет сотрудников"></asp:Label>
            <asp:ListView ID="LWWorker" runat="server">
                <ItemTemplate>
                    <div style="background-color:lightgreen; border: 5px solid #FFFFFF; display:table-cell">
                        <p><%# Eval("FirstName") %> <%# Eval("LastName") %></p>
                        <p><%# Eval("MiddleName") %></p>
                        <p><%# Eval("Post") %></p>
                        <p><%# Eval("Email") %></p>
                        <p><%# Eval("Phone") %></p>
                        <p><%# Eval("DateOfBirth") %></p>
                        <asp:Button ID="BtnQR" runat="server" OnClick="BtnQR_Click" Text="QRCode" CommandArgument='<%# Eval("Id") %>'/>
                    </div>
                </ItemTemplate>
            </asp:ListView>

        </div>
        <h1>Календарь</h1>
        <div>


            <asp:Calendar ID="Calendar" runat="server" DayNameFormat="FirstLetter" OnDayRender="Calendar_DayRender">
                <TitleStyle BackColor="LightGreen" />
                <WeekendDayStyle ForeColor="Red" />
            </asp:Calendar>


        </div>
        <h1>События</h1>
        <div style="overflow-y:scroll; height:300px">

            <asp:Label ID="NoEvents" runat="server" Text="Нет событий"></asp:Label>
            <asp:ListView ID="LWEvents" runat="server">
                <ItemTemplate>
                    <div style="background-color:lightgreen; display: table">
                        <p><%# Eval("Name") %></p>
                        <p><%# Eval("DateOfStart") %> <%# Eval("MainWorker") %></p>
                        <asp:Button ID="BtnCal" runat="server" OnClick="BtnCal_Click" Text="Добавить в календарь" CommandArgument='<%# Eval("Id") %>' />
                    </div>
                    <div style="background-color:white">
                        <p></p>
                    </div>
                </ItemTemplate>
            </asp:ListView>

        </div>
        <h1>Новости</h1>
        <div style="overflow-y:scroll; height:300px">

            <asp:Label ID="NoNews" runat="server" Text="Нет новостей"></asp:Label>
            <asp:ListView ID="LWNews" runat="server">
                <ItemTemplate>
                    <div style="background-color: gray; width:200px; height:300px">
                        <p></p>
                    </div>
                    <div style="background-color:lightgreen; display: table; width:200px; height:300px">
                        <p><%# Eval("Name") %></p>
                        <p><%# Eval("Description") %></p>
                        <p><%# Eval("Date") %></p>
                    </div>
                </ItemTemplate>
            </asp:ListView>

        </div>
    </form>
</body>
</html>
