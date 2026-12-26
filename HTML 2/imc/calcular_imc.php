<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <title>Calcular IMC</title>
   
</head>
<body>

<h2>Calculadora de IMC</h2>

<form method="post">
    Nome: <input type="text" name="nome" required><br>
    Peso (kg): <input type="number" name="peso" step="0.1" required><br>
    Altura (m): <input type="number" name="altura" step="0.01" required><br>
    <input type="submit" value="Exibir resultad">
</form>

<?php
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $nome = $_POST["nome"];
    $peso = $_POST["peso"];
    $altura = $_POST["altura"];

    if ($altura > 0) {
        $imc = $peso / ($altura * $altura);
        $imc = round($imc, 2);

        if ($imc < 18.5) {
            $classificacao = "Abaixo do peso";
        } elseif ($imc >= 18.5 && $imc < 24.9) {
            $classificacao = "Normal";
        } elseif ($imc >= 24.9 && $imc < 29.9) {
            $classificacao = "Excesso de peso";
        } elseif ($imc >= 29.9 && $imc < 34.9) {
            $classificacao = "Obesidade I";
        } elseif ($imc >= 34.9 && $imc < 39.9) {
            $classificacao = "Obesidade II";
        } else {
            $classificacao = "Obesidade III";
        }

        echo "<div class='resultado'>";
        echo "<h3>Resultado</h3>";
        echo "Nome: $nome<br>";
        echo "Peso: $peso kg<br>";
        echo "Altura: $altura m<br>";
        echo "IMC: $imc<br>";
        echo "<div class='classificacao'>Classificação: $classificacao</div>";
        echo "</div>";
    } else {
        echo "<p style='color:red;'>Altura inválida!</p>";
    }
}
?>

</body>
</html>
