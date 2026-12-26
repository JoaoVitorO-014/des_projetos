<?php

$conecta = mysqli_connect ("localhost","root","","bdcadastro");

if ($conecta == false)
	{
		echo "Problemas na conexão....";
		exit;
	}
else
	{
		echo "Conexão realizada com sucesso....";
	}

?>