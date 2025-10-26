<%@ Page Title="" Language="C#" MasterPageFile="~/myMaster.Master" AutoEventWireup="true" CodeBehind="Afficher Employee.aspx.cs" Inherits="Gestion_Employee.Afficher_Employee" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:GridView ID="GridView1" runat="server" class="table table-striped" AllowPaging="true" PageSize="3" OnPageIndexChanging="GridView1_PageIndexChanging"></asp:GridView>
    <asp:GridView ID="GridView2" runat="server" class="table table-striped" AllowPaging="true" PageSize="3" OnPageIndexChanging="GridView2_PageIndexChanging">
    </asp:GridView>
    <asp:DataGrid ID="DataGrid1" runat="server"  class="table table-striped" AllowPaging="true" PageSize="3" OnPageIndexChanged="DataGrid1_PageIndexChanged">
    </asp:DataGrid>
    <asp:DataGrid ID="DataGrid2" runat="server"  class="table table-striped" AllowPaging="true" PageSize="3" OnPageIndexChanged="DataGrid2_PageIndexChanged">
    </asp:DataGrid>
</asp:Content>
