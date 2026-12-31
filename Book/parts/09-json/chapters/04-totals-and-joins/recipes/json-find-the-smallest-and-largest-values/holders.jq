(map(.score) | max) as $top | map(select(.score == $top) | .name)
