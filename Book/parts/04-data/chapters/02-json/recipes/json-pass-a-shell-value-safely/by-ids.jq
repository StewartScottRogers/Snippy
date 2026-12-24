.[] | select(.id | IN($ids[])) | .name
