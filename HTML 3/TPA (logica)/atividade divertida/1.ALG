Algoritmo "semnome"

Var
hor1,hor2,min1,min2,seg1,seg2:inteiro
executa:inteiro

Inicio
executa := 1
enquanto (executa = 1) faca
   limpatela




escreva("Digite a hora atual ")
leia(hor1)

escreva("digite o minuto atual ")
leia(min1)

escreva("digite segundo atual ")
leia(seg1)

escreva("digite a hora final ")
leia(hor2)

escreva("digite o minuto final ")
leia(min2)

escreva("digite o segundo final ")
leia(seg2)

//horarios SE//

          se hor2>hor1 entao
          escreva ("Horario invalido")
          fimse

               se hor1>23 entao
               escreva ("Horario invalido")
               fimse

                    se hor2>23 entao
                    escreva ("Horario invalido")
                    fimse

                     se min1>min2 entao
                     escreva ("Horario invalido")
                     fimse

                       se min1>59 entao
                       escreva ("Horario invalido")
                       fimse

                         se min2>59 entao
                         escreva ("Horario invalido")
                         fimse


                          se seg1>seg2 entao
                          escreva ("Horario invalido")
                          fimse
  
                               se seg1>59 entao
                               escreva ("Horario invalido")
                               fimse

                                    se seg2>59 entao
                                    escreva ("Horario invalido")
                                    fimse

 //fazer o senao//
senao



  



 fimse
escreva ("digite 1 p/executar novamente cv o para encerrar: ")
leia(executa)
Fimalgoritmo