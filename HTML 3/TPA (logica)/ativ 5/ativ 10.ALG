Algoritmo "ContagemRegressivaDoUsuario"
Var
    maior, menor, i: inteiro
Inicio

    Escreva("Digite o valor maior: ")
    Leia(maior)
    Escreva("Digite o valor menor: ")
    Leia(menor)


    Se maior <= menor Então
        Escreva("O valor maior deve ser maior que o valor menor.")
    Senao

        Para i de maior ate menor passo -1 faca
            Escreva(i, " ")
        FimPara


        Escreval("Fim da contagem regressiva!")
    FimSe
FimAlgoritmo
