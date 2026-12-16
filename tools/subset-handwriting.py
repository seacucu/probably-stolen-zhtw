"""Writes mod/fonts/JasonHandwriting5p.ttf from the original JasonHandwriting5p.ttf
(https://github.com/jasonhandwriting/JasonHandwriting) without its ASCII characters (U+0020-U+007E).
The mod then draws those from the game's own Latin handwriting font, Caveat, so English words and
numbers in notes keep the width the game laid them out for.

usage: python -I subset-handwriting.py <original JasonHandwriting5p.ttf>
"""
import os
import sys
from fontTools import subset
from fontTools.ttLib import TTFont

font = TTFont(sys.argv[1])
keep = [c for c in font.getBestCmap() if not 0x20 <= c <= 0x7E]
options = subset.Options()
options.layout_features = ["*"]
options.name_IDs = ["*"]
options.name_languages = ["*"]
options.notdef_outline = True
options.glyph_names = True
subsetter = subset.Subsetter(options)
subsetter.populate(unicodes=keep)
subsetter.subset(font)
out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "mod", "fonts", "JasonHandwriting5p.ttf")
font.save(out)
print(f"{len(keep)} characters -> {out}")
