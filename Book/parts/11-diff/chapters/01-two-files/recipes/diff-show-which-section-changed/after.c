#include <stdio.h>

int total(const int *items, int count)
{
    int sum = 0;
    int i;

    for (i = 0; i < count; i++)
    {
        sum += items[i] * 2;
    }

    return sum;
}
