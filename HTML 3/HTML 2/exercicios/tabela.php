		<?php
			$lin = $_POST["lin"];
			$col = $_POST["col"];

			echo "<hr>";
			echo "<hr> Tabela gerada utilizando estrutura de repetição <hr><br><br>";
			echo "<table border=1>";		

			for ($cont1=1 ; $cont1 <= $lin ; $cont1++)
				{
					echo "<tr>";
					for ($cont2=1 ; $cont2 <= $col ; $cont2++)
						echo "<td> linha " . $cont1 . " coluna " . $cont2 . "</td>";
					echo "</td>";
				}

			echo "</table>";		

		?>
