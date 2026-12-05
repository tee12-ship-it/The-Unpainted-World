THE UNPAINTED WORLD — ENVIRONMENT DECORATIONS HANDOFF

18 individual transparent PNG sprites:
Trees (3), Bushes (3), Flowers (4), Mushrooms (2), Vines (3), Rocks (2), Plants (1).

Also included:
- Environment_Decorations_Preview_Atlas.png
- Original_Decorations_Sprite_Sheet_Backup.png

Cleanup performed:
- Extracted each distinct sprite from the generated sheet.
- Cropped to visible bounds.
- Removed limited clearly neon fringe pixels at outer edges.
- Preserved natural proportions and native pixel dimensions.
- Arranged preview atlas with transparent spacing.

IMPORTANT:
These are modular environmental sprites, NOT a uniform 32x32 tileset.
Do NOT force trees, bushes, rocks, vines, or flower clusters into 32x32 cells.
Do NOT stretch, squash, or resize to fit a fixed tile grid.
Import individual PNGs as Sprite (2D and UI), Sprite Mode Single.
Use a consistent project Pixels Per Unit (PPU) to establish world scale.
The preview atlas is not intended for equal-grid slicing; use individual PNGs.

Unity suggestions:
- Compression: None.
- Filter Mode: choose consistently; Point (no filter) for crisp pixel edges.
- Use appropriate sorting layers.
- Most flowers, bushes and decorative plants should have no collider.
- Add colliders only to objects intended to block or interact with the player.

This is extraction and cleanup, not redrawing. Preview sprites against light and
dark backgrounds in Unity before final approval.
