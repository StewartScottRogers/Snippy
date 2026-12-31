($countries[0] | INDEX(.code)) as $by
| map(.name = ($by[.country | ascii_downcase].name // "unknown"))
