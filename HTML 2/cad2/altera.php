<html>
<head>
<title>Editar</title>
</head>
<body>
<?php 
            //Recebe os dados a serem editados
            $id       = $_POST ["id"];
            $nome     = $_POST ["nome"];
            $cidade   = $_POST ["cidade"];
            $telefone = $_POST ["telefone"];

?>

<h1>Alteração de dados</h1>

<form action="salva.php" method="post">
<!-- Jogamos os valores a serem editados dentro dos inputs no campo value -->
<input type="hidden" name="id"       value = "<?php echo $id; ?>"><br><br>
Nome....: <input type="text"   name="nome"     value = "<?php echo $nome; ?>"><br><br>
Cidade..: <input type="text"   name="cidade"   value = "<?php echo $cidade; ?>"><br><br>
Telefone: <input type="text"   name="telefone" value = "<?php echo $telefone; ?>"><br><br>
<input type="submit" value="Salvar alterações">
</form>

<br><br><br>
<a href="busca.html">voltar</a>

</body>
</html>
