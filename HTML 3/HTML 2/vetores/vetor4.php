<?php

echo "Chamando funcao data por extenso <br><br>";
data_extenso();


function data_extenso()

{

$num_mes    = date("n");
$num_semana = date("w");
$num_dia    = date("j");
$num_ano    = date("Y");

$vet_mes = array(12);
$vet_sem = array(7);

$vet_sem[0] = "Domingo";
$vet_sem[1] = "Segunda";
$vet_sem[2] = "Terca";
$vet_sem[3] = "Quarta";
$vet_sem[4] = "Quinta";
$vet_sem[5] = "Sexta";
$vet_sem[6] = "Sabado";

$vet_mes[1]  = "Janeiro";
$vet_mes[2]  = "Fevereiro";
$vet_mes[3]  = "Março";
$vet_mes[4]  = "Abril";
$vet_mes[5]  = "Maio";
$vet_mes[6]  = "Junho";
$vet_mes[7]  = "Julho";
$vet_mes[8]  = "Agosto";
$vet_mes[9]  = "Setembro";
$vet_mes[10] = "Outubro";
$vet_mes[11] = "Novembro";
$vet_mes[12] = "Dezembro";

echo "Hoje e " . $vet_sem[$num_semana] . ", " . $num_dia . " de " . $vet_mes[$num_mes] . " de " . $num_ano;

}

?>