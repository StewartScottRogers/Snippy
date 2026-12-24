["order", "customer", "total"],
(.orders[] | select(.status == "open") | [.id, .customer.name, .total])
| @csv
