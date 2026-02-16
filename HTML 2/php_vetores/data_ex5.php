<html>

<head>
<meta charset="utf-8">
</head>

<body>

<?php

date_default_timezone_set('America/Sao_Paulo');

$data = time();
echo "Valor do timestamp: " . $data;
echo "<br><br>";

$hora = date("G",$data);
echo "Hora: " . $hora;
echo "<br><br>";


if ($hora <= 12)
	$saudacao = "Bom dia, hoje é  ";
else if ($hora <= 18)
	$saudacao = "Boa tarde, hoje é ";
else
	$saudacao = "Boa noite, hoje é ";
	
echo "Saudação: " . $saudacao;
echo "<br><br>";
	
	
$semana = date("w",$data);
echo "número do dia da semana = " . $semana;
echo "<br><br>";	
	
switch ($semana)
	{
		case 0:
			$diasem = "domingo, ";
			break;
		case 1:
			$diasem = "segunda-feira, ";
			break;
		case 2:
			$diasem = "terça-feira, ";
			break;
		case 3:
			$diasem = "quarta-feira, ";
			break;
		case 4:
			$diasem = "quinta-feira, ";
			break;
		case 5:
			$diasem = "sexta-feira, ";
			break;
		case 6:
			$diasem = "sábado, ";
			break;
		default:
			echo "erro";
			break;
	}
	
echo "Dia da semana por extenso: " . $diasem;
echo "<br><br>";	

$dia = date("j",$data);
echo "Dia do mes: " . $dia;
echo "<br><br>";	


$mes = date("n",$data);

switch ($mes)
	{
		case 1:
			$mesext = " de Janeiro de ";
			break;
		case 2:
			$mesext = " de Fevereiro de ";
			break;
		case 3:
			$mesext = " de Março de ";
			break;
		case 4:
			$mesext = " de Abril de ";
			break;
		case 5:
			$mesext = " de Maio de ";
			break;
		case 6:
			$mesext = " de Junho de ";
			break;
		case 7:
			$mesext = " de Julho de ";
			break;
		case 8:
			$mesext = " de Agosto de ";
			break;
		case 9:
			$mesext = " de Setembro de ";
			break;
		case 10:
			$mesext = " de Outubro de ";
			break;
		case 11:
			$mesext = " de Novembro de ";
			break;
		case 12:
			$mesext = " de Dezembro de ";
			break;
			
	}

echo "Mes por extenso: " . $mesext;
echo "<br><br>";

$ano = date("Y",$data);
echo "Ano com 4 digitos: " .$ano;
echo "<br><br>";
	
$resultado_final = $saudacao . $diasem . $dia . $mesext . $ano;

echo "<font size=7 color='red'><hr>";
echo $resultado_final;
echo "<hr></font>";
	
	
?>

</body>

</html>





