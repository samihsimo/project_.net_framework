<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OperationsUC.ascx.cs" Inherits="Gestion_Employee.OperationsUC" %>

<div class="form-group">
    <label class="control-label col-sm-2">Opérations: </label>
    <asp:RadioButton id="rdAdd" css="form-control" GroupName="radiosOperations" runat="server" Text="Addition" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
    <asp:RadioButton id="rdSuostrait" css="form-control" GroupName="radiosOperations" runat="server" Text="Soustraction" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
    <asp:RadioButton id="rdMulti" css="form-control" GroupName="radiosOperations" runat="server" Text="Multiplication" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
    <asp:RadioButton id="rdDivision" css="form-control" GroupName="radiosOperations" runat="server" Text="Division" OnCheckedChanged="radiosOperations_SelectedIndexChanged" AutoPostBack="true"/>
    
</div>