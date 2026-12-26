Algoritmo "ClassificarNumeros"
Var
    numero, i: inteiro
Inicio

    Para i de 1 ate 10 faca

        Escreva("Digite o ", i, "º número: ")
        Leia(numero)


        Se numero = 0 Então
            Escreval("O número ", numero, " é nulo.")
        Senao
            Se numero > 0 Então
                Escreval("O número ", numero, " é positivo.")
            Senao
                Escreval("O número ", numero, " é negativo.")
            FimSe
        FimSe
    FimPara
FimAlgoritmo
