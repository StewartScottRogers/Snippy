def day: strptime("%Y-%m-%d") | mktime;
map(.days = ((.delivered | day) - (.ordered | day)) / 86400)
