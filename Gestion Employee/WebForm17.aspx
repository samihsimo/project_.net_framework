<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm17.aspx.cs" Inherits="Gestion_Employee.WebForm17" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="deptno" ForeColor="#333333" GridLines="None" BorderStyle="Solid" ShowFooter="True">
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <Columns>
                <asp:TemplateField HeaderText="deptno" SortExpression="deptno">
                    <EditItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("deptno") %>'></asp:Label>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Labeldeptno" runat="server" Text='<%# Bind("deptno") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="TextBoxdeptno" runat="server"></asp:TextBox>  
                        <asp:RequiredFieldValidator ControlToValidate="TextBoxdeptno" ID="RequiredFieldValidator1" runat="server" ErrorMessage="RequiredFieldValidator" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ndep" SortExpression="ndep">
                    <FooterTemplate>
                        <asp:TextBox ID="TextBoxndep" runat="server"></asp:TextBox>  
                        <asp:RequiredFieldValidator ControlToValidate="TextBoxndep" ID="RequiredFieldValidator11" runat="server" ErrorMessage="RequiredFieldValidator" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </FooterTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ndep") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Labelndep" runat="server" Text='<%# Bind("ndep") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="location" SortExpression="location">
                     <FooterTemplate>
                        <asp:TextBox ID="TextBoxlocation" runat="server"></asp:TextBox>  
                        <asp:RequiredFieldValidator ControlToValidate="TextBoxlocation" ID="RequiredFieldValidator111" runat="server" ErrorMessage="RequiredFieldValidator" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </FooterTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("location") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Labellocation" runat="server" Text='<%# Bind("location") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="choisir">
                    <FooterTemplate>
                        <asp:Button ID="Button22" runat="server" Text="Ajouter" OnClick="Button22_Click" />
                    </FooterTemplate>
                    <EditItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" />
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckBox1" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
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
    </div>
        <asp:Button ID="Button1" runat="server" Text="SUPPRESSION Multiple" OnClick="Button1_Click" />
        <asp:Button ID="Button23" runat="server" OnClick="Button23_Click" Text="copier table" />
        <asp:Button ID="Button24" runat="server" Text="Button" OnClick="Button24_Click" />
        <asp:GridView ID="GridView2" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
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
    </form>
</body>
</html>
