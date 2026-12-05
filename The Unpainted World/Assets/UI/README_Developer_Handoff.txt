THE UNPAINTED WORLD — UI ASSET HANDOFF

This package contains individually extracted UI sprites from the generated UI sheet,
a preview atlas, and the original source backup.

Included visual groups:
- HUD: restoration/corruption bars, counter, pause and interaction plaques.
- Pigment_Icons: blue, yellow, pink, green, empty bottle and paintbrush.
- Cost_Indicators: lost pigment/ability/platform icons and empty/active slots.
- Cost_Preview: parchment panel, warning icon, confirm/cancel buttons.
- Menus: main/pause panels and menu button backgrounds.
- Result_Panels: final restoration emblem and result-related decorative pieces.
- Other_UI: additional small plaques and frames.

IMPORTANT:
The generated sheet was shown on a grey checkerboard pattern, not true transparency.
The checkerboard was removed by selecting neutral grey/white background regions connected
to the image edges. Some pale neutral pixels inside/near art may be partially affected;
inspect all extracted sprites over both light and dark backgrounds before shipping.

The artwork was extracted from one generated sheet; some components may be grouped or
not exactly match every requested UI sub-item. This package is an organised first pass,
not a guarantee that every requested variation exists as a distinct authored sprite.
In particular, button states, empty/filled bar pieces, and panel variants may need
additional manual assembly or a follow-up generation.

Unity:
- Import individual PNGs as Sprite (2D and UI), Sprite Mode Single.
- Use a consistent PPU / UI reference scale.
- Do not force large panels into 32x32 cells.
- Do not stretch artwork non-uniformly.
- Use 9-slicing only for suitable frame assets after checking borders.
- Add all text in TextMeshPro; no text is included in the artwork.
- Use Sprite Editor / UI Image settings as appropriate.
- Keep source backup and preview atlas out of runtime if not needed.
