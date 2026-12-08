# Art Direction

**One line:** a low-poly dark fantasy battlefield, read from an RTS-style camera. Chunky, hand-painted-looking shapes under heavy, moody light. Grim world, readable armies.

We take our cues from the classic 3D RTS era of the early 2000s: exaggerated proportions, oversized weapons and shoulder pads, strong team colours, a tilted top-down camera and a battlefield you can read at a glance. Those games are a **feeling to aim for, not a source to copy**. Every model, texture, icon, logo and sound we ship is our own (or CC0, like the Kenney kit). Don't trace, recreate or name-check another game's characters, factions, UI or art.

---

## 1. Pillars

1. **Readability first.** The game plays itself, so the player is a spectator-commander. At any moment they should be able to tell *whose* unit it is, *what* it is, and *what it's doing*, without clicking anything.
2. **Low poly, high character.** Few polygons, big silhouettes. Personality comes from proportions and pose, not from detail.
3. **Dark, not murky.** The world is bleak: ash, rust, cold stone, dying light. Units and effects are the brightest, most saturated things on screen. Darkness frames the action; it never hides it.
4. **Grounded grit, magical accents.** Steel, leather, wood and stone are matte and worn. Magic (buffs, debuffs, global abilities) is the only thing allowed to glow.

---

## 2. Camera and composition

- **Camera:** perspective, pitched roughly **50–60°** down and looking along the lane from the side, so the whole lane (x = -5 to +5) is visible with some ground and sky beyond. Keep a low FOV (~30–40°) so shapes stay chunky and undistorted.
- **The lane is the stage.** The play area should be the most lit and highest-contrast part of the frame. Push the edges darker with terrain, fog and vignette.
- **Left is the player, right is the enemy.** Spawners and, later, towers or fortresses anchor the two ends and should be the largest silhouettes in the scene.
- Keep set dressing (trees, rocks, ruins) **off the lane** and below unit height near it, so it never covers units.

---

## 3. Shape language

| Element | Shapes | Notes |
|---|---|---|
| Player (red) faction | Heavier, squarer, angular plates, blunt tops | Reads as disciplined, armoured, "fortress" |
| CPU (blue) faction | Taller, narrower, spikes and hooks, pointed tops | Reads as cold, sharp, hostile |
| Frontliners (Swordsman, Knight) | Wide shoulders, big weapon, low centre of mass | Biggest unit silhouette |
| Ranged (Archer) | Slim body, long bow or hood line | Narrow, vertical |
| Support (Priest) | Robes (triangle silhouette), staff, head ornament | No weapon, clearly "caster" |
| Buildings (towers, fortresses) | Thick bases, tapering tops, oversized battlements | Grow in stages: each tier adds a clear silhouette change |

- **Proportions:** stylised heroic, about **3–4 heads tall**. Hands, weapons, helmets and shoulders are oversized by 1.5–2× to read from the RTS camera.
- **Silhouette test:** every unit must be identifiable as a flat black shape at its in-game screen size. If two units look the same in silhouette, change the shape, not the colour.
- Bevel or chamfer hard edges a little so they catch light; avoid perfectly sharp CG cubes.

---

## 4. Colour

### World palette (desaturated, cool-to-neutral)
| Role | Suggested range |
|---|---|
| Ground / mud | `#2B2622` – `#4A3F35` |
| Stone | `#3C3F44` – `#6B6E73` |
| Dead foliage | `#3E4A32` – `#5C5A3A` |
| Sky / fog | `#1C2230` – `#3A4256` |
| Wood | `#4A3424` – `#6E5038` |

### Team colours (saturated, reserved for units and buildings)
| Team | Primary | Accent / highlight |
|---|---|---|
| **Player: red** | `#B0262A` | `#E0573B` |
| **CPU: blue** | `#2A4FB0` | `#4F8CE0` |

These match the current rule in `UnitRenderer` (player = red, CPU = blue). Keep them consistent across units, banners, building trim, health bars and UI.

### Rules
- **Team colour lives on cloth and trim** (tabards, banners, shield faces, roof tiles, plumes), about **20–35% of a unit's surface**. The rest is neutral metal, leather and skin, so units feel like the world and not toys.
- **Nothing in the environment may use pure team red or team blue.** Avoid saturated reds and blues in terrain and props.
- **Magic colours** are separate from team colours:
  - Buff / beneficial: **warm gold** `#F2C14E`
  - Debuff / harmful: **sickly violet-green** `#7A4FB0` / `#7FB04F`
  - Global abilities (shield, shockwave): **white-hot core** with a gold or violet falloff
- Keep overall value low (most of the frame in the bottom 40% of brightness), with units and effects in the top 40%.

---

## 5. Modelling and texturing

- **Poly budgets (triangles):**
  - Basic unit: **300–1,500**
  - Elite or large unit (Knight, Catapult): **1,500–3,000**
  - Tower tier: **1,000–4,000**; fortress: **up to 8,000**
  - Props: **50–500**
- **Texturing:** flat or gradient colour, one of:
  1. **Palette texture:** a small shared atlas (e.g. 256×256 colour swatches), UVs snapped to swatches. This is preferred: cheap, consistent, easy to recolour per team.
  2. **Vertex colour** for props and terrain.
  - Hand-painted detail textures are fine for hero pieces later, but stay painterly. **No photo textures.**
- **Shading:** flat or slightly smoothed normals. Let silhouette and lighting do the work. Normal maps only if needed for buildings.
- **Team recolour:** author team-coloured areas against a **mask** (a dedicated palette swatch or vertex colour channel), so one mesh serves both teams through a material swap. This fits the existing `UnitRed.mat` / `UnitBlue.mat` approach.
- **Scale:** units are about **0.5 Unity units** tall at the current lane length (10 units). Re-check scale whenever the lane changes.
- **Pivot** at the feet, centred; forward = +X for player units (CPU units are mirrored by direction, not by separate meshes).

### Kenney Castle Kit
`Assets/Kenney Castle Kit/` is CC0 and a good base for towers, walls and siege props, but its stock look is bright and clean. To fit our style:
- Don't edit the vendor folder. Create **our own materials** (dark stone, weathered wood, team-coloured roofs and banners) and apply them in **our own prefabs** that wrap the kit's models.
- Add grime through lighting and fog rather than per-asset texture work.
- Mix in our own hero pieces (fortress keeps, banners, spikes) so the kit doesn't define the look on its own.

---

## 6. Lighting and atmosphere (URP)

- **Key light:** one directional "low sun" or "moon", warm-cold split. A cool ambient (`#3A4256`-ish) with a warmer, angled key, so units get a warm rim against cold surroundings.
- **Shadows:** on, soft, fairly dark. Shadows ground units on the lane.
- **Fog:** distance or height fog in a dark blue-grey to fade the world's edges.
- **Local lights:** torches and braziers on towers and spawners (warm orange point lights, small radius). They mark team bases and add pools of light at the ends of the lane.
- **Post-processing (Volume):**
  - Tonemapping: ACES or Neutral
  - Color Adjustments: slight desaturation (-10 to -20), slight cool shift
  - Bloom: low intensity, **high threshold** so only magic and fire bloom
  - Vignette: medium, darkening the edges
  - No chromatic aberration, film grain at most subtle, and no depth of field during gameplay

---

## 7. VFX

- **Stylised, not realistic.** Low-poly shapes, flat or gradient particles, short and punchy lifetimes.
- **Hits:** quick spark or flash in neutral white or orange, plus a small dust puff on knockback. Physical hits never use magic colours.
- **Projectiles (arrows, catapult stones):** chunky and slightly oversized, with a short trail so they read in motion.
- **Status effects:** replace the current placeholder spheres with a **ring or aura at the unit's feet** plus a small floating icon or particle above the head: gold for buff, violet-green for debuff. The status must read from the camera without covering the unit.
- **Death:** a quick collapse or dissolve into dark ash, about 0.5s. (Gameplay currently destroys units immediately; see "Known gaps" in `CLAUDE.md`.)
- **Global abilities:** the only effects allowed to be big and screen-filling. A shield is a translucent gold dome over the team's half; a shockwave is a white-hot expanding ring from the lane's centre with a camera shake.

---

## 8. Animation

- **Snappy, readable poses** with strong anticipation and follow-through. Hold key poses a few frames longer than realism would.
- Every unit needs at least: **idle, walk, attack, hit react, death**. The priest's "attack" is a cast.
- Attack timing should line up with the gameplay ability (damage lands on the impact frame).
- Walk cycles should be slightly heavy and purposeful (marching armies, not jogging).

---

## 9. UI

- **Theme:** dark iron, aged parchment and stone frames, with gold trim for highlights. Thin ornamental borders, not glossy modern panels.
- **Health bars:** small, crisp, world-space, in team colour on a near-black background with a thin dark outline. They must stay readable over any terrain.
- **Icons:** painted or flat-shaded, bold silhouette, one dominant colour, dark border. Ability and status icons use the magic colours above.
- **Typography:** a serif or blackletter-inspired display face for titles, and a clean, highly legible serif or sans for numbers and body text. Readability always beats flavour.
- Keep HUD elements in the screen corners and edges. The lane in the middle stays clear.

---

## 10. Do / Don't

| Do | Don't |
|---|---|
| Big shapes, oversized weapons and armour | Fine detail that disappears at camera distance |
| Team colour on cloth, trim and banners | Team colour on terrain or props |
| Glow only for magic and fire | Emissive everything |
| Dark world, bright units | Units that blend into the ground |
| Flat or palette textures | Photo textures or realistic PBR grime |
| Our own designs, inspired by the genre | Copying another game's characters, logos or UI |

---

## 11. Adding new art (checklist)

1. Does it pass the **silhouette test** at in-game size?
2. Is it within the **poly budget** for its category?
3. Does it use the **shared palette** or a palette texture, with team areas masked for red and blue?
4. Is the **pivot at the feet**, scale right next to existing units, and forward = +X?
5. Is any glow reserved for **magic or fire**?
6. Does it read under the scene's **actual lighting and post-processing** in `Game.unity`, not just in the modelling tool?
7. Third-party assets: is the licence compatible (CC0 or similar), and did you wrap it in our own prefab and materials instead of editing the vendor files?
