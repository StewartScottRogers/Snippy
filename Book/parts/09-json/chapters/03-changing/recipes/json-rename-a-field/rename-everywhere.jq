walk(if type == "object" then with_entries(if .key == $old then .key = $new else . end) else . end)
