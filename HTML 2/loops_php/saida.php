		<?php
			$repete = $_POST["repete"];

			echo "<font size=7>";
			echo "<hr>";
			echo "<hr> Repetições utilizando WHILE <hr><br><br>";
			
			$cont = 1;
			while ($cont <= $repete)
				{
					echo $cont . " --> ";
					echo "<img src = 'tubavalo.jpg' width=200 height=200 align='middle'>";
					echo "<br><br>";
					$cont++;
				}

			echo "<hr>";
			echo "<hr> Repetições utilizando FOR <hr><br><br>";
			
			for ($cont=1 ; $cont <= $repete ; $cont++)
				{
					echo $cont . " --> ";
					echo "<img src = 'tubavalo.jpg' width=200 height=200 align='middle'>";
					echo "<br><br>";
				}

			echo "</font>";

		?>
