# One line for each file in the scan: its type and its size.
.. | objects
| select(has("name") and (has("gdu_asize") | not))
| {
    type: (.name | ascii_downcase
           | if test("[^.][.][^.]+$") then sub(".*[.]"; "") else "none" end),
    bytes: (.asize // 0)
  }
