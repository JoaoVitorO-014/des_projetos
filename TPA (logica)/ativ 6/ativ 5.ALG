Algoritmo "RaizQuadradaMaior"
Var
    num1, num2, num3, maior: real
Inicio

    Escreva("Digite o primeiro número: ")
    Leia(num1)
    Escreva("Digite o segundo número: ")
    Leia(num2)
    Escreva("Digite o terceiro número: ")
    Leia(num3)


    Se (num1 < 0) ou (num2 < 0) ou (num3 < 0) Então
        EscrevaL("Erro: Não é possível calcular a raiz quadrada de números negativos.")
    Senao

        maior := num1
        Se num2 > maior Então
            maior := num2
        FimSe
        Se num3 > maior Então
            maior := num3
        FimSe


        EscrevaL("O maior número é ", maior)
        EscrevaL("A raiz quadrada do maior número é ", maior)
        fimse


FimAlgoritmo
