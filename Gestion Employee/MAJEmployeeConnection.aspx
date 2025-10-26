<%@ Page Title="" Language="C#" MasterPageFile="~/myMaster.Master" AutoEventWireup="true" CodeBehind="MAJEmployeeConnection.aspx.cs" Inherits="Gestion_Employee.MAJEmployeeConnection" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        table th {
            text-align: center;
            background-color: #408AB4;
        }
        body {
            overflow-x: hidden;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form-group">
    <asp:Label style="text-align: center; display: none;" class="control-label label label-danger" ID="lblMessage" runat="server" Text="Message Erreur"></asp:Label>
    </div>

    <div class="form-group">
            <label class="control-label col-sm-2">N°: </label><asp:TextBox ID="txtNumber"  min="1" class="form-control" width="20%" runat="server" TextMode="Number" ></asp:TextBox>
              <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNumber" EnableClientScript="False" ErrorMessage="RequiredFieldValidator"></asp:RequiredFieldValidator>

    </div>

    <div class="form-group">
            <label class="control-label col-sm-2">Nom: </label><asp:TextBox ID="txtNom" class="form-control" width="20%" runat="server" ></asp:TextBox></>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtNom" EnableClientScript="False" ErrorMessage="RequiredFieldValidator"></asp:RequiredFieldValidator>

    </div>

    <div class="form-group">
            <label class="control-label col-sm-2">Salaire: </label><asp:TextBox min="100" ID="txtSalaire" class="form-control" width="20%" runat="server" TextMode="Number" ></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSalaire" EnableClientScript="False" ErrorMessage="RequiredFieldValidator"></asp:RequiredFieldValidator>
  
    </div>

    <div class="form-group">
            <label class="control-label col-sm-2">Commission: </label><asp:TextBox min="0" ID="txtComimission" class="form-control" width="20%" runat="server" TextMode="Number" ></asp:TextBox>
            <br />
    </div>
    <div class="form-group">
            <label class="control-label col-sm-2">Job: </label><asp:TextBox ID="txtJob" class="form-control" width="20%" runat="server" ></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtJob" EnableClientScript="False" ErrorMessage="RequiredFieldValidator"></asp:RequiredFieldValidator>
   
    </div>
    <div class="form-group">
            <label class="control-label col-sm-2">MQR: </label><asp:DropDownList ID="cmbMQR" class="form-control" width="20%" runat="server"></asp:DropDownList><br/>
       </div>
    <div class="form-group">
            <label class="control-label col-sm-2">Département: </label> <asp:DropDownList ID="cmbDept"  width="20%" class="form-control" runat="server"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="cmbDept" EnableClientScript="False" ErrorMessage="RequiredFieldValidator"></asp:RequiredFieldValidator>    
    </div>



    <div class="form-group"  style="text-align: center; width: 100%">
        <asp:Button class="btn btn-primary" Width="19%"  ID="btnFirst" runat="server" Text="|<" OnClick="btnFirst_Click"  />
            
        <asp:Button  class="btn btn-primary"  Width="19%"  ID="btnPrevous" runat="server" Text="<" OnClick="btnPrevous_Click"  />
            
        <asp:Button  class="btn btn-primary"  Width="19%"  ID="btnNext" runat="server" Text=">" OnClick="btnNext_Click"  />
            
        <asp:Button class="btn btn-primary"  Width="19%"  ID="btnLast" runat="server" Text=">|" OnClick="btnLast_Click"  />
            
        </div>

    <div style="text-align: center; width: 100%">

    <asp:Button Width="22%"  class="btn btn-success"  ID="btnAdd" runat="server" Text="Ajouter" OnClick="btnAdd_Click"  />

            <asp:Button Width="22%"  class="btn btn-success" ID="btnModifier" runat="server" Text="Modifier" OnClick="btnModifier_Click"  />

            <asp:Button Width="22%"  class="btn btn-success" ID="btnSupprimer" runat="server" Text="Supprimer" OnClick="btnSupprimer_Click"  />

        </div>
    <div style="padding: 0px 20px; margin-top: 15px;">

    <asp:GridView ID="gridEmployee" class="table table-striped" runat="server" CellPadding="4" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" ForeColor="Black" GridLines="Horizontal" OnSelectedIndexChanged="gridEmployee_SelectedIndexChanged">
        
        <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
        <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
        <SelectedRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
        <SortedAscendingCellStyle BackColor="#F7F7F7" />
        <SortedAscendingHeaderStyle BackColor="#4B4B4B" />
        <SortedDescendingCellStyle BackColor="#E5E5E5" />
        <SortedDescendingHeaderStyle BackColor="#242121" />
        
    </asp:GridView>

        
        </div>
</asp:Content>
