<?php

include ("fun.php");


echo "incio do programa";
echo "<hr>";

mensagem();
mensagem();

$resultado = exibe_soma (30,27);
echo "soma de valores = " . $resultado . "<br>";
$resultado = exibe_soma (15,75);
echo "soma de valores = " . $resultado . "<br>";

id();

echo "<br><br>";

tabuada(5);
tabuada(7);
tabuada(9);



echo "<hr>";
echo "final do programa";


?>