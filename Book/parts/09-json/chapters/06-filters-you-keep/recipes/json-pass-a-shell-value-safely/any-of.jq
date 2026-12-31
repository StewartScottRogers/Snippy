.[] | select(.name | IN($ARGS.positional[])) | .id
