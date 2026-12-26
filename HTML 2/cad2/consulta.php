<html>
<head>
<meta charset="utf-8">
</head>

<body>

<h1> CONSULTA DE REGISTROS </h1>

<table border=1>
<tr>
<td>Código</td>
<td>Nome</td>
<td>Cidade</td>
<td>telefone</td>
</tr>

<?php

include ("conecta.php");
$sql = "SELECT * FROM tbcadastro";
$consulta = mysqli_query ($conecta,$sql);
if ($consulta == false)
	{
			echo "Erro ao realizar a consulta";
			exit;
	}

while ( $dados = mysqli_fetch_assoc($consulta))
	{
		echo "<tr>";
		echo "<td>" . $dados['id'] . "</td>";
		echo "<td>" . $dados['nome'] . "</td>";
		echo "<td>" . $dados['cidade'] . "</td>";
		echo "<td>" . $dados['telefone'] . "</td>";
		echo "</tr>";
	}

?>

</table>

<br><br><br>
<a href="principal.html"> Voltar para menu principal </a>

</body>
</html>