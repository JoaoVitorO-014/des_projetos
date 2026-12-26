<?php

/*
$notas = [4, 7, 2, 5, 9];

for ($c=0 ; $c<=4 ; $c++)
	echo $notas[$c] . "<br>";


for ($c=4 ; $c>=0 ; $c--)
	echo $notas[$c] . "<br>";


$teste[1] = 3;
$teste[2] = 6;
$teste[3] = 9;

echo $teste[3];

echo "<hr>";

*/

$texto = $_POST ["texto"];

echo "palavra digitada = " . $texto;

$x = strlen($texto);

/*echo $x . "<br><br>"; */


for ($c=0 ; $c<=($x-1) ; $c++)
{
	$vettexto[$c] = substr($texto,$c,1);
/*	echo $vettexto[$c] . "<br>"; */
}


echo "<hr>";

echo "No mundo invertido = <h1>";

for ($c=($x-1);$c>=0;$c--)
	echo $vettexto[$c];

echo "</h1>"


?>