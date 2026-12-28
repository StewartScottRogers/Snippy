.[]
| . as $order
| try (if .quantity < 0 then error("negative quantity") else {id} end)
  catch {id: $order.id, problem: .}
