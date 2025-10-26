<%@ Page Title="" Language="C#" MasterPageFile="~/myMaster.Master" AutoEventWireup="true" CodeBehind="Calculate2.aspx.cs" Inherits="Gestion_Employee.Calculate2" %>

<%@ Register Src="~/OperationsUC.ascx" TagPrefix="uc1" TagName="OperationsUC" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:OperationsUC runat="server" ID="OperationsUC" />
    <div class="form-group">
   <label class="control-label col-sm-2">Z1°: </label><asp:TextBox ID="txtZ1"  min="1" class="form-control" width="20%" runat="server" TextMode="SingleLine" ></asp:TextBox>
    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtZ1" EnableClientScript="False" ErrorMessage="RequiredFieldValidator">Veuillez Saisir Un Numero</asp:RequiredFieldValidator>
</div>

<div class="form-group">
   <label class="control-label col-sm-2">Z2°: </label><asp:TextBox ID="txtZ2"  min="1" class="form-control" width="20%" runat="server" TextMode="SingleLine" ></asp:TextBox>
    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtZ2" EnableClientScript="False" ErrorMessage="RequiredFieldValidator">Veuillez Saisir Un Numero</asp:RequiredFieldValidator>
</div>

<div class="form-group">
   <label class="control-label col-sm-2">Z3°: </label><asp:TextBox ID="txtResult" ReadOnly="true"  min="1" class="form-control" width="20%" runat="server" TextMode="SingleLine" ></asp:TextBox>
</div>
        <asp:Label style="text-align: center; display: block; margin-top: 15px; font-size: 18px; display: none" class="control-label label label-danger" ID="labelMessage" runat="server" Text="Resultat"></asp:Label>
</asp:Content>