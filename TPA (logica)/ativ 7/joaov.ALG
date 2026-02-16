Algoritmo "semnome"
// Disciplina   : [Linguagem e Lógica de Programação] 
// Professor   : Antonio Carlos Nicolodi 

Var
l:inteiro
p: inteiro
x: vetor [1..10] de caracter
Inicio
p:=1
x [1] := "Dormir"
x [2] := "Acordar"
x [3] := "Levantar"
x [4] := "Escovar Dentes"
x [5] := "Ir a escola"
x [6] := "Ir embora"
x [7] := "Tomar banho"
x [8] := "Jogar"
x [9] := "Jantar "
x [10]:= "Dormir"


enquanto p > 0 faca
escreval("Digite o numero que deseja ou digite 0 para encerrar")
leia(l)

       se l=0 entao
       p:=0
       senao

     se l > 10 entao
     escreval("Digite apenas numero de 0 ate 10")
     senao
     escreval (x[l])


     fimse
       fimse
fimenquanto

Fimalgoritmo