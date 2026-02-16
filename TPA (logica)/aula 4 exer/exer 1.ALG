Algoritmo "semnome"
Var

sab:inteiro
qnt:inteiro
total:real

Inicio

escreval("cardapio")
escreval("-------------------------")
escreval("1 cachoro-quente R$ 2.50 ")
escreval("-------------------------")
escreval("2 X-salada R$ 3.50")
escreval("-------------------------")
escreval("3 misto R$ 1.80")
escreval("-------------------------")

escreva(" qual o numero do lanche desejado: ")
leia(sab)

escreva ("agora digite a quantidade ")
leia(qnt)

escolha sab
 caso 1
     total:=qnt* 2.50
     escreva("total a pagar:",total)

 caso 2
     total:=qnt* 3.50
     escreva("total a pagar:",total)
 
 caso 3
     total:=qnt* 1.80
     escreva("total a pagar:",total)

 outrocaso
 escreva("numero de lanche invalido ")
 
 fimescolha


Fimalgoritmo