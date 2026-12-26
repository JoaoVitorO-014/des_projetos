<?php 

	echo "<h1>Buscar Registro</h1>";

    include ("conecta.php");

    $id = $_POST ["id"];
	echo "codigo recebido: " . $id . "<br><br><br>";
	
    $sql = "SELECT * FROM tbcadastro where id=".$id;

    $consulta = mysqli_query($conecta, $sql);		
	
	$linhas = mysqli_affected_rows($conecta);
	
	if ($linhas == 0)
		{
	 		echo "Codigo nao cadastrado<br><br><br>"; 
			echo "<a href='busca.html'>Voltar</a>";
		}
	else
		{
			echo "Codigo cadastrado<br><br><br>";
			$dados = mysqli_fetch_assoc($consulta);
			echo "Codigo   = " . $dados['id'] . "<br>";
			echo "Nome     = " . $dados['nome'] . "<br>";
			echo "Cidade   = " . $dados['cidade'] . "<br>";
			echo "Telefone = " . $dados['telefone'] . "<br>";

			echo "<br><br>";
			
            // Cria um formulário para enviar os dados para a página de edição 
            // Colocamos os dados dentro input hidden
            echo "<form action='altera.php' method='post'>";
            echo "<input name='id' type='hidden' value='" .$dados['id']. "'>";
            echo "<input name='nome' type='hidden' value='" .$dados['nome']. "'>";
            echo "<input name='cidade' type='hidden' value='" .$dados['cidade']. "'>";
            echo "<input name='telefone' type='hidden' value='" .$dados['telefone']. "'>";
			echo "<input type='submit' value='Editar'>";
            echo "</form>";

            // Cria um formulário para excluir os dados 
            // Colocamos o id dos dados a serem removidos dentro do input hidden
            echo "<form action='exclui.php' method='post'>";
            echo "<input name='id' type='hidden' value='" .$dados['id']. "'>";
			echo "<input type='submit' value='Excluir'>";
            echo "</form>";
			
			echo "<br><br><br><a href='busca.html'>Voltar para a busca</a>";
		}
?>





