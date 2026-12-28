(.[0] | keys_unsorted) as $cols
| $cols, (.[] | [.[$cols[]]])
| @csv
