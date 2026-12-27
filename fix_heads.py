from PIL import Image
import os
import sys

BOB_FRAMES = {7, 8, 9, 14, 15, 16}

def fix_head(path):
    path = path.strip().strip('"').strip("'")
    if not os.path.exists(path):
        print(f"Не найден: {path}")
        return

    img = Image.open(path).convert("RGBA")
    w, h = img.size

    if h == 1120:
        print(f"Уже 20 кадров, пропускаю: {path}")
        return

    frame = img.crop((0, 0, w, 56))
    sheet = Image.new("RGBA", (w, 56 * 20), (0, 0, 0, 0))

    for i in range(20):
        y = i * 56 - (2 if i in BOB_FRAMES else 0)
        sheet.paste(frame, (0, y), frame)

    sheet.save(path)
    print(f"Готово: {path} ({w}x1120)")

if __name__ == "main":
    paths = sys.argv[1:]
    if not paths:
        raw = input("Введи путь к файлу (или перетащи его сюда): ")
        paths = [raw]

    for p in paths:
        fix_head(p)