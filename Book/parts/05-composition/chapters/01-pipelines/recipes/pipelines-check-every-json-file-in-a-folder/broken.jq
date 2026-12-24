# Print the name of the file unless its text can be read as JSON.
try (fromjson | empty) catch input_filename
