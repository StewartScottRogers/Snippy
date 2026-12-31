.[] | . as $order
| try {id, total: ((.price | tonumber) * .quantity)}
  catch {id: $order.id, problem: .}
