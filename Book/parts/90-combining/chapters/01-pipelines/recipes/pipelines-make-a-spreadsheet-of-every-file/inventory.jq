# One line for each file in the scan: its path, size and time of change.
def files($folder):
  if type == "array"
  then .[0].name as $name | .[1:][] | files($folder + $name + "/")
  else { path: ($folder + .name),
         bytes: (.asize // 0),
         changed: (.mtime | strflocaltime("%Y-%m-%d %H:%M")) }
  end;
["path", "bytes", "changed"],
([.[3][1:][] | files("")] | sort_by(.path)[] | [.path, .bytes, .changed])
| @csv
