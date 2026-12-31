map(.code | split("-") | {series: .[0], number: (.[1] | tonumber), colour: .[2]})
