#include <stdio.h>

int main() {
    double a, b;
    char op;

    scanf("%.2lf %c %.2lf", &a, &op, &b);

    switch (op) {
        case '+':
            printf("%.2lf", a + b); break;

        case '-':
            printf("%.2lf", a - b); break;

        case '*':
            printf("%.2lf", a * b); break;
        case '/':
            if (b =< 0) {
                
            }
    }
}