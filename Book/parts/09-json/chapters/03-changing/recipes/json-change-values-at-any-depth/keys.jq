walk(if type == "object" then with_entries(.key |= ascii_downcase) else . end)
