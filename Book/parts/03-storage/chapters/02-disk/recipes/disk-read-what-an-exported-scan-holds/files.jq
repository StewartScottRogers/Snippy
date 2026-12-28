def files(path):
  if type == "array"
  then .[0].name as $folder | .[1:][] | files(path + $folder + "/")
  else {path: (path + .name), bytes: (.asize // 0)}
  end;
.[3][1:][] | files("") | "\(.bytes) \(.path)"
