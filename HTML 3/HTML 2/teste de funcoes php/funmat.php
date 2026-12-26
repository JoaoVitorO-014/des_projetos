<?php

$num = -1000;
echo "valor original da variável = " . $num . "<br>";

echo "<hr>";

echo "valor decimal " . $num . " em binário = " . decbin ( $num ) . "<br>";
echo "valor decimal " . $num . " em octal   = " . decoct ( $num ) . "<br>";
echo "valor decimal " . $num . " em hexa    = " . dechex ( $num ) . "<br>";

echo "<hr>";

echo "valor binario " . $num . " em decimal = " . bindec ( $num ) . "<br>";
echo "valor octal   " . $num . " em decimal = " . octdec ( $num ) . "<br>";
echo "valor hexa    " . $num . " em decimal = " . hexdec ( $num ) . "<br>";

echo "<hr>";

echo "valor absoluto de " . $num . " = " . abs ( $num );


$num = 64;

echo "<hr>";
echo "valor aproximado de " . $num . " = " . floor ( $num );

echo "<hr>";
echo "valor aproximado de " . $num . " = " . ceil ( $num );

echo "<hr>";
echo "valor arredondado de " . $num . " = " . round ( $num, 3 );

echo "<hr>";
echo "raiz quadrada de " . $num . " = " . sqrt ( $num);

echo "<hr>";
echo "potenciação: = " . pow (5,4);

echo "<hr>";
echo "maior valor: = " . max (5,4, 23, 6, 78, 97, 4, 55);

echo "<hr>";
echo "menor valor: = " . min (5,4, 23, 6, 78, 97, 4, 55);



?>