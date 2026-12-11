#include <stdio.h>

void main () {
    int opcao;
    printf("Digite um numero: ");
    scanf("%i", &opcao);

    // opcao deve ser int char enum 
    switch (opcao) {
        case 1:
            printf("voce digitou 1\n");
            break;
        case 2:
            printf("voce digitou 2\n");
            break;
        case 3:
            printf("voce digitou 3\n");
        default:
            printf("voce digitou outro numero\n");
            break;
    }
}