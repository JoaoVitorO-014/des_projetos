<?php 

	echo "<h1>Exclusão de Registro</h1>";

    //recebe o id dos dados que serão apagados
    $id = $_POST ["id"];

    //estabelece a conexão
	include ("conecta.php");

    //Executa a query
    $sql = "DELETE FROM tbcadastro WHERE id=".$id;
    $remove = mysqli_query($conecta, $sql);
    //Se falhou, redireciona para exibe.php com remove igual a false 

	
	if($remove == false )
		echo "Problemas na operacao. Registro nao excluido";
	else
		echo "Registro excluido com sucesso";
		 
	echo "<br><br><br><a href='busca.html'>Voltar para a busca</a>";	
?>
