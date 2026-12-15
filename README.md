# Archer

Profile :
<img width="640" height="440" alt="archer_profile2" src="https://github.com/user-attachments/assets/60aaa519-5cb8-47a1-805e-0cbbb09b4aa4" />

Forge :
<img width="640" height="440" alt="archer_archer" src="https://github.com/user-attachments/assets/c505d961-853e-4799-a75c-d585eac8944c" />

Player profiles for TowerFall, on FortRise 5.


> Mods that query it now ask for `"Archer"`: `Power`, `Tournament`,
> `WinCounters` and `LoaderAI` have all been switched over and must be redeployed at the
> same time.

Every player makes themselves a profile: a name, an archer, sounds, portraits, sprite
colours and their own key mapping. At the start of a match everyone picks their profile
on the archer select screen, and everything else follows.

A recoloured archer takes its colour everywhere: its name, its arrows, its shield and
all of its particles pick it up.

An `ARCHER` blade is added to the main menu, between `MODS` and `OPTIONS`.

## Start here

Two things can be made with this mod, and they are independent. A **profile** is who
*you* are; a **forged archer** is a new character. You can use profiles forever without
forging anything.

### Making a profile — two minutes, in the game

1. Main menu → **`ARCHER`** → **`+ NEW PROFILE`**. Type a name on the virtual keyboard
   (the physical keyboard works too).
2. On the profile page, set what you care about. Nothing is compulsory: `ARCHER` alone is
   already a usable profile.
3. **Back**, or `SAVE`. Both save — `SAVE` does not make saving possible, it makes it
   visible.

Then, in a match: on the archer select screen, press **Y** to cycle to your profile. Your
archer, colours, sounds, portraits and key mapping all follow.

### Making an archer — sheet, slice, compose, export

This is the [Archer Forge](#archer-forge), and it goes in four steps.

**1. Get a sprite sheet.** Any PNG with the poses laid out in a grid, or scattered as
separate islands on a transparent background. Any size: anything wider than the slicing
window is scaled down on the way in.

**2. Cut it into one PNG per pose.** From `script/`:

```bash
powershell -File slice_sheets.ps1 -Src "C:\mes\planches" -Out "%USERPROFILE%\...\Saves\Archer\sprites"
```

One directory per sheet, one PNG per pose, and nothing else — no index, no format of the
forge's own. `-Only "*bro*"` limits it to one sheet, `-Cell 32` forces the cell size when
the deduction gets it wrong. `slice_sheets.py` does the same thing if you would rather use
Python; the PowerShell version needs nothing installed and is about two and a half times
faster.

You can also just drop PNGs into that folder by hand. The pool is re-read **every time you
enter the forge**, so a slicing job re-run while the game is up is seen without
restarting.

**3. Compose, in the game.** `ARCHER` → **`ARCHER FORGE`** → `+ NEW`.

- `FRAMES` opens the poses one by one. Inside the picker, `<< SHEET` switches sheet: the
  sheet is chosen where the images are chosen, and applies to the pose you are filling
  rather than to the whole archer.
- `WINDOW X` / `WINDOW Y` set **where to cut** inside the cell. One pixel off shows —
  the character floats or sinks into the ground — hence the animated preview alongside.
- Ten body poses and six corpse poses are the core. Everything else (`HAT`,
  `ALT COSTUME OF`, `VOICE`, `VICTORY MUSIC`, colours) is optional.

**4. Try it, then ship it.** `TEST IN GAME` drops the archer straight into the running
session — no restart. Once happy, `EXPORT AS MOD` writes a real mod into
`Mods/Ebe1.Forge.<name>`, which loads normally and survives the drawing being deleted.

> A tested archer cannot be removed without restarting, and export does not handle the
> ALT costume yet. Both details are explained under [Testing and
> exporting](#testing-and-exporting).

If you would rather start from something that already works than from a blank sheet, see
[Extracting the game's archers](#extracting-the-games-archers): one command turns each of
the game's nine archers into a standalone mod to take apart.

## Contents

- [Start here](#start-here)
- [Picking your profile in a match](#picking-your-profile-in-a-match)
  - [Making or editing a profile without leaving the screen](#making-or-editing-a-profile-without-leaving-the-screen)
- [A profile's page](#a-profiles-page)
- [Sounds](#sounds)
- [Images](#images)
- [Sprite colours](#sprite-colours)
- [Archer Forge](#archer-forge)
- [Keys](#keys)
- [Moving between screens](#moving-between-screens)
- [Several players on the same archer](#several-players-on-the-same-archer)
- [Extracting the game's archers](#extracting-the-games-archers)
- [Where the data lives](#where-the-data-lives)
- [API for other mods](#api-for-other-mods)
- [Build / deployment](#build--deployment)
- [Things worth knowing](#things-worth-knowing)

## Picking your profile in a match

On the archer select screen, the **Y** button cycles through the profiles.

The name is shown above the portrait: white for `P1`/`P2`... when no profile is picked,
yellow otherwise. The cycle has one step more than the list - after the last profile
comes "no profile", then it starts again - so you can detach without going all the way
round.

Picking a profile applies its archer and costume, and **locks the arrows**: while a
profile is active, the archer is its own. The lock is lifted if its archer could not be
applied, so a player is never stuck on a character they did not choose.

The attachment survives from one match to the next: coming back to the select screen
finds the previous round's profiles.

### Making or editing a profile without leaving the screen

**UP then Y** opens a small window on the select screen: `NAME`, `ARCHER`, `COSTUME`,
`WEAPON`, `POWER LB`, `POWER RB`, and a last row to confirm. The weapon and power rows are
greyed out without the **Weapons** or **Power** mod. It is the gesture the old *CustomName* mod used, and it needs two
steps because Y on its own cycles the profiles — which is what you want ninety percent of
the time.

**It edits the profile you already have, and only creates one if you have none.** UP+Y on
a profile you have picked means "this one, I want to change it"; opening a blank page
there forced you to invent a second name for the same person. With a profile attached the
window opens on it, filled in, titled `EDIT PROFILE`, and the last row says `SAVE`.

Anything else — sounds, images, colours, key mapping — is set later on the full page, when
there is time. This window is for the person who turns up at the last minute while three
others wait.

> The screen behind is **frozen** while the window is open, keyboard included. Setting
> `MainMenu.CanAct = false` is not enough and that is exactly what let key presses through:
> that flag only governs menu *rows*, and the rollcall portraits read the pads directly
> without ever consulting it. Typing a name changed the archers behind the keyboard.

## A profile's page

The profile list opens from the `ARCHER` blade. `+ NEW PROFILE` asks for a name on the
virtual keyboard; `Alt` on a row deletes the profile.


<img width="237" height="264" alt="image" src="https://github.com/user-attachments/assets/1952e6fe-3f9c-4979-bb59-013ab54f10ce" />


| Row | What it does |
|---|---|
| `NAME` | Rename on the virtual keyboard. The data folder follows the rename. |
| `CONTROL` | Who plays this profile: `HUMAN`, or one of the installed AIs. |
| `ARCHER` | Favourite archer, on the arrows. |
| `COSTUME` | Normal or alternative costume. Greyed out if the archer has no alternative. |
| `WEAPON` | What the archer holds instead of the bow, from the **Weapons** mod. See [The weapon](#the-weapon). |
| `POWER LB` | Left trigger power, on the arrows. |
| `POWER RB` | Right trigger power, same rule. |
| `VICTORY MUSIC` | End-of-round music when this profile wins. The arrows cycle the game's tracks, Confirm opens the list of dropped files. |
| `FATALITY` | The **Arcade** fatalities this player performs: one box per fatality, several = drawn at random. None ticked (`ARCADE`) = the list ticked in Arcade's settings. Greyed out without Arcade. |
| `SOUNDS` | Sounds per event. |
| `IMAGES` | Personal portraits. |
| `COLORS` | Sprite recolouring trials. |
| `ACCENT` | The colour that announces the profile — name, fletching, particles. `AUTO` deduces it. |
| `GAMEPAD` / `KEYBOARD` | Key mapping specific to the profile. |
| `SAVE` | Saves and returns to the list. |
| `DELETE PROFILE` | Deletes, with confirmation. |

The **Back button saves too**: `SAVE` does not make saving possible, it makes it
visible.

### Virtual keyboard

Direct typing on the physical keyboard, layout and Shift included. On a pad: Confirm
types the highlighted letter, Alt deletes, Start confirms, Back cancels.

### Human or AI

`CONTROL` says who plays this profile: `HUMAN`, or the type of one of the installed AI
agents (`JIMMY` today). Attaching the profile to a slot on the select screen is what
plugs the AI in - editing the profile does not change who holds the pad, and the same
profile attached elsewhere takes its driver with it.

This is what makes an AI **a profile like any other**: it has a name, an archer,
colours, sounds and powers, because all of that lives in the profile and not in the
driver. An AI can therefore be given a power, which was not expressible before.

The row is **always shown**, greyed out on `HUMAN (NO AI MOD)` when no AI is installed.
A hidden row says nothing; a greyed one says the feature exists and a piece is missing.

The list of agents belongs to **LoaderAI**: another AI, or several difficulty levels of
the same one, will simply be extra entries here without this mod changing.

### The two powers

`POWER LB` and `POWER RB` hold the powers of the **Power** mod, which owns the list;
Archer only records which ones were chosen.

**Two slots, one per top trigger.** The Power mod puts whatever you like in them,
including **flight**, which is a power like any other: taking it means giving up a shot.
Both rows offer the same list.

`DEFAULT` leaves it to the Power mod's `Default power 1` / `Default power 2` setting,
which is not the same as no power - that is the `NONE` entry. `DEFAULT` is the first
step of the cycle, so you always come back to it without having to delete the profile.

A power is recorded by its **identifier** and not by its rank: a profile keeps its
choice even if Power adds or removes some in between. An identifier that has become
unknown is shown as-is and behaves like `DEFAULT`.

There used to be an `AURA` row under them, choosing the look of the halo. **It is gone,
and so is the notion.** An aura was a sheet row, therefore a player preference, carried
from one mod to the other by four interop interfaces. It goes back to being what it
should have stayed: an **effect of the power**, decided inside Power. A notion you remove
has to leave the *contracts* before it leaves the code, or it comes back through the
caller - so the interfaces went with it.

The dependency is **optional on both sides**: without Power the two rows stay, greyed on
`NEEDS POWER MOD`, and nothing else changes; without Archer, Power gives everyone its
default powers. Neither mod references the other at compile time.

Each addition goes into an interface of its own - `IProfilesPowerApi`,
`IProfilesPower2Api` - and never as an extra member on one already published: the interop
builds its proxy on the **shape** of the members, so a caller declaring a member absent
from the installed version gets nothing at all, not even the members that do exist.

### The weapon

`WEAPON` holds the weapon of the **Weapons** mod that replaces the bow for the whole
match: gun, shotgun, sniper, grenades, sword, boomerang, javelins, knives, axe - or the
bow itself. Weapons owns the list; Archer only records the identifier.

It sits right after the costume and before the powers: what the archer holds in hand is
still part of how it looks. The rule is the powers' one. `DEFAULT` comes first in the
cycle and leaves it to the Weapons mod's `Default weapon` setting - the bow, until it is
changed. An identifier that has become unknown behaves like `DEFAULT`.

The dependency is **optional on both sides**: without Weapons the row stays, greyed on
`NEEDS WEAPONS MOD`; without Archer, everyone gets the default weapon. Weapons asks for
`IProfilesWeaponApi` and re-reads the choice at every round.

## Sounds

The WAVs live in a **shared pool**; assigning one to a profile copies the file into its
folder, which thus becomes self-contained.

```
Saves/Archer/wav/*.wav               your files
ModFile/Content/wav/*.wav            the ones shipped with the mod, marked MOD
```

With identical file names, yours wins. The pool is re-read every time the screen opens:
you can drop files in while the game is running.

### Events

`DIE`, `DIE_BOMB`, `DIE_ENV`, `DIE_LASER`, `DIE_STOMP`, `FIRE_ARROW`, `WIN`, `EMOTE`, plus one
`KILLED_BY_<OTHER PROFILE>` per other profile.

`EMOTE` is played by the Arcade mod when the archer taunts (DOWN twice); other mods
can play any event through `IProfilesSoundApi.PlayProfileSound(playerIndex, event)`.

An event takes **several sounds**: the mod draws one at random. `KILLED_BY_X` wins over
`DIE` when it exists, being the more specific of the two.

### Every time, or now and then

Each assigned sound carries a mode, on the arrows: `ALWAYS` by default, or `SOMETIMES`.
An occasional sound passes a 25% draw before entering the final draw; if no sound is
left eligible, **the game's own sound is heard** - a line that does not come out every
time, rather than silence.

`Alt` plays the hovered file.

## Images

Six slots, one file each, picked from a pool of PNGs.

| Slot | Where | Game size |
|---|---|---|
| `ARCHER` / `ARCHER_ALT` | select screen portrait | 60x120 |
| `WIN` / `WIN_ALT` | victory portrait | 50x50 |
| `LOSE` / `LOSE_ALT` | defeat portrait | 50x50 |

The profile's costume decides which variant is applied. The preview follows the hovered
row and shows the file's dimensions. `Alt` removes the image.

```
Saves/Archer/images/*.png            your files
ModFile/Content/images/*.png         the ones shipped with the mod
```

## Sprite colours

The mod does not tint the sprite: it **builds a recoloured texture** and substitutes it,
the way the game does for team colours. The shared atlas is never modified, and two
players on the same archer each keep their own colours.

### Trials

`COLORS` opens the list of **trials** for the current archer and costume. A trial is a
named attempt: you keep several, compare, and choose.

- `+ NEW TRIAL` creates one, `+ IMPORT` reads one from the pool.
- Confirm opens the trial in the editor, `Alt` opens `EXPORT / DELETE`.
- The preview shows the **hovered** trial without activating it: you judge before you
  choose.

Trials are filed by archer and by costume. Changing archer therefore loses nothing: the
old one's stay in place and come back when you return to it.

Export writes a JSON into `Saves/Archer/trials/`, readable and editable by hand. A trial
made for another archer imports all the same; it will only appear once the profile is on
that archer.

### The two editors

**By hue family** - the shades are grouped into `RED`, `ORANGE`, `YELLOW`, `GREEN`,
`CYAN`, `BLUE`, `PURPLE`, `PINK`, plus `GREY` and `BLACK`. You pick one colour for the
family: the most widespread shade becomes exactly that one, and all the others take the
same shift in hue, saturation and brightness. Shadows stay shadows.

**Colour by colour** - the dominant hues one at a time, for fine retouching.

A row switches between the two. In both, Confirm opens the colour wheel, `Alt` the hex
entry.

### Choosing the parts

Five boxes at the top: `BODY`, `HEAD`, `BOW`, `HAT`, `CORPSE`. The palette only shows
the hues of the ticked parts, and the replacement is only written for them - a colour
set on the head no longer moves when you retouch the body, even if the two share the
hue.

Two boxes cover several sheets. `HEAD` takes the four heads: normal, hatless, crown,
back. `BOW` takes the bow **and the nocked arrow**, which only appears with it -
separating them would have let you recolour the bow while leaving an arrow in the
original colours on top of it.

### Overall adjustments

`ADJUST` gives four sliders, applied after the replacement and over the whole sprite:

| Setting | Effect |
|---|---|
| `SATURATION` | The most rewarding: washes out or brightens the whole character. |
| `HUE` | Shifts every hue at once. |
| `BRIGHTNESS` | Darkens or lightens. |
| `CONTRAST` | Handle with restraint: a twelve-pixel silhouette has only a few shades to convey its volume. |

The palette shows the **final result**, adjustments included, so the colour you pick is
the one you get.

### The preview

The animated sprite, at game size, with the corpse beside it. It runs in parallel: four
body animations, the three headwear states, six corpse poses and three bow poses -
including the drawn bow, which does not use the same frames as the resting one.

The nocked arrow is shown on that drawn pose, the only one where the game shows it too.

### In game

The recoloured textures apply to the body, the three heads, the bow, the nocked arrow,
the hat that flies off, and the corpse.

### The dominant colour

Everything the game tints with the archer's colour takes the **profile's dominant
colour**. By default it is deduced: the most widespread hue of the body, outlines and
shadows excluded - offering those would give a black that says nothing about the player.

**The deduction gets it wrong often enough to be worth overriding**, and the `ACCENT` row
of the profile page is where you do it. Surface area is a poor proxy for identity: an
archer whose clothing covers more than their skin ends up announced by the colour of
their trousers, and two profiles you tell apart at a glance both come out red. No rule
can know which of a character's colours *represents* them - that is a judgement, not a
calculation.

| Input on `ACCENT` | Effect |
|---|---|
| Left / Right | cycle the colours the character actually wears, `AUTO` included |
| Confirm | open the colour wheel, for a hue that is on no pixel |
| Alt | back to `AUTO` |

The arrows offer the character's **own** palette - body, heads, hat and bow, in order of
surface area, as the trials have left them - because the complaint is almost always that
the deduction picked the wrong one of *its* colours. The wheel is there for the tenth
case. A swatch beside the row shows the effective colour either way, and `AUTO` is
written out rather than the hex code: the difference between "I am putting up with this"
and "I chose this" is exactly what the row is for.

A chosen accent applies **even when the profile recolours nothing**. Imposing a colour to
be announced by is a setting in its own right, not an accessory of the palette.

It is used for three families of things.

**The player's name**, in the three places it appears: on the select screen, at the
start of the round, and on the round results. That is what ties the label to the
character, all the more since two players can share an archer.

**Tinted objects**: the fletching of the ordinary arrow, the feather arrow's image, and
the shield.

**Particles**, every family the game indexes by archer:

| Family | When |
|---|---|
| `PlayerDust` | running, landing |
| `Dash` | dodge, shield, ghost |
| `HyperJump` | hyper jump |
| `PurpleAmbience` | the purple archer's permanent haze |
| `PlayerFeathers` | feather arrow |
| `LaserArrowGlow` / `LaserArrowTrail` | laser arrow |

Each profile gets its **own particle types**, never a tint laid over the shared type: a
particle re-reads its type's colours for its whole life, so a colour changed after the
fact would show up on half the particles in flight.

### Team modes

They keep the game's colours entirely - sprites, names, objects and particles. Those
colours say which side you are on; replacing them would remove the information.

## Archer Forge

`ARCHER FORGE`, at the top of the profile list, builds new archers from sliced images. A
forged archer can be tried **without restarting the game**, or exported as a standalone
mod.

> [FORGE.md](FORGE.md) is the design document behind this section: what an archer is made
> of, why the pool has no index, the particle trap, and how the assembly is verified
> against a hand-made reference.

### The pool

**One directory per sheet, one PNG per pose, and nothing else.** No index, no grid, no
format of the forge's own: what can be looked at in a file explorer can be debugged
without launching the game, and an image added or replaced by hand is seen as-is.

The forge reads `Saves/Archer/sprites`, or wherever a `sprites.path` file points -
thirty thousand files are not copied afresh for every attempt. `script/slice_sheets.py`
fills that folder, but any PNG dropped in by hand will do. `script/slice_sheets.ps1`
does exactly the same thing **without Python**: same settings, same file names, and
about two and a half times faster. The pixel work is handed to a C# class compiled on
the fly - four million pixels re-read on every grid test, and pure PowerShell would take
minutes. Nothing to install: System.Drawing ships with Windows.

Files whose name starts with an **underscore** are ignored: that is what keeps the
contact sheet (`_contact.png`) out without preventing it from existing.

Any image size is accepted. Those larger than the slicing window are **scaled down** on
the way in, keeping their proportions and using nearest neighbour; smaller ones are left
alone, since enlarging them would double their pixels.

The pool is re-read **every time you enter the forge**: a slicing job re-run while the
game is up is seen without restarting.

### Composing an archer

`FRAMES` opens the poses one by one, and the sheet is picked **inside** the picker, on
the `<< SHEET` row.

There used to be a `SOURCE` row that filled every pose at once from a single sheet. It
has been removed: it assumed the Broforce layout and only worked for that. On any other
sheet it laid down nineteen images taken more or less at random, which then had to be
undone one by one — longer than starting from nothing. Choosing the sheet where you
choose the image scopes it to the pose being filled instead of to the whole archer.

`WINDOW X` and `WINDOW Y` set **where to cut** inside the source cell. The same window
serves every pose - a window adjusted pose by pose would make the character hop instead
of walk. One pixel off shows: the character floats or sinks into the ground, hence the
animated preview alongside.

### Art scale

`ART SCALE` (x1 to x6) says how much finer than a game sprite the drawing is: a Mario drawn
twice as fine as an original archer is x2. It keeps **the size of an archer** on screen;
only the detail changes.

The forge assembles the archer at the drawing's scale, then brings the sheets down to what
the session can show: x1 without the **Upscale** mod, the smaller of the drawing's and the
render's scale with Upscale's HD render on. Upscale is told how fine each texture is
through its API (`IUpscaleHdApi`), and draws it at the right size. Nothing is gained by
going finer than the render: the surplus would be lost on screen.

The pieces borrowed from the game's atlas - bow, aimer, gems - are read at x1 even when
Upscale has swapped in its enlarged atlas (`IUpscaleTextureApi` gives the factor), or they
would come out two or three times too big.

### Hat

Three slots at the end of the list, all optional: `HAT`, `BLUE HAT`, `RED HAT`. Without
an image the archer goes bare-headed - which is what every forged archer did until now.
With one, it gets back the hat that flies off when hit, the one gameplay effect all nine
of the game's archers share.

Nothing is borrowed automatically, unlike the bow or the aimer: a hat is visible, and
another archer's hat is recognisable. To take the green one's, drop its images into the
pool and pick them here.

The two team variants are optional too: without them the normal hat is re-tinted like
the rest of the character.

The image is **cropped to its drawing** and not left at the size of the slicing window.
The game centres the hat on its own texture: a nearly empty 24x24 image would make it
spin around empty space and fly askew. The game's hats are eight pixels by four.

### ALT costume

Optional. `ALT COSTUME OF` attaches a forged archer to another: it then takes **that
one's** slot in the rollcall and is picked with the ALT toggle, instead of adding a cell
to the selection.

The chain never goes past two: an archer that already has an ALT cannot become one.

When testing, the parent must be registered first - it lends its slot.

### Voice

`VOICE` gives a fallback voice among the game's, then twenty-one actions - `FIRE ARROW`,
`JUMP`, `DIE`, `WALLSLIDE LOOP`... - each of which can be replaced with a WAV from the
sound bank. The hovered row plays its file.

The labels are **derived from the event keys**, so they are identical to those of a
profile's `SOUNDS` screen for everything the two share. Two labels to keep in step
always end up drifting, and the exported file carries the key's name anyway.

The fallback works **action by action**: putting a sound on `DIE` does not make the
archer mute for the other twenty. An archer with no file at all already has a complete
voice.

### Victory music

`VICTORY MUSIC` offers `AUTO` and the game's thirteen tracks **on the arrows**;
**Confirm** opens the list of dropped files. Two gestures rather than one cycle: the
thirteen tracks are known by heart and taken on the fly, whereas a file is looked up in
a list - there are as many as you drop in.

Files are read from `Saves/Archer/music` **and** from `Saves/Archer/wav` (WAV or OGG). A
victory jingle is a WAV like any other, and forcing a copy into a second folder would
only serve to explain why there are two folders.

`AUTO` follows the fallback voice. That is not a nicety: the game reads this field as a
dictionary key **without checking it**, and an archer with no music brings down the end
of the round. So there is always a value, even when nothing was chosen.

**A dropped-in track is only heard after export**, and the row says so by showing
`(EXPORT)`. A track must be declared as a mod resource to be playable, and a resource is
built from a mod content that the hot test does not have. A tested archer therefore
falls back on the game track `AUTO` would have picked; the exported mod carries the file
into `Content/Music` and plays the right one.

### Testing and exporting

`TEST IN GAME` drops the archer into the running session. Three families of game arrays
are indexed by archer and sized at load time - particles, statistics counters, voices:
the forge lengthens them, or the game would fall over on the first dodge, the first
death, or at the end of the match. A tested archer cannot be removed: you have to
restart.

`EXPORT AS MOD` writes a real mod into `Mods/Ebe1.Forge.<name>`, which goes through the
normal loading path and survives the drawing being deleted.

An archer drawn finer than x1 is exported at x1 in the usual place, plus one version per
finer scale under `Content/Upscale/x2` ... `x{N}`, listed in `Content/Upscale/hd.xml`.
Upscale picks the one matching its render; without Upscale the x1 version plays. The
exported mod needs neither Archer nor Upscale to load.

Export does not handle the **ALT costume** yet: it would write an `<AltArcher>` naming
sheets absent from the mod, which would bring loading down. Both or neither.

## Keys

`GAMEPAD` and `KEYBOARD` give each profile its own mapping, or `GLOBAL` to follow the
game's. The mapping is installed when the profile is picked on the select screen, and
removed when you leave it.

The profile always gets a **copy** of the configuration: the game's Options screen
therefore cannot write into it by accident, and the global configuration is never
altered.

**Any pad can assign, not just the first one.** FortRise's capture screen — the
`PRESS ANY BUTTON TO MAP` overlay — walks the pads, stops at the first *attached* one and
reads only that. You could therefore enter the screen and move around with pad 2, and then
press for nothing: the overlay sat there and never answered. The right test is not which
pad is plugged in but **which pad is speaking**, because whoever is setting up a profile
does it with the controller in their hands — and the screen has no other clue, precisely
because a profile belongs to nobody until it is attached to a slot. When a specific pad
*is* named, that path is already correct and is left alone.

Both screens show `DASH LEFT`, `DASH RIGHT`, `POWER LEFT` and `POWER RIGHT` - four keys
for two roles. The game has only ONE dodge action: the two dashes are poured back into
it together, and the two power keys are read by the Power mod, which knows nothing of
them otherwise.

**`ALT DODGE` is not there**, deliberately: `XGamepadInput` pours that key into
`DodgeCheck` alongside `Dodge`, so it is a third dodge key, duplicating the two above. It
is still used for menu navigation and keeps the game's value for that - it was removed
from the setting, not from the configuration.

## Moving between screens

The back button takes you **where you came from**, and to **the row you had left**. Both
come from a navigation stack (`Core/MenuNav.cs`) rather than a parent screen hard-coded
into each `Create()`.

The difference shows as soon as a screen has two ways in: the overall adjustments open
from both colour editors, the image picker from the poses as well as from the layers. A
hard-coded value is right one time out of two there.

The stack pops EVERYTHING above the destination screen, which also catches the emergency
exits - a screen whose page has disappeared sends itself back to the list, three levels
up, without having to declare it.

## Several players on the same archer

The game forbids it, so that two identical characters cannot be confused. Recolouring
makes that reason moot, so the mod lifts the restriction.

Two players on the same archer **without** a recoloured profile will still be
indistinguishable: the restriction had its reason.

## Extracting the game's archers

`script/extract-vanilla-archers.ps1` writes one mod per game character, images,
SpriteData and `archerData.xml` included: a starting point, not a copy to play.

```bash
powershell -File extract-vanilla-archers.ps1 -Out .\vanilla
```

`-Only Pink` limits it to one character. Each output folder drops straight into
`Mods/`.

They are named **clones**, not copies: the archer shows up as `GREEN` / `CLONE`
(`GREEN` / `ALT CLONE`, `GREEN` / `SECRET CLONE` for the other entries), and its id
carries the same suffix. Keeping the game's names would put two identical entries
side by side on the select screen, and two mods declaring the same id walk over each
other as soon as you start reworking one.

**Half-declared blocks are completed from the parent.** Inheritance in this format
works per block: a missing `<Portraits>` is taken from the parent, but a `<Portraits>`
that is *present and incomplete* inherits nothing — and FortRise's archer loader reads
each child without checking it exists. Pink and White are the only two characters with
a `<SecretArcher>`, and theirs declares a `<Portraits>` with no `<NotJoined>`: that was
enough to bring the game down during mod loading, before any menu, so *nothing* showed
up at all. The script now fills the holes of already-declared blocks, and only those.

The **sounds are copied**, not referenced. The game's archers do not declare their
voice: `<SFX>` there carries an INTEGER, the index of a sound set the game holds
internally, and a mod reusing that integer copies nothing - it points at the game. The
script resolves the index (the order of the `CHAR_A`..`CHAR_I` prefixes is NOT the order
of the archers), copies the twenty-three WAVs into `Content/SFX/<archer>/` and replaces
the integer with `Content/SFX/<archer>/{action}.wav`.

ALT costumes have their own set, **completed by the base one** where it is missing -
exactly what the game does. Without that carry-over, an extracted ALT costume would have
five sounds out of twenty-three.

The **victory music stays a reference**, and that is the one limit: the game's tracks are
locked inside `MusicWaveBank.xwb`, a compressed XACT bank. There is no file to copy. The
sounds, by contrast, are WAVs sitting in `Content/SFX`.

## Where the data lives

```
Saves/Archer/
  Archer.profiles.json                  the profiles
  wav/                                  sound pool
  images/                               image pool
  trials/                               exported trials
  profiles/<PROFILE>/
    <EVENT>/*.wav                       assigned sounds
    images/<SLOT>.png                   assigned portraits
    sprite/<ARCHER>/<COSTUME>/<TRIAL>/<PART>.png
```

The JSON is authoritative; the sprite PNGs are its result, rebuildable. Renaming a
profile moves its folder; deleting it erases it.

The archer is recorded by **name**, the index only serving as a fallback: a mod that
adds or removes archers shifts the indexes, and profiles survive it.

## API for other mods

```csharp
context.Interop.GetApi<IProfilesModApi>("Archer");
```

| Member | |
|---|---|
| `HandlesRollcall` | True when this mod drives the select screen. A mod reading the same button should stand down. |
| `GetPlayerName(int)` | Displayed name: the profile, or `P1`..`P8`. Never returns empty. |
| `SetPlayerName(int, string)` | Forces a name. Picking a profile takes over again. |
| `GetProfileName(int)` | Name of the attached profile, or empty. |

Everything else lives in **interfaces of its own**, each to be asked for separately:

| Interface | Member | |
|---|---|---|
| `IProfilesRosterApi` | `GetProfileNames()`, `AssignProfile(int, string)`, `GetProfileArcher(string)`, `IsProfileAlt(string)` | The profile list, for mods composing their own roster. |
| `IProfilesPowerApi` | `GetPlayerPower(int)` | Left trigger power, or empty. |
| `IProfilesPower2Api` | `GetPlayerPower2(int)` | Right trigger power, or empty. |
| `IProfilesPowerKeysApi` | the profile's power keys | Read by the Power mod. |
| `IProfilesWeaponApi` | `GetPlayerWeapon(int)` | Weapon identifier, or empty. Read by the Weapons mod. |

One interface per addition, and never an extra member on an interface already published:
the interop's proxy is built on the **shape** of the members, so a caller declaring a
member absent from the installed version gets nothing at all - not even the members that
do exist.

`GetPlayerName` and `SetPlayerName` keep the signatures of the old `ICustomNameModApi`: a
mod that read names through CustomName only has the mod name to change.

`LoaderAI`, `Poto`, `Power`, `Tournament` and `WinCounters` are already switched to the
`Archer` name. CustomName stands down from the select screen when this mod is active.

## Build / deployment

```
dotnet build VSCode/TFModFortRiseArcher.csproj
```

The MSBuild task from `FortRise.Configuration` publishes under the project name; the
scripts in `script/` additionally produce a `release/` under the name
`tf-mod-fortrise-archer`, in line with the other mods in the repository. **`deploy.bat`
deletes both copies before reinstalling**: otherwise the mod would be loaded twice.

## Things worth knowing

- **Major version**: FortRise requires an identical major between the version a
  dependent mod asks for and the one installed. Going from `1.x` to `2.0` would mean
  updating the five mods that depend on Archer.
- **Version numbers**: every mod in the repository sits at `1.1.0` and stays there. A
  version gate on a *number* is therefore meaningless between these mods - the tournament
  had one (`>= 1.16.0`) and it silently dropped a feature the day the numbers were
  realigned. Ask for the interface, not the version: the interop already answers null
  when the members are not there.
- **Game font**: it does not draw everything. Labels go through a filter that strips
  unknown characters, without which `MeasureString` throws mid-render and the game falls
  over - an accented file name was enough.
- **"NEW!" badge**: FortRise draws its update indicator at a fixed Y, aligned on the
  topmost blade. Inserting a blade between `MODS` and `OPTIONS` means moving `MODS` up,
  and the badge then points at `ARCHER`. It only appears when updates are waiting. See
  the comment in `VSCode/Patches/MyMainMenu.cs`.
- **Namesake mod**: `Teuria.Profiles` (GameBanana 693658) covers neighbouring ground and
  also patches the select screen. The two are not meant to coexist.
