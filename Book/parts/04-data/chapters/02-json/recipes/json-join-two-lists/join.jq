INDEX($customers[0][]; .id) as $by_id
| .[]
| . + {name: $by_id[.customer | tostring].name}
