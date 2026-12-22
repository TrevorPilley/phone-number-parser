#!/bin/sh

set -u

failed=0
repo_root=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
references_file=$(mktemp)
files_file=$(mktemp)
not_found_file=$(mktemp)
trap 'rm -f "$references_file" "$files_file" "$not_found_file"' EXIT HUP INT TERM

printf '| File | Status | URL |\n'
printf '| --- | --- | --- |\n'

find "$repo_root/src/PhoneNumbers/DataFiles" -type f -print | sort > "$files_file"

while IFS= read -r file; do
  filename="${file##*/}"
  grep -E '^# Reference( [0-9]+)?: https://www\.itu\.int' "$file" |
    sed -e 's/^# Reference: //' -e 's/^# Reference [0-9][0-9]*: //' > "$references_file"

  if [ ! -s "$references_file" ]; then
    printf '| `%s` | skipped | — |\n' "$filename"
    continue
  fi

  while IFS= read -r url; do
    status=$(curl --location --silent --show-error --output /dev/null --write-out '%{http_code}' --max-time 30 --retry 2 "$url") || status=000

    printf '| `%s` | %s | <%s> |\n' "$filename" "$status" "$url"

    if [ "$status" = "404" ]; then
      printf '| `%s` | %s | <%s> |\n' "$filename" "$status" "$url" >> "$not_found_file"
      failed=1
    elif [ "$status" = "000" ]; then
      failed=1
    fi
  done < "$references_file"
done < "$files_file"

if [ -s "$not_found_file" ]; then
  printf '\n404 results\n\n'
  printf '| File | Status | URL |\n'
  printf '| --- | --- | --- |\n'
  cat "$not_found_file"
fi

if [ "$failed" -ne 0 ]; then
  echo "::error::One or more ITU references returned 404 or could not be retrieved." >&2
  exit 1
fi
