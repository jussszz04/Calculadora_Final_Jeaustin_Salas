<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Calculadora.aspx.cs" Inherits="Calculadora_Final_Jeaustin_Salas.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title>Calculadora Web</title>

<link href="css/estilos.css" rel="stylesheet" />

</head>

<body>

<form id="form1" runat="server">

<div class="contenedor">

<h2>Calculadora Web</h2>

<asp:Label ID="Label1" runat="server" Text="Numero 1"></asp:Label>
<asp:TextBox ID="txtNumero1" runat="server" CssClass="caja"></asp:TextBox>

<asp:Label ID="Label2" runat="server" Text="Numero 2"></asp:Label>
<asp:TextBox ID="txtNumero2" runat="server" CssClass="caja"></asp:TextBox>

<asp:Label ID="Label3" runat="server" Text="Resultado"></asp:Label>
<asp:TextBox ID="txtResultado" runat="server" CssClass="caja" ReadOnly="true"></asp:TextBox>

<div class="botones">

<asp:Button ID="btnSumar" runat="server" Text="+" CssClass="boton" OnClick="btnSumar_Click" />

<asp:Button ID="btnRestar" runat="server" Text="-" CssClass="boton" OnClick="btnRestar_Click" />

<asp:Button ID="btnMultiplicar" runat="server" Text="*" CssClass="boton" OnClick="btnMultiplicar_Click" />

<asp:Button ID="btnDividir" runat="server" Text="/" CssClass="boton" OnClick="btnDividir_Click" />

<asp:Button ID="btnPotencia2" runat="server" Text="x²" CssClass="boton" OnClick="btnPotencia2_Click" />

<asp:Button ID="btnPotencia3" runat="server" Text="x³" CssClass="boton" OnClick="btnPotencia3_Click" />

<asp:Button ID="btnRaiz" runat="server" Text="√" CssClass="boton" OnClick="btnRaiz_Click" />

<asp:Button ID="btnFactorial" runat="server" Text="n!" CssClass="boton" OnClick="btnFactorial_Click" />

<asp:Button ID="btnFibonacci" runat="server" Text="Fibonacci" CssClass="boton" OnClick="btnFibonacci_Click" />

<asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="limpiar" OnClick="btnLimpiar_Click" />

</div>

</div>

</form>

</body>
</html>