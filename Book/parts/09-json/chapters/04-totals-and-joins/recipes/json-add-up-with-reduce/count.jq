reduce .[] as $sale ({}; .[$sale.who] += 1)
