reduce (inputs | select(length == 2 and .[0][1] == "id")) as $pair (0; . + 1)
