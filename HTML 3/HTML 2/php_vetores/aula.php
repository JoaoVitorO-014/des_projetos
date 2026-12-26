<?php

$v1 [1] = "janeiro";
$v1 [2] = "fevereiro";
$v1 [3] = "março";
$v1 [4] = "abril";
$v1 [5] = "maio";

for ($c=1;$c<=5;$c++)
	echo $v1[$c] . "<br>";

echo "<hr>";

$n = 5;

for ($c=1;$c<=10;$c++)
	$tab [$c] = $c * $n;

for ($c=1;$c<=10;$c++)
	echo $c . " x " . $n . " = " . $tab [$c] . "<br>";

?>