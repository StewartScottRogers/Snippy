.orders | map(.amount |= (gsub(","; "") | tonumber))
