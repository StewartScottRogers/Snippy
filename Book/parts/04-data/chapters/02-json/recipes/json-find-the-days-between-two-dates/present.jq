def day: strptime("%Y-%m-%d") | mktime;
map(if .delivered then .days = ((.delivered | day) - (.ordered | day)) / 86400 else . end)
