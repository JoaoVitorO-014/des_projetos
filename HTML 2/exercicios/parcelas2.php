<?php

$compra = $_POST ["compra"];
$frete  = $_POST ["frete"];
$mes    = $_POST ["mes"];
$qp     = $_POST ["qp"];

echo "<hr><h1>DADOS DE ENTRADA</h1>";

echo "Valor da Compra....: " . $compra . "<br><br>";
echo "Valor do Frete.....: " . $frete  . "<br><br>";
echo "Mês da compra......: " . $mes    . "<br><br>";
echo "Quantidade Parcelas: " . $qp     . "<br><br>";

echo "<hr><h1>VALORES DE SAÍDA</h1>";

$total = $compra + $frete;
echo "Valor total da compra = R$ " . number_format($total,2,",",".") . "<br><br>";

$vp = $total / $qp;
echo "Valor da parcela = R$ " . number_format($vp,2,",",".")  . "<br><br>";

echo "<hr><h1>PARCELAS</h1>";

echo "<table>";

for ($cont=1 ; $cont<=$qp; $cont++)
		{
			echo "<tr>";
			echo "<td width=50 align='center'>" . $cont . "</td>";
			echo "<td width=100>";
			switch ($mes)
				{
					case 1:
						echo " Janeiro ";
						break;		
					case 2:
						echo " Fevereiro ";
						break;		
					case 3:
						echo " Março ";
						break;		
					case 4:
						echo " Abril ";
						break;		
					case 5:
						echo " Maio ";
						break;		
					case 6:
						echo " Junho ";
						break;		
					case 7:
						echo " Julho ";
						break;		
					case 8:
						echo " Agosto ";
						break;		
					case 9:
						echo " Setembro ";
						break;		
					case 10:
						echo " Outubro ";
						break;		
					case 11:
						echo " Novembro ";
						break;		
					case 12:
						echo " Dezembro ";
						break;		
				}
			echo "</td>";
			echo "<td width=100>R$ " . number_format($vp,2,",",".")  . "</td>";
			echo "</tr>";
			
			$mes = $mes + 1;
			if ($mes == 13)	
				$mes = 1;
			$vp = $vp + 10;
		}
		
echo "</table>";
echo "<br><br><br>";
echo "<hr>";		
echo "<a href='parcelas1.php'>Voltar </a>";
echo "<hr>";		



?>

