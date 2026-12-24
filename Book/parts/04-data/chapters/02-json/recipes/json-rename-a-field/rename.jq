map(with_entries(if .key == $old then .key = $new else . end))
