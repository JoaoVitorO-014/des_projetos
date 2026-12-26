Algoritmo "CalcularFatorial"
Var
    num, fatorial, i: inteiro
Inicio

    Escreva("Digite um número para calcular o fatorial: ")
    Leia(num)


    fatorial := 1


    Para i de 1 ate num faca
        fatorial := fatorial * i
    FimPara


    Escreva("O fatorial de ", num, " é ", fatorial)
FimAlgoritmo
