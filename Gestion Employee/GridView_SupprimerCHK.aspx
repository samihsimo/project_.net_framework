<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GridView_SupprimerCHK.aspx.cs" Inherits="Gestion_Employee.GridView_SupprimerCHK" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style>
        body{
            padding: 20px;
        }
    </style>
    <title></title>
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"/>

    <!-- jQuery library -->
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>

    <!-- Latest compiled JavaScript -->
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridView" runat="server" class="table table-striped"  AutoGenerateColumns="False" DataKeyNames="empno">
                <Columns>
                    <asp:TemplateField HeaderText="empno" SortExpression="empno">
                        <EditItemTemplate>
                            <asp:Label ID="lblEmpNo" runat="server" Text='<%# Eval("empno") %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblEmpNo" runat="server" Text='<%# Bind("empno") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="nom" SortExpression="nom">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtNom" runat="server" Text='<%# Bind("nom") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblNom" runat="server" Text='<%# Bind("nom") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="commission" SortExpression="commission">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("commission") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblCommission" runat="server" Text='<%# Bind("commission") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Fonction" SortExpression="Fonction">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("JOB") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblFonction" runat="server" Text='<%# Bind("JOB") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="mgr" SortExpression="mgr">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("mgr") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblMGR" runat="server" Text='<%# Bind("mgr") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="deptno" SortExpression="deptno">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("deptno") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblDeptNo" runat="server" Text='<%# Bind("deptno") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Séléctionner">
                        <EditItemTemplate>
                            <asp:CheckBox ID="CheckBoxSelect" runat="server" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="CheckBoxSelect" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
    </asp:GridView>
          <asp:Button class="btn btn-primary"  ID="btnDelete" runat="server" Text="Supprimer Les Elements Selectionnes" OnClick="btnDelete_Click"  />
                      <asp:Button class="btn btn-primary"  ID="btnSaveIntoFile" runat="server" Text="Sauvegarder selection dans un fichier" OnClick="btnSaveIntoFile_Click" />
                      <asp:Button class="btn btn-primary"  ID="btnInserer" runat="server" Text="Créer Une Copie" OnClick="btnInserer_Click" />

        </div>
    </form>
</body>
</html>
