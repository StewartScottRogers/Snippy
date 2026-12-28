reduce .[] as $sale ({total: 0, biggest: 0};
  .total += $sale.amount | .biggest = ([.biggest, $sale.amount] | max))
