<?php

$texto = "Bom dia";
$valor = 10;

$valor = 22;




echo "variável indexada = vetor ou array <br><br>";


$notas = [5, 6, 4, 8, 2, 9];

echo "1º elemento do vetor = " .$notas[0] . "<br>"; // exibe 5
echo "2º elemento do vetor = " .$notas[1] . "<br>"; // exibe 6
echo "3º elemento do vetor = " .$notas[2] . "<br>"; // exibe 4
echo "4º elemento do vetor = " .$notas[3] . "<br>"; // exibe 8
echo "5º elemento do vetor = " .$notas[4] . "<br>"; // exibe 2
echo "6º elemento do vetor = " .$notas[5] . "<br>"; // exibe 9



$notas2 = array(50, 60, 40, 80, 20, 90);

$notas3 = [
    "joao" => 5,
    "maria" => 6,
    "omar" => 4,
    "gabriela" => 8,
    "daniel" => 2,
    "lucia" => 9
];

echo "<hr>";

echo "Nota da Lúcia: " . $notas3['lucia'] . "<br>";
echo "Nota da Gabriela: " . $notas3['gabriela'] . "<br>";

echo "<hr>";


$meses = [1 => "Janeiro", 2 => "Fevereiro", 3 => "Março", 4 => "Abril"];

echo "mês 4 = " . $meses[4]; 





?>