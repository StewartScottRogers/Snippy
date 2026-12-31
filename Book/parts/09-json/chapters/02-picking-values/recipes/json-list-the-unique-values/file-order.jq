reduce (.[].city | values) as $city ([]; . + ([$city] - .)) | .[]
