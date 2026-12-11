#include <stdio.h>

void main () {
    int x, y, maior, menor;
    printf("Digite dois numeros inteiros: ");
    scanf("%d %d", &x, &y);

    // maior = x > y ? x : y;

    // operador ternário = if {} else {} :: ? -> x > y ? x : y

    if (x > y) {
        maior = x;
        menor = y;
    } else {
        maior = y;
        menor = x;
    }
    printf("maior: %d\n", maior);
    printf("menor: %d\n", menor);
}