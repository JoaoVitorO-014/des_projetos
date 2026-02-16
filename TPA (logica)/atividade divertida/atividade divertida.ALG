Algoritmo "Contagem de Horário"

Var
    hor1, hor2, min1, min2, seg1, seg2: inteiro
    executa: inteiro
    totalInicial, totalFinal, i: inteiro
    horaAtual, minutoAtual, segundoAtual: inteiro

Inicio
    executa := 1
    enquanto (executa = 1) faca
        limpatela()

        escreva("Digite a hora atual (0-23): ")
        leia(hor1)

        escreva("Digite o minuto atual (0-59): ")
        leia(min1)

        escreva("Digite o segundo atual (0-59): ")
        leia(seg1)

        escreva("Digite a hora final (0-23): ")
        leia(hor2)

        escreva("Digite o minuto final (0-59): ")
        leia(min2)

        escreva("Digite o segundo final (0-59): ")
        leia(seg2)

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
                                    
                                    senao

                totalInicial := hor1 * 3600 + min1 * 60 + seg1
                totalFinal := hor2 * 3600 + min2 * 60 + seg2


                limpatela
                escreva("Contagem: ")
                para i de totalInicial ate totalFinal faca
                    horaAtual := i div 3600
                    minutoAtual := (i mod 3600) div 60
                    segundoAtual := i mod 60

                    escreva(horaAtual, ":", minutoAtual, ":", segundoAtual)
               limpatela
            fimse
        fimse

        escreva("Digite 1 para executar novamente ou 0 para encerrar: ")
        leia(executa)
    fimenquanto
Fimalgoritmo
