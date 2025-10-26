<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm12.aspx.cs" Inherits="Gestion_Employee.WebForm12" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="deptno" DataSourceID="SqlDataSource1">
            <Columns>
                <asp:CommandField ShowDeleteButton="True" ShowEditButton="True" ShowSelectButton="True" />
                <asp:BoundField DataField="deptno" HeaderText="deptno" ReadOnly="True" SortExpression="deptno" />
                <asp:BoundField DataField="ndep" HeaderText="ndep" SortExpression="ndep" />
                <asp:BoundField DataField="location" HeaderText="location" SortExpression="location" />
            </Columns>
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
    </div>
    </form>
</body>
</html>
