[inputs | split(" ") | {name: .[0], port: (.[1] | tonumber)}]
