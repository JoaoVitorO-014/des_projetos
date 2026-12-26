<?php

date_default_timezone_set("America/Sao_Paulo");   // define fuso horário

$hora = date("G");

if ($hora <= 12)
	echo "Bom dia.";
else if ($hora <= 18)
	echo "Boa tarde.";
else
	echo "Boa noite.";

?>