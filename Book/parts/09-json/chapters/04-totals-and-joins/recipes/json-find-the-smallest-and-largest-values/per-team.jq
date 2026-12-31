group_by(.team) | map(max_by(.score) | {team, name, score})
