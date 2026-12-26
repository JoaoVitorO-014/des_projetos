Algoritmo "semnome"

Var
l:inteiro
p: inteiro
z: vetor [1..5] de caracter
Inicio
p:=1
z [1] := "Dormir"
z [2] := "Acordar"
z [3] := "Levantar"
z [4] := "Escovar Dentes"
z [5] := "Desmaiar"

enquanto p > 0 faca
escreval("Digite o numero que deseja ou digite 0 para encerrar")
leia(l)
se l=0 entao
p:=0
senao
se l > 5 entao
escreval("Erro, Digite um numero de 0 até 5")
senao
escreval (z[l])
fimse
fimse
fimenquanto

Fimalgoritmo