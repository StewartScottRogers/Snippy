map((.dependencies // {}) + (.devDependencies // {}) | to_entries[])
| group_by(.key)
| map({name: .[0].key, versions: (map(.value) | unique)})
| .[]
| select(.versions | length > 1)
| "\(.name): \(.versions | join(" "))"
