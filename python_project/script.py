import argparse
import os
import urllib.request
import json
import csv
import io
from collections import defaultdict

URL_FORMAT = "https://docs.google.com/spreadsheets/d/{key}/gviz/tq?tqx=out:csv&sheet={sheet_name}"
URL_FORMAT_CSV = (
    "https://docs.google.com/spreadsheets/export?format=csv&id={id}&gid={gid}"
)

CMD_SAVE_I18N = "save_i18n"


def row_to_object(row):
    return {
        "id": row["Id"],
        "name": row["Name"],
        "lucky_weight": row["Lucky Weight"],
    }


def save_i18n(response_text: str, json_out_path: str):
    IGNORE_SYMBOL = "#"

    file_like = io.StringIO(response_text)
    reader = csv.DictReader(file_like, delimiter=",")
    rows = [row for row in reader]

    grouped = defaultdict(dict)

    for row in rows:
        keys = list(row.keys())
        first, *languages = keys
        key = row[first].strip()

        if len(key) == 0 or key.startswith(IGNORE_SYMBOL):
            continue

        for lang in languages:
            if lang.startswith(IGNORE_SYMBOL):
                continue
            inner = grouped[lang]
            inner[key] = row[lang]

    with open(json_out_path, "w", encoding="utf-8") as out_file:
        json.dump(grouped, out_file, indent=2, ensure_ascii=False)

    print("[+] save_i18n")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument(dest="command")
    parser.add_argument(
        "-c",
        "--config",
        required=True,
        type=str,
        dest="config_path",
        help="Path to json config where 'key' and 'sheet_name' properties are declared",
    )
    parser.add_argument(
        "--out",
        required=False,
        type=str,
        dest="out_dir",
        default=None,
        help="Path to out directory",
    )
    parser.add_argument(
        "--csv",
        required=False,
        type=str,
        dest="csv_out",
        default=None,
        help="Path to out csv file, relative to 'out'",
    )
    parser.add_argument(
        "--json",
        required=False,
        type=str,
        dest="json_out",
        default=None,
        help="Path to out json file, relative to 'out'",
    )

    args = parser.parse_args()

    command = args.command
    config_path = args.config_path
    out_dir = args.out_dir
    csv_out = args.csv_out
    json_out = args.json_out

    if out_dir != None:
        os.makedirs(out_dir, exist_ok=True)
    else:
        out_dir = ""

    csv_out_path = os.path.join(out_dir, csv_out) if csv_out != None else None
    json_out_path = os.path.join(out_dir, json_out) if json_out != None else None

    with open(config_path, "r") as config_json_file:
        json_config = json.load(config_json_file)

    if command == CMD_SAVE_I18N:
        url = URL_FORMAT_CSV.format(id=json_config["id"], gid=json_config["gid"])
    else:
        url = URL_FORMAT.format(
            key=json_config["key"], sheet_name=json_config["sheet_name"]
        )

    with urllib.request.urlopen(url) as response:
        response_bytes = response.read()
        response_text = response_bytes.decode("utf-8")

    print("[+] urllib.request.urlopen")

    if command == CMD_SAVE_I18N:
        if json_out_path != None:
            save_i18n(response_text, json_out_path)
        exit(0)

    if csv_out_path != None:
        with open(csv_out_path, "w") as csv_out_file:
            csv_out_file.write(response_text)
        print("[+] csv_out_file.write")

    file_like = io.StringIO(response_text)
    reader = csv.DictReader(file_like, delimiter=",")
    items = [row_to_object(row) for row in reader]

    if json_out_path != None:
        with open(json_out_path, "w") as out_file:
            json.dump(items, out_file, indent=2)
        print("[+] json.dump")


if __name__ == "__main__":
    main()
