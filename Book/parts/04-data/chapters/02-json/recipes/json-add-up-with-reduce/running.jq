foreach .[] as $sale (0; . + $sale.amount; {who: $sale.who, total: .})
