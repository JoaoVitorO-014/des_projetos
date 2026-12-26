<html>
<head><meta charset="utf-8"></head>
<body>    
	<h1>CADASTRO DE PARCELAS</h1>
	<form method="POST" action="parcelas2.php">
		Valor da conta........: <input type="text"   name="compra">  <br><br>
		Valor do frete........: <input type="text"   name="frete" >  <br><br>
		Mês da compra.........: 
		<select name="mes">
			<option value=1>  Janeiro   </option>
			<option value=2>  Fevereiro </option>
			<option value=3>  Março     </option>
			<option value=4>  Abril     </option>
			<option value=5>  Maio      </option>
			<option value=6>  Junho     </option>
			<option value=7>  Julho     </option>
			<option value=8>  Agosto    </option>
			<option value=9>  Setembro  </option>
			<option value=10> Outubro   </option>
			<option value=11> Novembro  </option>
			<option value=12> Dezembro  </option>
		</select> <br><br>
		Quantidade de parcelas: <input type="text"   name="qp"    >  <br><br>

		<input type="submit" value="Enviar">        <br><br>
	</form> 
</body>
</html>
