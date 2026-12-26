<?php

include ("conecta.php");

$nome     = $_POST ["nome"];
$cidade   = $_POST ["cidade"];
$telefone = $_POST ["telefone"];

$sql = "insert into tbcadastro (id, nome, cidade, telefone) values (NULL, '$nome', '$cidade', '$telefone')";

$inserir = mysqli_query ($conecta, $sql);

if ($inserir == false)
	{
		echo "Não foi possível inserir o registro";
		echo mysqli_error(); 
		exit;
	}
else
	{
		echo "<br><br> Registro gravado com sucesso <br><br>";
		echo "<a href='inserir.html'> Voltar para cadastro de registros </a>";
	}

?>