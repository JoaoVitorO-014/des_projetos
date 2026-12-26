<?php

echo "Teste de funções de string <br><br>";

$numero = number_format(33250.567,2,",",".");
echo "R$ " . $numero;






echo "<hr>";

$texto = "   escola   ";
$texto2 = "Temos aula na " . trim($texto) . " no dia de hoje";
 
echo $texto2;

echo "<hr>";


echo str_repeat("ana ",32); 

echo "<hr>";




echo strlen(trim($texto));
echo "<hr>";

$nome = "Ana";
echo strtolower($nome) . "<br>";
echo strtoupper($nome);
echo "<hr>";

$data = "19/09/2017";
echo "dia = " . substr($data,0,2) . "<br>";
echo "mes = " . substr($data,3,2) . "<br>";
echo "ano = " . substr($data,6,4) . "<br>";







?>