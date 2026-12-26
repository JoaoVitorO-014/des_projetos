<?php

function id()
{
	echo("Desenvolvido por:<br>");
	echo("Carlos Eduardo da Silva<br>");
	echo("Etec Ipaussu<br>");
	echo("<br><br>");
}

function tabuada($valor)
{
	for ($cont=1 ; $cont<=10 ; $cont++)
	{
		$mult = $cont * $valor;
		echo $cont . " x " . $valor . " = " . $mult . "<br>";
	}		
		echo("<br><br>");
}



function exibe_soma($x1,$x2)
	{
		$soma = $x1+$x2;
		return ($soma); 
	}


function mensagem ()

	{ 
		echo("primeira linha da mensagem<br>");
		echo("segunda  linha da mensagem<br>");
		echo("terceira linha da mensagem<br>");
		echo("quarta linha da mensagem<br>");
		echo("<br><br>");
	}

?>