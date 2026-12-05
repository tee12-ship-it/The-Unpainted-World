THE UNPAINTED WORLD — INK CORRUPTION ASSET HANDOFF

PACKAGE CONTENTS
- Static_PNGs/: individually cropped static corruption sprites.
- Animation_Sheets/: four animation sequences, each with a horizontal spritesheet and individual frames.
- Corruption_Static_Preview_Atlas.png: visual overview of static assets.
- Original_Generated_Corruption_Sheet.png: unchanged source backup.

STATIC SPRITES
- Small, medium and large ink puddles
- Long ink ground hazard
- Hanging ink tendrils
- Corrupted thorny vines
- Corrupted bush / foliage
- Corrupted dead tree
- Corrupted stone platform
- Corrupted floating island
- Ink droplets
- Ink splash and burst effects
- Corruption particles
- Purple-black smoke wisps

ANIMATION SEQUENCES
- Ink_Spreading: 6 frames
- Floating_Ink_Droplets: 4 frames
- Ink_Splash: 6 frames
- Corruption_Particles: 6 frames

TECHNICAL NOTES
- Source image includes transparent alpha; extracted sprites retain alpha transparency.
- Static sprites are separate PNG files.
- Animation sheets are horizontal strips with equally sized, aligned frames.
- Individual animation frames are also included.
- Frames are padded to a common canvas and bottom-aligned to reduce visual jitter.
- These are modular assets, NOT a uniform 32x32 tileset.
- Do NOT stretch or squash large objects to fit a fixed tile size.
- Import individual static PNGs as Sprite (2D and UI), Sprite Mode Single.
- For animation strips, use Sprite Mode Multiple and slice by cell size using the dimensions listed in the animation README or inspect frame PNGs.
- Use consistent Pixels Per Unit (PPU) across the project.
- Set Filter Mode consistently; Point (no filter) is appropriate for crisp pixel edges.
- Add colliders in Unity only where required by gameplay; these images do not define collision.

IMPORTANT QUALITY NOTE
The original generated sheet is a composed sprite sheet, not individually authored source files. Extraction preserves the supplied art and transparency, but a few effects may be grouped (for example, a cluster or splash). Inspect sprites in Unity over both light and dark backgrounds before final use.
