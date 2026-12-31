def paid: map(select(.paid));
def total(field): map(field) | add // 0;
