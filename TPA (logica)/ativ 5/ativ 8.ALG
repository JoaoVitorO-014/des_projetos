Algoritmo "MediaNumerosImpares"
Var
    soma, quantidade, i: inteiro
    media: real
Inicio

    soma := 0
    quantidade := 0


    Para i de 1 ate 50 passo 2 faca
        soma := soma + i
        quantidade := quantidade + 1

    FimPara


    media := soma / quantidade


    Escreva("A média dos números ímpares entre 0 e 50 é ", media)
FimAlgoritmo
