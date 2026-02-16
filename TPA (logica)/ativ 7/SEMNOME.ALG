Algoritmo "semnome"

Var
x,y: inteiro
v: vetor [1..5] de caracter
Inicio
       y:=1
       v [1] := "suicidio"
       v [2] := "desespero"
       v [3] := "desumanização"
       v [4] := "desrealização"
       v [5] := "omgdfuiiadn"

//=================================================
   enquanto y > 0 faca
   escreval("digite o indice do vetor que deseja ou digite 0 para parar")
   leia(x)
   se x=0 entao
   y:=0
   senao
   se x > 5 entao
   escreval("erro, digite um número de 0 até 5")
   senao
   escreval (v[x])
   fimse
   fimse
   fimenquanto

Fimalgoritmo