Algoritmo "SalariosFuncionarios"
Var
    salario, totalGasto, i, count: inteiro
Inicio

    totalGasto := 0
    count := 0


    Para i de 1 ate 10 faca

        Escreva("Digite o salário do ", i, "º funcionário: R$ ")
        Leia(salario)

        Se salario > 2000 Então
            count := count + 1
            totalGasto := totalGasto + salario
        FimSe
    FimPara

EscrevaL ("Número de funcionários que recebem mais de R$2.000,00: ", count)

EscrevaL ("Total gasto com funcionários que recebem mais de R$2.000,00: R$ ", totalGasto)
FimAlgoritmo
