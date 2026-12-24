INDEX($customers[0][]; .id) as $by_id
| .[]
| . + $by_id[.customer | tostring]
