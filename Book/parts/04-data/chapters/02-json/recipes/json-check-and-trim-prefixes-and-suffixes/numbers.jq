.[] | select(startswith("inv-") and endswith(".pdf")) | ltrimstr("inv-") | rtrimstr(".pdf")
