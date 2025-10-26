<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="202WebForm2.aspx.cs" Inherits="Gestion_Employee._202WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css">

    <!-- jQuery library -->
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>

    <!-- Latest compiled JavaScript -->
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="form-group">
           <label class="control-label col-sm-2">Numéro Département: </label><asp:TextBox ID="txtNoDepartmenet"  min="1" class="form-control" width="20%" runat="server" TextMode="Number" ></asp:TextBox>
          <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNoDepartmenet" EnableClientScript="False" ErrorMessage="Veuillez Saisir Numéro De Département"></asp:RequiredFieldValidator>
    </div>
    <div class="form-group">
           <label class="control-label col-sm-2">Nom Département: </label><asp:TextBox ID="txtNomDept"  min="1" class="form-control" width="20%" runat="server"></asp:TextBox>
          <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtNomDept" EnableClientScript="False" ErrorMessage="Veuillez Saisir Le Nom Du Département"></asp:RequiredFieldValidator>
    </div>
    <div class="form-group">
            <label class="control-label col-sm-2">Location Département: </label><asp:TextBox ID="txtLocation"  min="1" class="form-control" width="20%" runat="server"></asp:TextBox>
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

            <asp:Button Width="22%"  class="btn btn-success" ID="btnSupprimer" runat="server" Text="Supprimer" OnClick="btnSupprimer_Click"  OnClientClick="return confirm('vous voulez vraiment supprimer ce departement?')" />

      <asp:Button Width="22%"  class="btn btn-success" ID="btnEnregistrer" runat="server" Text="Enregistrer" OnClick="btnEnregistrer_Click" />


        </div>

        <asp:GridView ID="gridDepartement" style="margin: 15px;" runat="server" class="table table-striped"  DataKeyNames="deptno" OnSelectedIndexChanged="gridDepartement_SelectedIndexChanged">
            <Columns>
                <asp:CommandField ShowSelectButton="True" />
            </Columns>
    </asp:GridView>

        <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" DataKeyNames="deptno" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
            <Columns>
                <asp:CommandField ButtonType="Button" ShowSelectButton="True" SelectText="Suppression" />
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

    </form>
</body>
</html>
