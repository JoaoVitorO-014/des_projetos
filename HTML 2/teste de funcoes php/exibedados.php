<?php

echo "<h1>Exibição dos Dados</h1>";

$nome    = $_POST ["nome"];
$senha   = $_POST ["senha"];
$data    = $_POST ["data"];
$per1    = $_POST ["per1"];
$per2    = $_POST ["per2"];
$per3    = $_POST ["per3"];
$sexo    = $_POST ["sexo"];
$obs     = $_POST ["obs"];
$estado  = $_POST ["estado"];


echo "nome digitado = " .  $nome . "<br><br>";

echo "senha digitada = " . $senha . "<br><br>";

echo "data digitada = " .  $data . "<br><br>";

echo "manhã = " . $per1 . "<br>";
echo "tarde = " . $per2 . "<br>";
echo "noite = " . $per3 . "<br><br>";

echo "sexo = " . $sexo . "<br><br>";

echo "textão = " . $obs . "<br><br>";

echo "estado selecionado = " . $estado;


?>