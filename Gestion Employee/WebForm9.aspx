<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm9.aspx.cs" Inherits="Gestion_Employee.WebForm9" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False"  AutoGenerateSelectButton="True" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" DataKeyNames="deptno" CellPadding="4" ForeColor="#333333" GridLines="None" >
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <Columns>
                   <asp:TemplateField HeaderText="deptno" SortExpression="deptno">
                    
                    <ItemTemplate>
                      <asp:Label ID="lbldeptno" runat="server" Text='<%# Bind("deptno") %>'></asp:Label>
                    
                       
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ndep" SortExpression="ndep">
                  
                    <ItemTemplate>
                        <asp:Label ID="lblndepo" runat="server" Text='<%# Bind("ndep") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="location" SortExpression="location">
                    
                    <ItemTemplate>
                        <asp:Label ID="lbllocation" runat="server" Text='<%# Bind("location") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

              
                <asp:TemplateField HeaderText="Masse" >
                    
                    <ItemTemplate>
                        <asp:Label ID="lblmasse" runat="server" Text='<%# Bind("masse_sal") %>'></asp:Label>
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
        <asp:GridView ID="GridView2" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView2_SelectedIndexChanged" BackImageUrl="s" ShowFooter="True">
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
            <Columns>
                 <asp:TemplateField ShowHeader="False">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="Select" Text="Select"></asp:LinkButton>
                    </ItemTemplate>
                     <FooterTemplate>
                         <asp:Button ID="Button1" runat="server" Text="Ajouter" OnClick="Button1_Click"/>
                     </FooterTemplate>
                </asp:TemplateField>
            
                <asp:TemplateField HeaderText="salaire" >
                    
                    <ItemTemplate>
                      <asp:Label ID="lblsal" runat="server" Text='<%# Bind("salaire") %>'></asp:Label>
                    
                       
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="Txtsalaire" runat="server"></asp:TextBox>
                    </FooterTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="empno" SortExpression="empno">
                     <FooterTemplate>
                        <asp:TextBox ID="Txtempno" runat="server"></asp:TextBox>
                    </FooterTemplate>
                    <ItemTemplate>
                      <asp:Label ID="lblempno" runat="server" Text='<%# Bind("empno") %>'></asp:Label>
                    
                       
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nom_employe" >
                     <FooterTemplate>
                        <asp:TextBox ID="Txtnom" runat="server"></asp:TextBox>
                    </FooterTemplate>
                    <ItemTemplate>
                      <asp:Label ID="lblnom" runat="server" Text='<%# Bind("nom") %>'></asp:Label>
                    
                       
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="commission" >
                     <FooterTemplate>
                        <asp:TextBox ID="Txtcommission" runat="server"></asp:TextBox>
                    </FooterTemplate>
                    <ItemTemplate>
                      <asp:Label ID="lblcom" runat="server" Text='<%# Bind("commission") %>'></asp:Label>
                    
                       
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="numero_dept" >
                     <FooterTemplate>
                        <asp:TextBox ID="Txtnum_dept" runat="server"></asp:TextBox>
                    </FooterTemplate>
                    <ItemTemplate>
                      <asp:Label ID="lbldeptno" runat="server" Text='<%# Bind("deptno") %>'></asp:Label>
                    
                       
                    </ItemTemplate>
                </asp:TemplateField>
                
                
                
            </Columns>
        </asp:GridView>
          </div>
        <asp:GridView ID="GridView3" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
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
