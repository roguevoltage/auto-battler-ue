# Auto Battler

A small three-lane **auto battler** built in Unity. The player and a CPU each own a spawner on opposite ends of the lanes. Units spawn automatically, walk toward the enemy, and fight using one ability each. Nobody controls units directly; the game plays itself.

- **Engine:** Unity `6000.3.24f1` (Unity 6.3), Universal Render Pipeline (URP 17.3)
- **Language:** C# (`Assembly-CSharp`, no custom asmdefs, no namespaces)
- **Packages in use:** Input System, uGUI (health bars), AI Navigation (installed, not used yet), Test Framework (no tests yet), Pipeline (lets the `unity` CLI drive the open editor)
- **Scene:** `Assets/Scenes/Game.unity` is the only scene in the build
- **Art:** placeholder primitives (cubes/spheres) with red/blue materials. `Assets/Kenney Castle Kit/` is a third-party CC0 asset pack (FBX/GLB/OBJ) for future castle, tower and siege visuals. Treat it as read-only vendor content.
- **Ideas backlog:** `IDEAS.txt` (team brainstorm, see "Roadmap" below)
- **Art direction:** [`ART DIRECTION.md`](ART%20DIRECTION.md). The target look is **low-poly dark fantasy**, inspired by classic 3D RTS games. Read it before you add or change models, materials, lighting, VFX, animation or UI, and follow its palette, poly budgets and team-colour rules.

## Game design

### Core loop
1. Two `UnitSpawner`s sit on the X axis: **Player at x = -5**, **CPU at x = +5**.
2. Every `MaxSpawnInterval` seconds (default 2s), each spawner instantiates a **random** unit from its `UnitDefinitions` list. Both sides currently use the same roster: Swordsman, Archer, Priest.
3. There are **three lanes** along X, offset on Z (z = -2, 0, +2). Each spawn picks a **random lane**. Lanes are strictly isolated: units only attack, buff or debuff units in their own lane. Inside a lane, units are 1D: player units move `+X` (right), CPU units move `-X` (left).
4. Every frame, each unit that is off cooldown checks its single ability:
   - **If the ability has a valid target in range**, it performs the ability and goes on cooldown (`MaxCooldown`).
   - **Otherwise** it walks forward at `MovementSpeed`.
5. Units die at 0 HP and get removed from their spawner's `SpawnedUnits` list.

There is **no win/lose condition, economy or player input yet**. The battle runs forever.

### Units (`Assets/ScriptableObjects/*.asset`)
| Unit | HP | Move speed | Ability | Role |
|------|----|-----------|---------|------|
| Swordsman | 10 | 0.6 | Sword: 2 dmg, range 0.1, cd 2s, knockback 0.2 | Melee frontliner |
| Archer | 2 | 0.3 | Bow: 1 dmg, range 3, cd 3s, no knockback | Ranged DPS |
| Priest | 1 | 0.3 | Buff: applies the Buff status to an ally, range 2, cd 2s | Support |

### Abilities (`Assets/ScriptableObjects/UnitAbilties/`, note the folder-name typo)
- **Physical** (Sword, Bow): damages an enemy in range and pushes it back by `Knockback` units.
- **Buff**: applies a status effect to an ally in range that doesn't already have it. It targets the ally **farthest from its own spawner** (the frontline).
- **Debuff**: same as Buff, but on enemies. The asset exists, but no unit uses it yet.

### Status effects (`Assets/ScriptableObjects/Status Effects/`)
- **Buff**: 2s, attack speed ×2, move speed ×2
- **Debuff**: 2s, attack speed ×0.5, move speed ×0.5
- A unit can hold at most one of each. **Buff and Debuff cancel each other out:** applying one removes the other instead of being added.
- Each effect is a spawned GameObject (sphere visual) parented to the unit. It ticks its own duration and destroys itself.

### Team colors
`UnitRenderer`: **player units are red**, CPU units are blue (`Assets/Materials/UnitRed.mat` / `UnitBlue.mat`).

## Code architecture

All gameplay code is in `Assets/Scripts/`. Data lives in ScriptableObjects; behaviour lives in small MonoBehaviour components.

### Scene singletons
- **`Game`**: `Game.Instance`. Holds references to `UnitSpawnerPlayer` and `UnitSpawnerCPU`. Code uses it to work out which side a unit is on. Also holds the `Lanes` list and `GetRandomLane()`.
- **`Lane`** (not a singleton): marker component on the `Lanes/Lane 0-2` scene objects. Its transform's z is the lane's position.
- **`StatusEffectFactory`**: `StatusEffectFactory.Instance`. Instantiates status effect prefabs and holds the canonical `StatusEffectBuff` / `StatusEffectDebuff` definitions that `UnitStatus` compares against.

Both set `Instance` in `Awake`; there's no lifetime/duplicate handling.

### Spawning: `UnitSpawner`
- Counts down `CurrentSpawnInterval`, then calls `SpawnUnit()`, which instantiates `UnitDefinition.Prefab` at the spawner's x/y and a random lane's z (the spawner's own z if there are no lanes).
- Sets `unit.Spawner = this` and `unit.Lane`, and tracks the unit in `SpawnedUnits`.
- `EnemySpawner` links to the opposing spawner. Abilities use **`Spawner.SpawnedUnits` for allies** and **`Spawner.EnemySpawner.SpawnedUnits` for enemies**. There's no physics or collider-based targeting. Both lists span all lanes, so every targeting query must filter with `IsInSameLane`.
- Prefabs: `UnitSpawner.prefab` (base) → `UnitSpawner Player` / `UnitSpawner CPU` variants. The scene overrides their position, `EnemySpawner` and roster.

### Unit composition: `Unit` prefab
`Unit` is a hub component that holds `Definition` and references to its sibling components. Each component sits on its **own child GameObject** and has a serialized `_unit` back-reference:

| Component | Responsibility |
|-----------|----------------|
| `Unit` | Hub. Holds `Definition`, `Spawner` and `Lane`. Setting `Spawner` sets `IsPlayerUnit`. |
| `UnitBehaviour` | The "AI". Each frame, if off cooldown: run the ability if `CanBeExecuted`, else `MoveForward`. |
| `UnitCombat` | Ability cooldown timer (`IsOnCooldown`, `SetCooldown`). |
| `UnitMovement` | Moves forward and applies pushback. Direction comes from comparing `Spawner` with `Game.Instance.UnitSpawnerPlayer`. |
| `UnitHealth` | HP, `TakeDamage(damage, pushback)`, `TookDamage` UnityEvent, death/removal. |
| `UnitHealthBar` | World-space uGUI `Slider`. Listens to `TookDamage`. |
| `UnitStatus` | List of active `StatusEffect`s, plus the add/cancel/remove rules. |
| `UnitRenderer` | Sets the team material on `Start`. |

`Archer`, `Swordsman` and `Priest` prefabs are **prefab variants of `Unit.prefab`** that only override `Definition`. The `UnitDefinition.Prefab` points back at its variant, so the two link in both directions.

### Data: ScriptableObjects
- `UnitDefinition`: name, prefab, `MaximumHealth`, one `Ability`, `MovementSpeed`. (Create menu: *Unit Definition*)
- `UnitAbilityDefinition` (abstract): name, icon, `MaxCooldown`, `Range`, plus the virtual `CanBeExecuted(performer)` / `TryToPerform(performer)` and the `IsInRange` / `IsInSameLane` helpers. Abilities are **strategy objects**: the targeting and effect logic lives on the ScriptableObject, so one asset is shared by every unit that uses it. **Don't keep per-unit state on an ability asset.**
  - `UnitAbilityDefinitionPhysical`: `Damage`, `Knockback`
  - `UnitAbilityDefinitionStatusEffect` (abstract): `StatusEffect` + `ApplyStatusEffect(target)`
    - `UnitAbilityDefinitionBuff` (allies)
    - `UnitAbilityDefinitionDebuff` (enemies)
- `StatusEffectDefinition`: name, prefab, icon, `MaxDuration`, `AttackSpeedModifier`, `MovementSpeedModifier`.

### Adding content
- **New unit:** create a `UnitDefinition` asset, create a prefab variant of `Unit.prefab`, point the variant's `Unit.Definition` at the asset and the asset's `Prefab` at the variant, then add the definition to the spawners' `UnitDefinitions` in `Game.unity`.
- **New ability type:** subclass `UnitAbilityDefinition` (or `UnitAbilityDefinitionStatusEffect`), add `[CreateAssetMenu(menuName = "Ability Definitions/...")]`, and implement `CanBeExecuted` and `TryToPerform`. `TryToPerform` returns `true` only when it actually acted; that's what triggers the cooldown.
- **New status effect:** create a `StatusEffectDefinition` and a prefab with a `StatusEffect` component. Note that `UnitStatus` currently hard-codes the Buff/Debuff cancel logic against the factory's two definitions.

### Conventions
- Public fields for designer-tuned values and cross-references. `[SerializeField] private _camelCase` with a read-only property for internals (`Movement => _movement`).
- PascalCase methods and public members. Files are named after their class, and abilities use the `UnitAbilityDefinition<Kind>` naming pattern.
- Component references are wired up in the Inspector, not with `GetComponent` at runtime (`UnitRenderer` is the exception).
- LINQ is fine for targeting queries (lists are small).
- Never edit `.unity`, `.prefab` or `.asset` YAML by hand unless the change is trivial and you're sure about GUIDs. Always keep `.meta` files with their assets, and never regenerate GUIDs.

## Known gaps and quirks
Keep these in mind when working nearby, and don't "fix" one silently as part of an unrelated change:
- **Status effect modifiers aren't applied anywhere yet.** `AttackSpeedModifier` and `MovementSpeedModifier` are defined, but `UnitMovement` and `UnitCombat` never read them, so buffs and debuffs are currently cosmetic.
- **`Debuff.asset` (ability) references the *Buff* status effect**, not the Debuff one.
- **Cancel case in `UnitStatus.AddStatusEffect`:** the cancelling effect's GameObject is never parented or destroyed, and its `Unit` is never set. When its timer runs out, `Kill()` throws a null reference error.
- **Physical targeting is asymmetric:** it picks the enemy with the highest `x`. For CPU units that's the nearest enemy, but for player units it's the farthest one in range.
- `IsPlayerUnit` is only set to `true` in the `Spawner` setter, never back to `false`.
- `UnitSpawner.GetPrefabToSpawn` returns `null` on an empty roster, and `Instantiate(null)` will throw.
- Death destroys the unit right away; there's no death animation or event besides list removal.

## Roadmap (from `IDEAS.txt`)
Planned by the team (marked with X): **resources and unit costs**, **global abilities** (shield, shockwave from the center), **towers that grow into fortresses**, and **player unit selection** (replacing random spawning). Other ideas: a Knight (fast, counters Archers), a catapult behind the tower, an AoE priest that converts units, cosmetics and trenches. Explicitly out of scope for now: kings and 2D movement (units stay 1D along X within their lane).

## Working in this repo
- Open the project folder in Unity Hub with editor **6000.3.24f1**, then press Play in `Assets/Scenes/Game.unity`.
- The IDE solution is `auto-battler.slnx`. VS Code config lives in `.vscode/`. The `.csproj` files are generated by Unity.
- There's no CLI build or test pipeline. Verify changes by running the scene in the editor.
- Don't commit `Library/`, `Temp/`, `Logs/` or `UserSettings/` (they're gitignored).
- Commits: don't add Claude co-author or attribution trailers.
