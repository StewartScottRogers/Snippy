map(select(.country | IN($countries[0][].code) | not))
