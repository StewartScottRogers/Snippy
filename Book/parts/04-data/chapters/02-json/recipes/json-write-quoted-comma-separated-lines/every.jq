(map(keys_unsorted) | add | unique) as $cols
| $cols, (.[] | [.[$cols[]]])
| @csv
