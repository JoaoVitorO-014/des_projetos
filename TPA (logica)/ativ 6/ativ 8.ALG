Algoritmo "AumentoSalarial"
Var
   codigoCargo: Inteiro
   salarioAtual: Real
   aumento: Real
   novoSalario: Real
   cargo: Caractere

Inicio

   Escreva("Digite o código do cargo (1 a 5): ")
   Leia(codigoCargo)
   Escreva("Digite o salário atual: ")
   Leia(salarioAtual)


   aumento <- 0
   cargo <- "Desconhecido"

   Se codigoCargo = 1 Então
      cargo <- "Escriturário"
      aumento <- salarioAtual * 0.50
   Senão
      Se codigoCargo = 2 Então
         cargo <- "Secretário"
         aumento <- salarioAtual * 0.35
      Senão
         Se codigoCargo = 3 Então
            cargo <- "Caixa"
            aumento <- salarioAtual * 0.20
         Senão
            Se codigoCargo = 4 Então
               cargo <- "Gerente"
               aumento <- salarioAtual * 0.10
            Senão
               Se codigoCargo = 5 Então
                  cargo <- "Diretor"
                  aumento <- 0
               Senão
                  cargo <- "Código inválido"
               FimSe
            FimSe
         FimSe
      FimSe
   FimSe


   novoSalario <- salarioAtual + aumento


   Escreva("Cargo: ", cargo, "\n")
   Escreva("Valor do aumento: R$ ", aumento:2:2, "\n")
   Escreva("Novo salário: R$ ", novoSalario:2:2, "\n")
FimAlgoritmo
