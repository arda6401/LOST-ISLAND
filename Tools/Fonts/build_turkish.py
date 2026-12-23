from fontTools.ttLib import TTFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from pathlib import Path

folder = Path(__file__).resolve().parents[2] / "Client/Assets/Fonts/LilitaOne"
font = TTFont(folder / "LilitaOne-Regular.ttf")
glyf = font["glyf"]
metrics = font["hmtx"].metrics

def add_outline(name, draw, width, bearing):
    pen = TTGlyphPen(None)
    draw(pen)
    glyf[name] = pen.glyph()
    metrics[name] = (width, bearing)

def breve(p):
    p.moveTo((0, 100))
    p.qCurveTo((12, 117), (35, 110))
    p.qCurveTo((100, 68), (165, 110))
    p.qCurveTo((188, 117), (200, 100))
    p.qCurveTo((211, 80), (195, 62))
    p.qCurveTo((100, -22), (5, 62))
    p.qCurveTo((-11, 80), (0, 100))
    p.closePath()

add_outline("breveIsland", breve, 200, -6)

def composite(name, base, accent, dx, dy):
    pen = TTGlyphPen(font.getGlyphSet())
    pen.addComponent(base, (1, 0, 0, 1, 0, 0))
    pen.addComponent(accent, (1, 0, 0, 1, dx, dy))
    glyf[name] = pen.glyph()
    metrics[name] = metrics[base]

composite("Gbreve", "G", "breveIsland", 203, 780)
composite("gbreve", "g", "breveIsland", 149, 575)
composite("Scedilla", "S", "cedilla", 68, 0)
composite("scedilla", "s", "cedilla", 28, 0)

def dot(p):
    p.moveTo((158, 800))
    p.qCurveTo((158, 860), (220, 860))
    p.qCurveTo((280, 860), (280, 800))
    p.qCurveTo((280, 740), (220, 740))
    p.qCurveTo((158, 740), (158, 800))
    p.closePath()

add_outline("dotIsland", dot, 0, 158)
composite("Idotaccent", "I", "dotIsland", 0, 0)
mapping = {0x011E: "Gbreve", 0x011F: "gbreve", 0x0130: "Idotaccent",
           0x015E: "Scedilla", 0x015F: "scedilla"}
for table in font["cmap"].tables:
    if table.isUnicode():
        table.cmap.update(mapping)

names = font["name"]
replacements = {1: "Island Display Turkish", 2: "Regular",
                3: "IslandDisplayTurkish-Regular", 4: "Island Display Turkish Regular",
                6: "IslandDisplayTurkish-Regular", 16: "Island Display Turkish", 17: "Regular"}
for record in names.names:
    if record.nameID in replacements:
        record.string = replacements[record.nameID].encode(record.getEncoding())
font.save(folder / "IslandDisplayTurkish-Regular.ttf")
