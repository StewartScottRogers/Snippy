map(.name |= gsub("\\b(?<c>[a-z])"; .c | ascii_upcase))
