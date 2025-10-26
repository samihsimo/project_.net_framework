<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="XML Operations.aspx.cs" Inherits="Gestion_Employee.XML_Operations" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style>
        body {
            padding: 20px;
        }
    </style>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css">

    <!-- jQuery library -->
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>

    <!-- Latest compiled JavaScript -->
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
            <div class="container">
    <div class="row justify-content-center">
        <div class="col-md-8">
            <div class="card">
                <div class="card-header"></div>
                <div class="card-body">
                    <label>Entrer Le Nom Du Fichier:   </label>  <asp:TextBox runat="server" ID="txtFichier"></asp:TextBox>
             <asp:Button class="btn btn-success"  ID="btnEcrire" runat="server" Text="Ecrire XML" OnClick="btnEcrire_Click" />
                    <asp:Button class="btn btn-default"  ID="btnLire" runat="server" Enabled="false" Text="Lire XML" OnClick="btnLire_Click" />
                                   <asp:Button class="btn btn-default"  ID="btnAlimenter" runat="server" Text="Alimenter La Table" OnClick="btnAlimenter_Click" />
                                                       <asp:Button class="btn btn-default"  ID="Button1" runat="server" Text="Alimenter La Table (Mode Déconnecté)" OnClick="Button1_Click" />

                    </div>
                <div class="card-footer">
                    <asp:GridView ID="gridDepartement" style="margin: 15px;" runat="server" class="table table-striped">
    </asp:GridView>
                    <asp:GridView ID="gridEmployee" style="margin: 15px;" runat="server" class="table table-striped">
    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</div>   
    </form>
</body>
</html>
