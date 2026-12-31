fromstream(1 | truncate_stream(inputs))
| select(.status >= 500)
