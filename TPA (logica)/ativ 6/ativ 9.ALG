Algoritmo "CalculoContaTelefonica"
Var
   tipoConsumidor: Inteiro
   minutosGastos: Real
   tarifaBasica: Real
   minutosExcedentes: Real
   valorExcedente: Real
   totalPagar: Real

Inicio

   Escreva("Digite o tipo de consumidor (1 para residencial, 2 para comercial): ")
   Leia(tipoConsumidor)
   Escreva("Digite a quantidade de minutos gastos: ")
   Leia(minutosGastos)


   tarifaBasica <- 0
   minutosExcedentes <- 0
   valorExcedente <- 0
   totalPagar <- 0


   Se tipoConsumidor = 1 Então
      tarifaBasica <- 20.00
   Senão
      Se tipoConsumidor = 2 Então
         tarifaBasica <- 70.00
      Senão
         Escreva("Código de consumidor inválido!")

      FimSe
   FimSe


   Se minutosGastos > 90 Então
      minutosExcedentes <- minutosGastos - 90
      valorExcedente <- minutosExcedentes * 1.20
   Senão
      valorExcedente <- 0
   FimSe


   totalPagar <- tarifaBasica + valorExcedente


   Escreva("Tarifa básica: R$ ", tarifaBasica:2:2, "\n")
   Escreva("Valor do excedente: R$ ", valorExcedente:2:2, "\n")
   Escreva("Total a pagar: R$ ", totalPagar:2:2, "\n")
FimAlgoritmo
