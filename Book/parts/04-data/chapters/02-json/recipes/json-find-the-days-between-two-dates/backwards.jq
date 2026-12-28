def day: strptime("%Y-%m-%d") | mktime;
map(((.ordered | day) - (.delivered | day)) / 86400 | [., abs])
