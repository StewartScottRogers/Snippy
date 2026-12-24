map(.customer | tostring) as $used
| $customers[0][]
| select(.id | tostring | IN($used[]) | not)
| .name
