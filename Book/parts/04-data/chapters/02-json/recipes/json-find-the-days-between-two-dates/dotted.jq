def day: strptime("%d.%m.%Y") | mktime;
map((.delivered | day) - (.ordered | day) | . / 86400)
