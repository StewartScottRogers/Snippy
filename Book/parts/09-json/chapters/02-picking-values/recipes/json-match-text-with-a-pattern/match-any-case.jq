.[] | select((.name // "") | test($pattern; "i"))
