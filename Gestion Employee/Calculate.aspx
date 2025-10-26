<%@ Page Title="" Language="C#" MasterPageFile="~/myMaster.Master" AutoEventWireup="true" CodeBehind="Calculate.aspx.cs" Inherits="Gestion_Employee.Calculate" %>

<%@ Register Src="~/Calcilette_UC.ascx" TagPrefix="uc1" TagName="Calcilette_UC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <uc1:Calcilette_UC runat="server" ID="Calcilette_UC" />
            
        </div>
        <div style="text-align: center; width: 100%">

         <asp:Button Width="22%"  class="btn btn-success"  ID="btnRestituer" runat="server" Text="Se Restituer" OnClick="btnRestituer_Click"  />

        </div>

        <div class="form-group">
            <a href="Calculate.aspx">Calculate.aspx</a>
    <asp:Label style="text-align: center; display: block; margin-top: 15px; font-size: 18px" class="control-label label label-danger" ID="Resultat" runat="server" Text="Resultat"></asp:Label>
    </div>
</asp:Content>
