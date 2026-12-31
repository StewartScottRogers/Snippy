def leaf: (type != "object" and type != "array") or length == 0;
def leaves: [path(.. | select(leaf)) as $path | {path: $path, value: getpath($path)}];
map(leaves) | {first: (.[0] - .[1])[]}, {second: (.[1] - .[0])[]}
