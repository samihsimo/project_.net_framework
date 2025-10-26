<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Calcilette_UC.ascx.cs" Inherits="Gestion_Employee.Calcilette_UC" %>

<div class="form-group">
    <label class="control-label col-sm-2">Opérations: </label>
    <asp:RadioButton id="rdAdd" css="form-control" GroupName="radiosOperations" runat="server" Text="Addition" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
    <asp:RadioButton id="rdSuostrait" css="form-control" GroupName="radiosOperations" runat="server" Text="Soustraction" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
    <asp:RadioButton id="rdMulti" css="form-control" GroupName="radiosOperations" runat="server" Text="Multiplication" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
    <asp:RadioButton id="rdDivision" css="form-control" GroupName="radiosOperations" runat="server" Text="Division" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
</div>

<div class="form-group">
   <label class="control-label col-sm-2">Z1°: </label><asp:TextBox ID="txtZ1"  min="1" class="form-control" width="20%" runat="server" TextMode="Number" ></asp:TextBox>
    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtZ1" EnableClientScript="False" ErrorMessage="RequiredFieldValidator">Veuillez Saisir Un Numero</asp:RequiredFieldValidator>
</div>

<div class="form-group">
   <label class="control-label col-sm-2">Z2°: </label><asp:TextBox ID="txtZ2"  min="1" class="form-control" width="20%" runat="server" TextMode="Number" ></asp:TextBox>
    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtZ2" EnableClientScript="False" ErrorMessage="RequiredFieldValidator">Veuillez Saisir Un Numero</asp:RequiredFieldValidator>
</div>

<div class="form-group">
   <label class="control-label col-sm-2">Z3°: </label><asp:TextBox ID="txtResult" ReadOnly="true"  min="1" class="form-control" width="20%" runat="server" TextMode="Number" ></asp:TextBox>
</div>