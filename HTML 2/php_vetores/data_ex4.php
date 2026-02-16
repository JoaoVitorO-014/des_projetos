<html>

<head>
<meta charset="UTF-8">
</head>

<body>

<?php

$data1 = $_POST["data1"];
$data2 = $_POST["data2"];

$dia1 = substr($data1,0,2);
$mes1 = substr($data1,3,2);
$ano1 = substr($data1,6,4);

$dia2 = substr($data2,0,2);
$mes2 = substr($data2,3,2);
$ano2 = substr($data2,6,4);

if (checkdate($mes1,$dia1,$ano1))
	{
		echo "1ª data digitada é válida";
	}
else
	{
		echo "1ª data digitada é inválida";
		exit;
	}

echo "<br><br>";

if (checkdate($mes2,$dia2,$ano2))
	{
		echo "2ª data digitada é válida";
	}
else
	{
		echo "2ª data digitada é inválida";
		exit;
	}

echo "<br><br>";

$valor_data1 = mktime(0,0,0,$mes1,$dia1,$ano1);
$valor_data2 = mktime(0,0,0,$mes2,$dia2,$ano2);

echo "timestamp da data1: " . $valor_data1 . "<br>";
echo "timestamp da data2: " . $valor_data2 . "<br>";

if ($valor_data1 > $valor_data2)
	{
		$maior_data = $valor_data1;
		$menor_data = $valor_data2;
	}
else if ($valor_data2 > $valor_data1)
	{
		$maior_data = $valor_data2;
		$menor_data = $valor_data1;
	}
else
	{
		echo "datas iguais!";
		exit;
	}

echo "<br><br>";

$segundos = $maior_data - $menor_data;
echo "diferença em segundos entre as datas: " . $segundos . "<br><br>";

$minutos = $segundos / 60;
echo "diferença em minutos entre as datas: " . floor($minutos) . "<br><br>";

$horas = $minutos / 60;
echo "diferença em horas entre as datas: " . floor($horas) . "<br><br>";

$dias = $horas / 24;
echo "diferença em dias entre as datas: " . floor($dias) . "<br><br>";

$meses = $dias / 30;
echo "diferença em meses entre as datas: " . floor($meses) . "<br><br>";

$anos = $meses / 12;
echo "diferença em anos entre as datas: " . floor($anos) . "<br><br>";
 
?>

</body>

</html>