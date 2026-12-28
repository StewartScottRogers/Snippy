map(.code | split("-") | {first: .[0], last: .[-1]})
