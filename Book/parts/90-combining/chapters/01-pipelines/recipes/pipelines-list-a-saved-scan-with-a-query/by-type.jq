[.. | objects | select(.asize) | {type: (.name | ascii_downcase | split(".") | last), bytes: .asize}]
| group_by(.type)
| map({type: .[0].type, bytes: (map(.bytes) | add)})
| sort_by(-.bytes)
| .[]
