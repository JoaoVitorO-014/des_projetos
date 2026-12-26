<?php

$pais = $_POST["pais"];

$vet_capital = array(4);

$vet_capital["Brasil"] = "Brasilia";
$vet_capital["Estados Unidos"] = "Washington";
$vet_capital["Inglaterra"] = "Londres";
$vet_capital["Franca"] ="Paris";

echo "Pais selecionado = " . $pais . "<br><br>";
echo "Sua capital = " . $vet_capital[$pais];

?>