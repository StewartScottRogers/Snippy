inputs | select(length == 2 and .[0][1] == "id") | .[1]
