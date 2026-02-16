<?php 

	echo "<h1>Alteração de Registro</h1>";


    //Recebe os dados com as alterações feitas
    $id           = $_POST["id"];
    $novonome     = $_POST["nome"];
    $novocidade   = $_POST["cidade"];
    $novotelefone = $_POST["telefone"];

    //Estabelece a conexão com o mysql
	include ("conecta.php");

    //Executa a atualização no banco de dados
    $sql = "UPDATE tbcadastro SET nome='" . $novonome . "', cidade='" . $novocidade . "', telefone='" . $novotelefone .  "' WHERE id=".$id;
    $update = mysqli_query($conecta, $sql);

    //Se não deu certo, redireciona pra exibe.php com alteracao igual a false
    if($update == false )
		echo "Problemas na operacao. Registro nao alterado";
	else
		echo "Registro alterado com sucesso";
		
	echo "<br><br><br><a href='busca.html'>Voltar para a busca</a>";	

?>
