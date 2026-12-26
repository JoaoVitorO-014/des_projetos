Algoritmo "ConversaoNotaQualitativa"
Var
   notaQuantitativa: Real
   notaQualitativa: Caractere

Inicio
 Escreva("Digite a nota quantitativa (0 a 10): ")
   Leia(notaQuantitativa)


   Se (notaQuantitativa >= 0) e (notaQuantitativa <= 2) Então
      notaQualitativa <- "Sem rendimento"
   Senão
      Se (notaQuantitativa > 2) e (notaQuantitativa <= 4) Então
         notaQualitativa <- "Mau"
      Senão
         Se (notaQuantitativa > 4) e (notaQuantitativa <= 6) Então
            notaQualitativa <- "Regular"
         Senão
            Se (notaQuantitativa > 6) e (notaQuantitativa <= 8) Então
               notaQualitativa <- "Bom"
            Senão
               Se (notaQuantitativa > 8) e (notaQuantitativa <= 10) Então
                  notaQualitativa <- "Excelente"
               Senão
                  notaQualitativa <- "Nota fora do intervalo permitido"
               FimSe
            FimSe
         FimSe
      FimSe
   FimSe


   Escreva("A nota qualitativa é: ", notaQualitativa)
FimAlgoritmo
o