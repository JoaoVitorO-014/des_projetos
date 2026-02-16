Algoritmo "semnome"
Var

sab:inteiro
qnt:inteiro
total:real

Inicio

escreval("cardapio")
escreval("-------------------------")
escreval("1 chocolate R$0.50")
escreval("-------------------------")
escreval("2 açai      R$0.60")
escreval("-------------------------")
escreval("3 Nutella   R$0.80")
escreval("-------------------------")

escreva(" qual o numero do sorvete desejado: ")
leia(sab)

escreva ("agora digite a quantidade ")
leia(qnt)

escolha sab
 caso 1
     total:=qnt* 0.50
     escreva("total a pagar:",total)

 caso 2
     total:=qnt* 0.60
     escreva("total a pagar:",total)
 
 caso 3
     total:=qnt* 0.80
     escreva("total a pagar:",total)

 outrocaso
 escreva("numero de sorvete invalido ")
 
 fimescolha


Fimalgoritmo