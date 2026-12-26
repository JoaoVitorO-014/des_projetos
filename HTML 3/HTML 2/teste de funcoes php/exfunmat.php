<?php

$x = 10;

echo "valor de " . $x . " em binário = " . decbin($x) . "<br>";
echo "valor de " . $x . " em octal   = " . decoct($x) . "<br>";
echo "valor de " . $x . " em hexa    = " . dechex($x) . "<br>";

echo "valor de 1010 binário em decimal = " . bindec(1010) . "<br>";
echo "valor de 12 octal em decimal   = " . octdec(12) . "<br>";
echo "valor de A (hexa) em decimal    = " . hexdec('a') . "<br>";

echo "<hr>";

echo "valor absoluto de número negativo (-4) = " . abs(-4);

echo "<hr>";

$x = 45.2342;

echo "parte inteira do número = " . floor ($x) . "<br>";
echo "valor inteiro mais próximo = " . ceil ($x) . "<br>";
echo "valor arredondado = " . round ($x,3) . "<br>";

echo "<hr>";

echo "raiz quadrada de 345 = " . sqrt(345) . "<br>";
echo "valor de 23 elevado à 4ª = " . pow(23,4) . "<br>";

echo "<hr>";

echo "maior valor dos números = " . max(2,45,6,77,9) . "<br>";
echo "menor valor dos números = " . min(2,45,6,77,9) . "<br>";


?>