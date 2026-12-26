

<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8">
    <title>Resultado</title>
    <style>
        
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Arial', sans-serif;
            background-color: #f2f2f2;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            padding: 20px;
        }

        .container {
            background-color: #fff;
            border-radius: 8px;
            padding: 30px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
            width: 300px;
            text-align: center;
        }

        h1 {
            font-size: 24px;
            color: #333;
            margin-bottom: 20px;
        }

        .result {
            font-size: 20px;
            font-weight: bold;
            color: #4CAF50;
            padding: 10px;
            background-color: #e0f7e0;
            border-radius: 5px;
        }

        .error {
            font-size: 18px;
            font-weight: bold;
            color: #e74c3c;
            padding: 10px;
            background-color: #f8d7da;
            border-radius: 5px;
        }

        .button {
            display: inline-block;
            margin-top: 20px;
            padding: 10px 20px;
            background-color: #4CAF50;
            color: white;
            text-decoration: none;
            border-radius: 5px;
            text-align: center;
            font-weight: bold;
        }

        .button:hover {
            background-color: #45a049;
        }
    </style>
</head>
<body>

    <div class="container">
        <h1>Resultado da sua Escolha</h1>

        <?php
        $num1 = $_POST["num1"];
        switch ($num1) {
            case 1:
                echo "<div class='result'>Segunda-feira</div>";
                break;
            case 2:
                echo "<div class='result'>Terça-feira</div>";
                break;
            case 3:
                echo "<div class='result'>Quarta-feira</div>";
                break;
            case 4:
                echo "<div class='result'>Quinta-feira</div>";
                break;
            case 5:
                echo "<div class='result'>Sexta-feira</div>";
                break;
            case 6:
                echo "<div class='result'>Sábado</div>";
                break;
            case 7:
                echo "<div class='result'>Domingo</div>";
                break;
            default:
                echo "<div class='error'>Valor inválido. O número deve ser entre 1 e 7.</div>";
                break;
        }
        ?>

        <a href="http://localhost/joao/" class="button">Voltar</a>
    </div>

</body>
</html>
