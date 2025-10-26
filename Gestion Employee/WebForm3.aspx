<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="Gestion_Employee.WebForm3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="deptno" DataSourceID="SqlDataSource1" ForeColor="#333333" GridLines="None">
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <Columns>
                <asp:CommandField ShowDeleteButton="True" ShowEditButton="True" ShowSelectButton="True" />
                <asp:BoundField DataField="deptno" HeaderText="deptno" ReadOnly="True" SortExpression="deptno" />
                <asp:BoundField DataField="ndep" HeaderText="ndep" SortExpression="ndep" />
                <asp:BoundField DataField="location" HeaderText="location" SortExpression="location" />
            </Columns>
            <EditRowStyle BackColor="#999999" />
            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#E9E7E2" />
            <SortedAscendingHeaderStyle BackColor="#506C8C" />
            <SortedDescendingCellStyle BackColor="#FFFDF8" />
            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:fadilizakariaConnectionString %>" DeleteCommand="DELETE FROM [dept] WHERE [deptno] = @deptno" InsertCommand="INSERT INTO [dept] ([deptno], [ndep], [location]) VALUES (@deptno, @ndep, @location)" SelectCommand="SELECT * FROM [dept]" UpdateCommand="UPDATE [dept] SET [ndep] = @ndep, [location] = @location WHERE [deptno] = @deptno">
            <DeleteParameters>
                <asp:Parameter Name="deptno" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="deptno" Type="Int32" />
                <asp:Parameter Name="ndep" Type="String" />
                <asp:Parameter Name="location" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="ndep" Type="String" />
                <asp:Parameter Name="location" Type="String" />
                <asp:Parameter Name="deptno" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
    </form>
</body>
</html>
