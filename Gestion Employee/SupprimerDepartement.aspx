<%@ Page Title="" Language="C#" MasterPageFile="~/myMaster.Master" AutoEventWireup="true" CodeBehind="SupprimerDepartement.aspx.cs" Inherits="Gestion_Employee.SupprimerDepartement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:DataGrid ID="GridDepartemnet"  class="table table-striped" DataKeyField="deptno"  runat="server" OnSelectedIndexChanged="GridDepartemnet_SelectedIndexChanged">
        <Columns>
            <asp:ButtonColumn CommandName="Select" Text="Supprimer"></asp:ButtonColumn>
        </Columns>
    </asp:DataGrid>



</asp:Content>
