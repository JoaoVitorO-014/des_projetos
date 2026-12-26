<?php


$vetor1 = array(5);
$vetor2 = array(5);
$vetor3 = array(5);

$vetor1[1] = 10;
$vetor1[2] = 20;
$vetor1[3] = 30;
$vetor1[4] = 40;
$vetor1[5] = 50;

$vetor2[1] = 11;
$vetor2[2] = 21;
$vetor2[3] = 31;
$vetor2[4] = 41;
$vetor2[5] = 51;

for ($cont=1;$cont<=5;$cont++)
	{
		$vetor3[$cont] = $vetor1[$cont] + $vetor2[$cont];
		echo "Elemento " . $cont . " do vetor 1 = " . $vetor1[$cont] . "<br>";
		echo "Elemento " . $cont . " do vetor 2 = " . $vetor2[$cont] . "<br>";
		echo "Soma dos valores = " . $vetor3[$cont] . "<br><br>";
	}
	

?>