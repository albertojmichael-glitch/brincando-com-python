#include <stdio.h>

void main () {
    int x;
    printf("Digite um numero inteiro: ");

    scanf("%d", &x);
    
    if (x % 2 == 0) {

        printf("%d é par.\n", x);

    } else {
        printf("%d é impar.\n", x);
        
    }
}