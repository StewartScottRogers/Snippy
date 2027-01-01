#!/usr/bin/env python3
# Copyright (c) 2026 Stewart Rogers. Apache License 2.0. See ../LICENSE-CODE.txt.
"""Make the small Excel workbooks that recipes declare under fixture-bytes: (ADR-0013), with the standard
library only, and print each as the base64 text recipe.yml holds.

The same sheets give the same bytes on one machine: no clock, no author, no random order. Another zlib may
compress differently; recipe.yml holds the bytes, so that changes nothing until they are made again.

Usage:  python3 build/make_workbook.py [--out DIR]   (--out also writes the files, to try snip on)
"""
import base64, datetime, io, struct, sys, textwrap, zipfile
from pathlib import Path
from xml.sax.saxutils import escape, quoteattr

XML = '<?xml version="1.0" encoding="UTF-8"?>'
MAIN = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
OFFICE = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
PACKAGE = "http://schemas.openxmlformats.org/package/2006"
TYPE = "application/vnd.openxmlformats-officedocument.spreadsheetml"


def cell(ref, value):
    """A date is the day's number with style 1, Excel's built-in short date, as Excel itself stores one."""
    if isinstance(value, datetime.date):
        return f'<c r="{ref}" s="1"><v>{(value - datetime.date(1899, 12, 30)).days}</v></c>'
    if isinstance(value, (int, float)):
        return f'<c r="{ref}"><v>{value}</v></c>'
    return f'<c r="{ref}" t="inlineStr"><is><t>{escape(value)}</t></is></c>'


def sheet(rows, dimension=None):
    """dimension: the used range the sheet claims, which a faulty writer can get wrong."""
    letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    span = f"A1:{letters[max(map(len, rows)) - 1]}{len(rows)}"
    data = "".join(f'<row r="{n}">' + "".join(cell(f"{letters[i]}{n}", v) for i, v in enumerate(row)) + "</row>"
                   for n, row in enumerate(rows, 1))
    return f'{XML}<worksheet xmlns="{MAIN}"><dimension ref="{dimension or span}"/><sheetData>{data}</sheetData></worksheet>'


def xlsx(sheets):
    """sheets: [(name, rows, claimed dimension or None)]."""
    numbers = range(1, len(sheets) + 1)
    rel = lambda i, kind, target: f'<Relationship Id="rId{i}" Type="{OFFICE}/{kind}" Target="{target}"/>'
    rels = lambda body: f'{XML}<Relationships xmlns="{PACKAGE}/relationships">{body}</Relationships>'
    override = lambda part, kind: f'<Override PartName="/xl/{part}" ContentType="{TYPE}.{kind}+xml"/>'
    parts = {
        "[Content_Types].xml": f'{XML}<Types xmlns="{PACKAGE}/content-types">'
            '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
            '<Default Extension="xml" ContentType="application/xml"/>'
            + override("workbook.xml", "sheet.main") + override("styles.xml", "styles")
            + "".join(override(f"worksheets/sheet{i}.xml", "worksheet") for i in numbers) + "</Types>",
        "_rels/.rels": rels(rel(1, "officeDocument", "xl/workbook.xml")),
        "xl/workbook.xml": f'{XML}<workbook xmlns="{MAIN}" xmlns:r="{OFFICE}"><sheets>'
            + "".join(f'<sheet name={quoteattr(s[0])} sheetId="{i}" r:id="rId{i}"/>' for i, s in zip(numbers, sheets))
            + "</sheets></workbook>",
        "xl/_rels/workbook.xml.rels": rels("".join(rel(i, "worksheet", f"worksheets/sheet{i}.xml") for i in numbers)
                                           + rel(len(sheets) + 1, "styles", "styles.xml")),
        "xl/styles.xml": f'{XML}<styleSheet xmlns="{MAIN}"><fonts count="1"><font/></fonts>'
            '<fills count="1"><fill/></fills><borders count="1"><border/></borders>'
            '<cellStyleXfs count="1"><xf/></cellStyleXfs>'
            '<cellXfs count="2"><xf/><xf numFmtId="14" applyNumberFormat="1"/></cellXfs>'
            '<cellStyles count="1"><cellStyle name="Normal" xfId="0" builtinId="0"/></cellStyles></styleSheet>',
    }
    for i, (_, rows, dimension) in zip(numbers, sheets):
        parts[f"xl/worksheets/sheet{i}.xml"] = sheet(rows, dimension)
    out = io.BytesIO()
    with zipfile.ZipFile(out, "w") as z:
        for name, text in parts.items():
            info = zipfile.ZipInfo(name, date_time=(1980, 1, 1, 0, 0, 0))
            info.compress_type, info.create_system = zipfile.ZIP_DEFLATED, 0
            z.writestr(info, text.encode("utf-8"), compresslevel=9)
    return out.getvalue()


def xls(name, rows, codepage):
    """A one-sheet workbook in the Excel 5.0 format (a bare BIFF5 stream), text cells only, whose CODEPAGE
    record names codepage; the text is written in Windows-1251 whatever that record says."""
    record = lambda kind, body: struct.pack("<HH", kind, len(body)) + body
    begin = lambda kind: record(0x0809, struct.pack("<HHHH", 0x0500, kind, 0, 0))
    end = record(0x000A, b"")
    title = name.encode("ascii")
    sheet = begin(0x10)
    for r, row in enumerate(rows):
        for c, value in enumerate(row):
            text = value.encode("cp1251")
            sheet += record(0x0204, struct.pack("<HHHH", r, c, 0, len(text)) + text)
    head = begin(0x05) + record(0x0042, struct.pack("<H", codepage))
    # BOUNDSHEET says where the sheet starts: after the workbook's own records, itself and EOF.
    start = len(head) + 4 + 7 + len(title) + len(end)
    return head + record(0x0085, struct.pack("<IBBB", start, 0, 0, len(title)) + title) + end + sheet + end


WORKBOOKS = {
    "shop.xlsx": xlsx([
        ("Stock", [["item", "count"], ["apple", 40], ["pear", 12]], None),
        ("Orders", [["date", "item", "count"], [datetime.date(2026, 3, 5), "apple", 6],
                    [datetime.date(2026, 3, 9), "pear", 2]], None),
    ]),
    # The sheet claims to end at A2, as a file from a faulty exporter can.
    "export.xlsx": xlsx([("Export", [["item", "count"], ["apple", 40], ["pear", 12]], "A1:A2")]),
    "old.xls": xls("Cities", [["city"], ["Москва"]], 1252),
}


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    out = Path(sys.argv[2]) if sys.argv[1:2] == ["--out"] else None
    for name, data in WORKBOOKS.items():
        if out:
            (out / name).write_bytes(data)
        print(f"{name}: {len(data)} bytes\n  {name}: |")
        print(textwrap.indent("\n".join(textwrap.wrap(base64.b64encode(data).decode(), 76)), "    "))


if __name__ == "__main__":
    main()
