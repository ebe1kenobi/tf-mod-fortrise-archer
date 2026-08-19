# The archer forge

A player assembles their own archer from the game's menu: they pick images pose by pose,
fix what they do not like, try the result immediately, and export it as a mod when happy.

This is the design document — the *why*. For the how-to, see the
[README](README.md#making-an-archer--sheet-slice-compose-export).

**Status.** Working and in use. Archers have been forged, tested hot, exported, and
re-imported. What is still rough is listed at the end.

## The way in

Main menu → `ARCHER` → `ARCHER FORGE`, at the top of the profile list.

There is no `FORGE` blade of its own on the main menu: the blades sit with no gap between
them and `QUIT` already touches the bottom of the screen, so inserting a second one after
`ARCHER` would mean moving three others.

An archer's page:

| Row | What it does |
|---|---|
| `NAME` | Short name, no spaces. It doubles as the sprite id and as the export folder name. |
| `TOP NAME` / `BOTTOM NAME` | The two lines of the name shown in game. |
| `FRAMES` | Opens the poses one by one. `Alt` empties one. |
| `SIZE / CROP` | Size and cropping, applied to **every** image at once. |
| `COLORS` | Recolouring trials. |
| `WINDOW X` / `WINDOW Y` | Moves the cutting window one pixel at a time, preview in sight. |
| `ALT COSTUME OF` | Makes this drawing the ALT costume of another one. |
| `VOICE` | The sound set. |
| `VICTORY MUSIC` | Track or dropped file played when this archer wins. |
| `BORROWED HUE` | Hue of the bow, aimer, wings and gems. |
| `TEST IN GAME` | Registers the archer hot. It shows up at select with no restart. |
| `EXPORT AS MOD` | Writes a complete FortRise mod into `Mods/`. |
| `SAVE` | Saves and returns. Back saves too. |

### There is no `SOURCE` row any more

It used to pick one sheet and pre-fill every pose at once. That worked because the
Broforce sheets all share a layout — cell (0,0) is standing, (21,4) is the jump, (16,7)
the corpse on the ground — and it worked **only** for them. On any other sheet it laid
down nineteen images taken more or less at random, which then had to be undone one by
one: longer than starting from nothing.

The sheet is now chosen where the images are chosen, on the `<< SHEET` row of the picker,
and it applies to the pose being filled rather than to the whole archer.

## What an archer is made of

Measured on `tf-mod-fortrise-archer-brones`, the hand-made precedent that runs. A TowerFall
archer is not an image, it is a couple of dozen sheets.

| Piece | Format | Where it comes from |
|---|---|---|
| Body | 10 images of 24x24, side by side | **chosen** |
| Red / blue body | same | derived by hue shift |
| Corpse | 6 images of 24x24 | **chosen** |
| Red / blue / flash corpse | same | derived |
| Bare / crowned head | 5 images of 10x10 | empty by default |
| Bow + team variants | 6 images of 12x10 | borrowed from the game, tinted |
| Aimer, wings, gems | 30x10, 120x20, 40x20 and 160x40 | borrowed, tinted |
| Joined / notJoined portraits | 60x120 | scaled up from the standing pose |
| Win / lose portraits | 50x50 | same |
| Statue | 20x20 | same |

**Sixteen images to choose** — ten for the body, six for the corpse — and everything else
is derived. That ratio is what makes the forge usable: nobody is asked to draw a 60x120
bust. The full slot table holds 37 entries once the optional hat, head states and crown
are counted.

## The three hat states

The game shows an archer three ways: bare-headed, hatted, crowned. It is the **head** that
changes, never the body — **except during a slide**, where the head is hidden and the body
must therefore carry the headgear itself. Hence three slide images, and three head sheets.

The forge **derives** them rather than making you redraw them:

| What you supply | What is made of it |
|---|---|
| The five bare-head images | `HeadNoHat` |
| `HAT` (the one that already flies off) | `HeadNormal` = bare head + hat |
| `CROWN`, one image | `HeadCrown` = bare head + crown |
| `SLIDE` | slide-with-hat and slide-with-crown, ornament placed only when the head is hidden |

The hatted-head and crowned-head slots still exist, to take back control: a cap that
changes the silhouette, or an archer taken from a mod that ships all three sheets. A chosen
image always wins over a derived one.

The case worth the detour: **a drawing with no head at all, but with a hat.** The hatted
state is then the hat *alone*, and the bare state stays empty. A character carrying its
head inside its body — anything out of a Broforce sheet — cannot lose a hat drawn with it;
pulled out as a head sprite, it flies off. That was the last gameplay effect of the game's
archers still missing, and it costs one image.

All three sheets are **team-tinted** like the body, by the same hue shift. Without that, an
archer with a separate head kept a green head on a red body — and the hat with it, since it
is placed on the head. The `BLUE HAT` and `RED HAT` slots stay useful for the hat that
*flies off*, which is a separate image and not a piece of the character.

## The head that follows the body

The game hooks the head at a height **per body frame**: on the green archer, 19 standing,
20 on the first running frame, 15 ducking. That is what makes a head live instead of float.

`HEAD Y`, on the layers screen of a body pose, sets that gap. Import reads it off a
reworked archer; this row is the only way to give it to an archer drawn here.

The direction is the forge's — right moves the character down — while the stored value is
an **anchor** offset, whose sign is the opposite. The flip happens once, in
`ForgeSlots.HeadYOrigins`, and nowhere else.

## What the forge still does not represent

Measured on the green archer, the model of the genre:

| Sheet | Images | Cited | What the forge takes |
|---|---|---|---|
| Body | 48 | 35 | 12 |
| Head x3 states | 24 each | 17 | 5 each |

- **The slide is an eight-frame animation** on the game's archers; the forge lays down one,
  held for the length of the slide.
- **The head has seventeen images**: the five basics, plus fall variants — alternating over
  two frames, the head lolls — and jump variants. The forge's thirteen animations all point
  at its five images.

None of this stops an archer working: what is lost is movement, not poses.

## Retouching images: size and cropping

`SIZE / CROP` on the page sets **every image at once**; the same row on the layers screen
sets only **the current image**. It is the same screen — the same settings, on a different
number of images.

| Row | What it does |
|---|---|
| `SIZE` | Percentage of the file's size, in steps of 5. |
| `CROP LEFT/RIGHT/TOP/BOTTOM` | Pixels removed from each edge, counted on the file. |
| `FLIP H` / `FLIP V` | Flips the image inside its frame, without moving it. |
| `ROTATION` | Around the image centre, in steps of 15 degrees. |
| `TRIM` | Crops each image to its opaque pixels — image by image, each having its own empty margin. |
| `RESET` | Puts the images back the way they are in the pool. |

Four things to know, and none of them is guessable:

- **Nothing is written to the pool.** A retouch is a setting on the drawing: it can be
  undone, and the same image served to two archers can be set differently in each.
- **Size is absolute**, as a percentage of the file. Setting 40% twice gives the same
  image; a relative setting would shrink on every pass.
- **Shrinking happens around the ANCHOR**, not the image corner. The anchor is the point
  the game puts on the character's position — the feet on the ground. Shrinking from the
  corner would leave everything you shrink floating in the air.
- **Cropping does not move what is left**: it compensates for the shift it causes, or every
  removed edge would need a re-align.

The horizontal flip deserves a word: it is not an effect, it is a rescue. The game's
archers are drawn facing **right**, bow in front, and it is the game that flips them for
the other direction. A sheet taken elsewhere and drawn facing left therefore gives a
character running backwards — on every image at once, and this row puts it straight.

Rotation turns around the image centre, the centre staying put: the frame grows by
whatever it takes for nothing to fall out, and the offset follows on its own. **Quarter
turns are exact** — a transposition, not a resampling: four times 90 degrees gives the
original back pixel for pixel, and the opaque pixel count does not move. Other angles lose
a few pixels on the way — 3 out of 156 at 45 degrees on Brones' standing pose — which is
fine for tilting an arm or laying a corpse down, but must not be used to straighten a
sheet.

Everything is nearest-neighbour, with no interpolation: a sprite with hard edges must keep
them. Shrinking therefore eats whole columns, and a strong reduction can put the feet a
pixel too high; round factors — a half, a quarter — are the safest, and `WINDOW Y` catches
the rest.

## The orange frame, and previews at real size

Previews are at the sprite's **real size** as it will be in game, from the first screen to
the last. An enlarged preview always flatters, and you would only discover after export
that the character is twice the size of an archer. The left trigger cycles 1x, 2x, 4x, 8x
to examine a detail; the setting is shared across every screen.

The orange rectangle no longer cuts anything — the real frame is measured on the chosen
images, see `ForgeCompose.FrameOf`. It now shows **the room a game archer would take**:
12x20, anchored at the bottom and two pixels right of centre, like the green and yellow
ones. Aligned on the same anchor as the pose, feet on the ground — two rectangles of
different sizes can only be compared if they rest in the same place.

It answers the only question that matters in front of an image taken from elsewhere: by how
much does this character overflow an original archer?

## The pool

**One directory per sheet, one PNG per pose, and nothing else.**

There used to be an `index.json` per sheet describing the grid, and cells were designated
by a row/column pair. That pair was a detour: it existed only to rebuild a file name, and
it forced every sheet to declare its grid. Two sources of truth for one thing — the file
and the index — which drifted apart as soon as a slicing job was re-run. The file name is
enough, and it cannot fall out of step with itself. The pool is read by listing a
directory.

`script/slice_sheets.ps1` fills it — same settings and same file names as
`slice_sheets.py`, about two and a half times faster, and nothing to install: the pixel
work goes to a C# class compiled on the fly, and System.Drawing ships with Windows. Any
PNG dropped in by hand does just as well.

Files whose name starts with an **underscore** are ignored: that is what keeps the contact
sheet out without preventing it from existing.

The pool lives in the mod's save space, next to the profiles:

```
FortRise/Saves/Archer/sprites/<sheet>/<pose>.png
```

A `sprites.path` file redirects it elsewhere — thirty thousand files are not copied afresh
for every attempt, and one can work straight from a repository.

It is re-read **every time you enter the forge**: a slicing job re-run while the game is up
is seen without restarting.

### Slice with duplicates kept

The slicers write two rigorously identical cells only once. That is sensible for filing
images and wrong for the forge: the discarded cell has no file, the forge believes the pose
is empty, and the slot ends up filled by the standing pose. **28 poses across 16 sheets**
are in that case — `mookWarlock_anim` and `TankBroTank_Gun_Anim` lose their second and
third running frames, and start limping without anything reporting an error.

Pass `-KeepDuplicates`. `ForgeBank.Duplicates` counts what the slicing discarded, so the
screen can say so instead of leaving you to hunt.

### What is still badly sliced

Around thirty sheets — those whose drawings touch, or where the deduction lands on an
absurd cell. `mookbig_anim` comes out in 128-pixel cells where the real one is 32. Nothing
depends on them, so they bother nobody; fixing them is still to do, without urgency.

## Architecture

### Core

| File | Role |
|---|---|
| `ForgeSlots.cs` | The slots: name, destination sheet, index in the sheet, image size. Single source of truth, modelled on Brones' `spriteData.xml`. |
| `ForgeBank.cs` | The pool: enumerates directories, loads previews on demand and releases them. |
| `ForgeCell.cs` | One image of the pool, designated by its file name. |
| `ForgeDesign.cs` | The archer being made: names, colours, cutting window, and a layer stack per slot. |
| `ForgeCompose.cs` | Assembles one pose: stacks its layers, applies crop, flip, rotation and scale. |
| `ForgeBuild.cs` | The full assembly: side-by-side `Texture2D` sheets, plus red, blue and flash variants. |
| `ForgeStorage.cs` | Reads and writes forged archers, in a file separate from the profiles. |
| `ForgeRegister.cs` | Hot registration into FortRise. |
| `ForgeParticles.cs` | Lengthens the game's per-archer particle arrays. |
| `ForgeStats.cs` | Same, for the statistics counters. |
| `ForgeVoice.cs` / `ForgeMusic.cs` | Sound set and victory music. |
| `ForgeExport.cs` | Writes a standalone mod to disk. |
| `ForgeImport.cs` | The reverse path: takes an installed archer, slices its sheets into the pool, and returns a drawing that points at them. |
| `ForgeBorrowed.cs` | The pieces borrowed from the game — bow, aimer, wings, gems — and their tinting. |
| `ForgePixels.cs` | One image's retouches: crop, resize, read transparent margins. |
| `ForgeZoom.cs` | The preview zoom level, shared by every screen. |

### UI

| Screen | What it does |
|---|---|
| `UIForgeList` | The list of forged archers. `+ NEW ARCHER`, `IMPORT ARCHER`, `Alt` to delete. |
| `UIForgeEdit` | The page: names, `FRAMES`, `SIZE / CROP`, `COLORS`, window, ALT, voice, music, hue, test, export. |
| `UIForgeImport` | Installed archers that can be taken over, one per row, with the mod they come from. |
| `UIForgeFrames` | The slots, with a thumbnail beside each. An empty slot shows. |
| `UIForgeFramePicker` | Choosing an image for a slot: `<< SHEET` switches sheet, Confirm replaces, `Alt` stacks. |
| `UIForgeLayers` | A pose's layer stack: order, per-image and per-sheet offsets, `HEAD Y`, removal. |
| `UIForgeAdjust` | Size and cropping: every image from the page, one image from the layers. |
| `UIForgePreview` | The animated render of the assembled body — walk, jump, dodge — while choosing. |
| `UIForgeVoice` / `UIForgeVoicePicker` | The sound set, and picking a file for one event. |
| `UIForgePanel` | The shared frame those screens are drawn in. |

## Hot registration

FortRise allows it. `RegistryQueue.AddOrInvoke` calls the invoker without waiting once
`loadState == Ready`, and `IModSubtextures.RegisterTexture` accepts a `Func<Subtexture>` —
so a texture built in memory, exactly what `SpriteRecolor` already makes.

The order is forced by the dependencies:

1. `RegisterTexture` for each assembled sheet.
2. `RegisterSprite<string>` for the body, the heads, the bow.
3. `RegisterCorpseSprite<string>` for the corpse.
4. `RegisterMenuSprite<string>` for the rollcall gem.
5. `RegisterArcher` with the `ArcherConfiguration` that ties them together.

### Testing the same archer again

`TEST IN GAME` can be called as many times as you like. The archer is not re-registered —
FortRise cannot remove one, and a second under the same name would leave two entries, one
of them dead — so instead **what the first one shows is replaced**.

That is possible because nothing is frozen in an `ArcherData`: its sprites are designated
by id, resolved when the player appears, and its images by the object itself.
`ForgeRegister.Apply` therefore redoes the same assignments `ModArchers.Invoke` made on the
first attempt, on the structure already in place. The archer's index does not move, so
nothing shifts.

Two consequences to know:

- A player already on the field keeps the sheets they were born with. Restart the match,
  not the game.
- Whatever was registered in the meantime — textures, sprites, sounds — stays in the
  registries. They cannot be taken out, and it is a few sheets per attempt in a session
  whose whole purpose is attempts.

### The particle trap

`Particles.Load()` builds six arrays sized on the archer count of the moment: `Dash`,
`HyperJump`, `LaserArrowGlow`, `LaserArrowTrail`, `PlayerDust`, `PlayerFeathers`. An archer
added afterwards carries an index outside those arrays, and the game falls over **on the
first dodge**, not at select — which makes it an easy failure to miss in testing.

The forge therefore lengthens them itself after each registration, copying the existing type
and giving it the new archer's colours. `ProfileParticles` already knows how to copy a
`ParticleType` and shift its hues; it is the same gesture. `ForgeStats` does the same for
the statistics counters, which fail at the end of the match rather than on a dodge.

### What stays imperfect when hot

The archer count changes under an interface that may already have read it. FortRise's
blacklist and the rollcall lock both compare against `ArcherData.Archers.Length`. The risk
is low and clears by leaving the menu — but export exists for anyone who wants a permanent
archer: a mod written to disk goes through the normal loading path, the one Brones already
validates.

## Export

`EXPORT AS MOD` writes a complete mod into `FortRise/Mods/Ebe1.Forge.<name>/`, in exactly
the shape of the Brones mod:

```
Ebe1.Forge.<name>/
  meta.json
  Content/Atlas/GameData/archerData.xml
  Content/Atlas/SpriteData/spriteData.xml
  Content/Atlas/SpriteData/corpseSpriteData.xml
  Content/Atlas/SpriteData/menuSpriteData.xml
  Content/Atlas/sprites/...
```

Two rules learned the hard way on Brones, which the generator inherits:

- The corpse goes in `corpseSpriteData.xml` and nowhere else. The loader files each entry
  by the file that contains it; declared in `spriteData.xml`, it cannot be found and the
  game falls over on the first death.
- The rollcall gem is a `sprite_string` in `menuSpriteData.xml`, read by
  `ArcherPortrait.InitGem`. Declared as a `sprite_int`, it cannot be found from there.

**The ALT costume is not exported yet.** It would write an `<AltArcher>` naming sheets absent
from the mod, which would bring loading down. Both or neither — so for now, neither.

## Import

`IMPORT ARCHER`, at the top of the list, takes over an already-installed archer: your own,
exported and then tried in game, or somebody else's.

Nothing is asked of its author, because everything needed is already in what the **game**
requires of them:

| Mod file | What is read from it |
|---|---|
| `GameData/archerData.xml` | What an archer is: displayed name, colours, and which sprites are its body and corpse. |
| `SpriteData/*.xml` | How those sheets are cut — image size, anchor — and which image plays which animation. |

Three things worth saying, because none of them is guessable:

- **Start from `archerData.xml`, not from the PNGs.** Looking for images under
  `sprites/player` finds the same files, but under the sprite's name — `GCBody` instead of
  `GreenClone` — and with no way to know which of the directory's eight files is the
  character. Any element whose name ends in `Archer` is one: `Archer`, `AltArcher` for the
  costume, `SecretArcher` for the unlockable.
- **Poses are found by animation NAME, not by image rank.** Ranks are not the same
  everywhere: on the game's archers image 3 is the ledge, on the ones the forge exports it
  is the third running frame. The name is the same on both sides — it is what the game
  looks up.
- **A sheet is a grid, not a strip.** The green archer keeps its eight slide images on its
  third row; looking on a single line would lose three quarters of them.

The anchor that is read becomes the drawing's window, and every sheet that does not share it
gets the offset that brings it back. That is what allows a 20x20 archer to be taken over like
a 24x24 one with nothing to re-align by hand.

Import **copies**: the poses enter the pool, the drawing points at them, and the original mod
is untouched. Uninstalling it does not break what was imported.

### The head, which is not a sheet like the others

The game places it on the body itself, and it **overwrites its sprite's origin** on every
frame:

```
Origin.Y = headYOrigins[current body frame]   // always, unbounded
Origin.X = headXOrigins[current body frame]   // only if the array is long enough
```

Import takes that rule as it is. The head enters the slots framed like the body, aligned on
the **standing** pose; the other poses' gaps — 19 standing, 20 on the first running frame,
15 ducking on the green archer — are read off and re-declared in our own `HeadYOrigins`. The
head therefore follows the body instead of staying rigid: without them, a ducking character
would keep its head four pixels too high.

`SlideHead` is taken from the mod rather than guessed: the game's archers answer no, their
slide images already carrying the head, and putting a second one on top would make two.

An archer carrying its head inside its body — everything the forge exports — has a head sheet
that is **entirely transparent**: `BronesNoHat.png` is 50x10 and does not contain one opaque
pixel, where the green archer's contains 975. An empty image is never imported, so that case
resolves itself.

What is not taken over: everything derived at build time — team variants, flash silhouette,
portraits, statue — and the back lock (`headBackSprite`), which few archers have and for
which the forge has no slot.

Verified outside the game on the seven installed archers — Madeline, Badeline,
MadelineButPink, Brones, Brodread, GreenClone, GreenCloneAlt: every pose comes back identical
to the pixel, anchor on anchor. Only `run3` is missing from GreenClone, and it is genuinely
missing — its running animation only cites two images.

The head is verified the same way, by comparing what the forge assembles against what the
game draws with its own arrays: **GreenClone's nine poses are identical to the pixel**, slide
and duck included.

## How the assembly is verified

The Brones archer was made by hand, then proven in game. Its sheets are therefore a
reference: the forge, starting from the same source sheet and the same coordinates, must find
them again to the pixel.

`script/forge_verify.py` transcribes the calculation in `ForgeBuild.cs` and runs it from the
sliced pool, like the C# does in game. It compares the twenty-two sheets of Brones' two
costumes — body, team tints, corpse, flash, portraits.

```
python script/forge_verify.py
22 planches identiques a la reference.
```

This is not a formality: the check found two real defects. Channels were truncated instead of
rounded, which moved hundreds of pixels by one point on every tinted sheet; and transparent
pixels kept their colour, invisible in game but enough to fail any comparison. Both are fixed,
in the C# as in the prototype.

When `ForgeBuild.cs` changes, `forge_verify.py` changes with it, or the check no longer means
anything.

## What is still rough

- **The ALT costume is not exported.** Testing it hot works; exporting does not. See above.
- **Animations use one image where the game uses several** — the slide especially, and every
  head state. What is missing is not the drawing, it is a coordinate table that today knows
  only one image per animation.
- **Around thirty sheets in the pool are badly sliced**, and are filtered out rather than
  fixed.
- **The back lock (`headBackSprite`) has no slot**, so it is lost on import.
