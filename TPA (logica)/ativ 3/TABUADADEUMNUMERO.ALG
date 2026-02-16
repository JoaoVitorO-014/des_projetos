algoritmo "TABUADA"


Var

numero, i, res: inteiro
   
Inicio

   escreva("Digite um número para ver sua tabuada: ")
   leia(numero)


   escreva("Tabuada de ", numero, ": ")
   para i de 1 até 10 faca
      res := numero * i
      escrevaL(numero, " x ", i, " = ", res)
      
fimpara
   
fimalgoritmo
