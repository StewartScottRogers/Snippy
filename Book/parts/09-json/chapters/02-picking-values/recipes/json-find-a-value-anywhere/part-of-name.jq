paths | select(.[-1] | strings | contains($name))
