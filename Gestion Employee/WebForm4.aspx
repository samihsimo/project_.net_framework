<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm4.aspx.cs" Inherits="Gestion_Employee.WebForm4" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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

   

    
        <asp:GridView ID="gridDepartement" runat="server" OnSelectedIndexChanged="gridDepartement_SelectedIndexChanged" DataKeyNames="deptno" AutoGenerateSelectButton="True">
            <Columns>
                <asp:CommandField ButtonType="Button" ShowSelectButton="True" />
            </Columns>
           
        </asp:GridView>

    </div>
    </form>
</body>
</html>
