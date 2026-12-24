paths as $path
| select($path[-1] == $name)
| {path: $path, value: getpath($path)}
