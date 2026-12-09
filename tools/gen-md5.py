#!/usr/bin/env python3
"""
生成 ClassIsland 插件包的 MD5 校验文件。

与官方 SDK 中的 generate-md5.ps1 行为完全一致：
  - 遍历给定目录下的所有文件
  - 计算每个文件的 MD5（大写十六进制）
  - 输出 checksums.md，内容为一行 HTML 注释形式的 JSON 摘要

用法:
    python3 gen-md5.py <cipx 所在目录>
"""
import hashlib
import json
import os
import sys


def file_md5(path: str) -> str:
    h = hashlib.md5()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest().upper()


def main() -> int:
    if len(sys.argv) != 2:
        print(__doc__)
        return 1

    path = sys.argv[1]
    if not os.path.isdir(path):
        print(f"目录不存在: {path}")
        return 1

    # 与 PowerShell 的 Get-ChildItem 一致：仅普通文件，按名称排序
    names = sorted(
        entry.name
        for entry in os.scandir(path)
        if entry.is_file()
    )

    # 移除旧的 *.md5sum（与原脚本 rm $path/*.md5sum 行为一致）
    for name in names:
        if name.endswith(".md5sum"):
            os.remove(os.path.join(path, name))
            names.remove(name)

    hashes = {}
    for name in names:
        if name == "checksums.md":
            # 避免把上一次的摘要文件算进本次摘要
            continue
        hashes[name] = file_md5(os.path.join(path, name))

    # ConvertTo-Json -Compress 的等价输出：紧凑 JSON，保持插入顺序
    json_text = json.dumps(hashes, ensure_ascii=False, separators=(",", ":"))

    # PowerShell 中 "`n<!-- ... -->" + echo 追加的换行
    summary = f"\n<!-- CLASSISLAND_PKG_MD5 {json_text} -->\n"

    out_path = os.path.join(path, "checksums.md")
    with open(out_path, "w", encoding="utf-8", newline="") as f:
        f.write(summary)

    print(f"已生成 {out_path}")
    print(summary)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
