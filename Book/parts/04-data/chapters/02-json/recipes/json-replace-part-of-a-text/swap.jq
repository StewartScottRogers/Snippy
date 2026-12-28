map(.name |= sub("^(?<first>[^ ]+) (?<last>[^ ]+)$"; "\(.last), \(.first)"))
