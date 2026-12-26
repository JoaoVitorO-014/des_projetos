<?php

date_default_timezone_set ("America/Sao_Paulo");



echo "Valor do timestamp agora: " . time();

echo "<hr>";



echo "Valor do timestamp para 01/01/1970 00:00:00: " . mktime(0,0,0,1,1,1970) . "<br>";

echo "Valor do timestamp para 12/10/2004 15:35:00: " . mktime(15,35,0,10,12,2004) . "<br>";


$entrada = mktime(10,15,30,9,24,2021);
$saida = mktime (16,45,0,9,24,2021);

$temposeg = $saida - $entrada;
echo "tempo em segundos: " . $temposeg . "<br>";
echo "tempo em minutos.: " . ($temposeg/60) . "<br>";
echo "tempo em horas...: " . (($temposeg/60)/60) . "<br>";



echo "<hr>";

If (checkdate(9, 24, 2021))
	echo "Data Válida";
else
	echo "Data Inválida";

echo "<hr>";



echo "hora atual...: " . date("H",time()) . "<br>";
echo "minuto atual.: " . date("i",time()) . "<br>";
echo "segundo atual: " . date("s",time()) . "<br>";

echo "<br>";

echo "dia atual...: " . date("d",time()) . "<br>";
echo "mes atual...: " . date("m",time()) . "<br>";
echo "ano atual...: " . date("Y",time()) . "<br>";

echo "<hr>";



?>