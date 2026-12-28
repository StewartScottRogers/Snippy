try map((.price | tonumber) * .quantity) catch "failed"
