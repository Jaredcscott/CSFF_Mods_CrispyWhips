#!/usr/bin/env python3
"""Draw the Hemp Egg and Hemp Seed Cake card pictures by recolouring art that already exists. No credits are spent.

  HF_HempEgg.png       the base game's own Egg_Chicken sprite, its tan shell turned a pale olive green
                       (hens fed hemp really do lay a different egg; the colour is what tells the card
                       apart from a Chicken Egg at a glance). All three Hemp Egg cards draw it, as the
                       base game's raw, roasted and boiled Chicken Egg all draw Egg_Chicken.
  HF_HempSeedCake.png  this mod's own HF_LinseedCake.png, its brown turned the green-brown of pressed hemp.

The body is every opaque pixel that is neither ink (value <= INK_V) nor the grey cast shadow
(saturation <= SHADOW_S): its hue is turned by HUE_TURN degrees and its saturation scaled by SAT_KEEP, so the
shading the painter put there still reads. Ink and shadow stay as they were.

The egg goes through trim_card_art.trim() onto the 512x768 card canvas at the vanilla position. The cake is
already framed, so it keeps its placement exactly and is only stored again as a palette PNG.

    python HerbsAndFungi/.art/make_hemp_egg_art.py <Egg_Chicken.png>

<Egg_Chicken.png> is the base game's sprite, exported with
    python Development_Tools/SpriteCheck/extract_vanilla_sprites.py export <dir> Egg_Chicken
(UnityPy is not a repo dependency; see that file's notes).
"""
import colorsys
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "..", "Development_Tools", "CardArt"))
import trim_card_art  # noqa: E402

PICTURES = os.path.join(HERE, "..", "Resource", "Picture")
INK_V = 0.28        # value at or below this is the ink outline
SHADOW_S = 0.06     # saturation at or below this is the grey cast shadow (or a white glint)

EGG = {"hue_turn": 38.0, "sat_keep": 0.72, "value_keep": 1.0}
CAKE = {"hue_turn": 30.0, "sat_keep": 0.85, "value_keep": 0.96}


def recolour(im, hue_turn, sat_keep, value_keep):
    a = np.asarray(im.convert("RGBA")).astype(np.float64) / 255.0
    out = a.copy()
    h, w = a.shape[:2]
    for y in range(h):
        for x in range(w):
            r, g, b, al = a[y, x]
            if al <= 0.0:
                continue
            hh, s, v = colorsys.rgb_to_hsv(r, g, b)
            if v <= INK_V or s <= SHADOW_S:
                continue
            out[y, x, :3] = colorsys.hsv_to_rgb((hh + hue_turn / 360.0) % 1.0, s * sat_keep, v * value_keep)
    return Image.fromarray((np.clip(out, 0, 1) * 255).round().astype(np.uint8), "RGBA")


def main():
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    egg = trim_card_art.trim(recolour(Image.open(sys.argv[1]), **EGG))[0]
    cake_src = Image.open(os.path.join(PICTURES, "HF_LinseedCake.png"))
    if cake_src.size != trim_card_art.CANVAS:
        raise SystemExit("HF_LinseedCake.png is not on the card canvas")
    cake = recolour(cake_src, **CAKE).quantize(trim_card_art.COLOURS, method=Image.FASTOCTREE,
                                               dither=Image.Dither.NONE)
    for name, img in (("HF_HempEgg.png", egg), ("HF_HempSeedCake.png", cake)):
        dst = os.path.normpath(os.path.join(PICTURES, name))
        size = trim_card_art.save(img, dst)
        print("%s: %dx%d %s %d KB framed=%s" % (dst, img.size[0], img.size[1], img.mode, size // 1024,
                                              trim_card_art.is_framed(img)))


if __name__ == "__main__":
    main()
