reduce .[] as $sale ({}; .[$sale.who] += $sale.amount)
