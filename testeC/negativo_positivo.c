#include <stdio.h>

void main () 
{
    int x;
    printf("Digite um numero inteiro: ");
    scanf("%i", &x);
    
    if (x < 0 )  {
        printf("%i é negativo.\n", x);
    } else {
        if (x == 0) {
            printf("%i é zero.\n", x);
        } else {
            printf("%i é positivo.\n", x);
        }
    }
}

// if (condicao) sentença;
// if (condicao) sentença } else { sentença;