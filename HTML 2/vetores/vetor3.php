<?php

$data = $_POST["data"];

echo "Data digitada = " . $data . "<br><br>";

$dia = substr($data,8,2);
$mes = substr($data,5,2);
$ano = substr($data,0,4);

echo "Dia = " . $dia . "<br>";
echo "Mes = " . $mes . "<br>";
echo "Ano = " . $ano . "<br><br>";

$num_data = mktime(0,0,0,$mes,$dia,$ano);
echo "timestamp = " . $num_data . "<br><br>";

$num_mes = date("n",$num_data);
$num_semana = date("w",$num_data);
echo "numero do mes = " . $num_mes . "<br>";
echo "numero do dia da semana = " . $num_semana . "<br>";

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

echo "Data gerada = " . $vet_sem[$num_semana] . ", " . $dia . " de " . $vet_mes[$num_mes] . " de " . $ano;


?>