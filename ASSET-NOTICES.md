# MHGU Forge — artwork notices

MHGU Forge does not bundle the optional artwork in its portable application package. Artwork is requested lazily from the upstream public asset host when a relevant weapon or monster card is displayed, then cached on the user's machine at:

`%LOCALAPPDATA%\MHGUForge\Cache\Images`

The cache is limited to 100 MB and entries are refreshed after 30 days. Images are not downloaded during the initial MHGU data synchronization.

## Monster icons

Monster portraits are served from the `assets/MonsterIcons/` directory of the [MHGU Collection Tracker](https://github.com/ArmoredRaven17/mhgu-collection-tracker), which credits the Fandom community wiki as the source. Fandom community content is licensed under [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/). The icons are not modified by MHGU Forge. Forge resolves canonical names plus known abbreviated names and filename variants; if a named file is unavailable, it displays the shared Question Mark portrait rather than hiding the portrait tile. Attribution to the upstream asset host and original source is retained here. Adaptations, if any, must comply with the same license.

## Armor-slot icons

Armor equipment icons are served from the `assets/icons/` directory of the [MHGU Collection Tracker](https://github.com/ArmoredRaven17/mhgu-collection-tracker). Forge requests the rarity-specific icon for the armor slot when available and falls back to the generic slot insignia. The tracker credits Monster Hunter Wiki for these equipment icons; the source wiki content is licensed under [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/). MHGU Forge uses the source artwork unmodified and retains this attribution.

## Weapon artwork

Rarity-specific weapon equipment icons are served from the `assets/icons/` directory of the [MHGU Collection Tracker](https://github.com/ArmoredRaven17/mhgu-collection-tracker), using its documented `icon_{weapon-class}_r{rarity}.png` naming convention (`_rX` for rarity 11). If a rarity-specific icon is unavailable, Forge falls back to the matching class glyph in `assets/weapon-icons/`. The tracker identifies its equipment icons as third-party assets with separate terms; its `NOTICE.md` credits Monster Hunter Wiki and specifies CC BY-SA 4.0 for those icons. The game-derived class glyph fallback remains Capcom intellectual property. Monster Hunter Generations Ultimate and related characters, names, and in-game artwork are © Capcom Co., Ltd. MHGU Forge is an unofficial fan project and is not affiliated with or endorsed by Capcom or Nintendo.

## Upstream code and data

The upstream collection tracker source code is MIT-licensed. Its bundled assets have separate terms; see its [NOTICE.md](https://github.com/ArmoredRaven17/mhgu-collection-tracker/blob/master/NOTICE.md) for provenance and license details. This notice applies to the artwork only and does not change the license of MHGU Forge source code or its other datasets.

## Browser favicon

The browser-tab favicon uses the unmodified generic Great Sword equipment icon `icon_great_sword.png` from `docs/assets/icons/` in the [MHGU Collection Tracker](https://github.com/ArmoredRaven17/mhgu-collection-tracker). The icon is loaded directly from the upstream raw asset URL rather than generated or bundled. The tracker NOTICE identifies equipment icons as Monster Hunter Wiki artwork under CC BY-SA 4.0; retain this attribution and comply with that license.
