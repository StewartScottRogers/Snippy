($countries[0] | INDEX(.code)) as $by
| map(.name = $by[.country | tostring].name)
