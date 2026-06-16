---
description: Create a new skill in Skill system
---
// turbo-all
# New Skill Workflow

## 1. PARSE `{{args}}`
Format: `SkillId: Description` | Examples: `15: Skill fires 3 bullets`, `3000:`

## 2. DESCRIPTION SOURCE
1. Attached file → use as requirements
2. Text from `{{args}}` → use as spec
3. Empty → create empty structure

## 3. DOCS (Read on-demand)
| Step | Docs |
|------|------|
| `Skill[Id].cs` | [skill-functions-skill.md](../docs/skill-functions-skill.md), [skill-functions-patterns.md](../docs/skill-functions-patterns.md) |
| `ProjectileSkill[Id].cs` | [skill-functions-attack.md](../docs/skill-functions-attack.md), [skill-functions-patterns.md](../docs/skill-functions-patterns.md) |
| CSV config | [skill-config.md](../docs/skill-config.md), [rpg-stat-types.md](../docs/rpg-stat-types.md) |

> ⚠️ DO NOT invent method names not in docs.

**Examples:** `Skill1/` Simple | `Skill10/` Explosion | `Skill5/` AOE | `Skill2000/` Complex

## 4. CREATE FILES
**Location:** `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill[Id]/`

### Skill[Id].cs
```csharp
using Assets._Game._2.BUS.GamePlay.Battle.Skills.Manager;
namespace Assets._Game._2.BUS.GamePlay.Battle.Skills.Skill[Id]
{
    /// <summary>[Description]</summary>
    internal class Skill[Id] : SkillBaseController { }
}
```
Override: `SetCharInfo()`, `SetSkillLevel()`, `UpdateSkillData()`, `ActiveSkill()`

### ProjectileSkill[Id].cs
```csharp
using Assets._Game._2.BUS.GamePlay.Battle.Skills.Manager;
namespace Assets._Game._2.BUS.GamePlay.Battle.Skills.Skill[Id]
{
    internal class ProjectileSkill[Id] : AttackBaseController { }
}
```
Override: `OnEnable()`, `OnDisable()`, `UpdateMe()`, `SetActive()`

## 5. CSV CONFIG

### Skill_[Id].csv
**Path:** `Assets/Csv/Collection/Skills/Skill_[Id].csv`
```csv
id,level,description,types,values,localize_index,value_type
[Id],1,#skill_[Id]_des_1,cooldown,3,-1,0
,,,damage,"2,0,150,0",-1,0
```
- Reference: `Skill_1.csv` (simple), `Skill_7000.csv` (passive), `Skill_2000.csv` (complex)
- Each mechanic = 1 row | Levels: row with `level`, subsequent rows empty `id,level,description`

### SkillAffectConfig.csv
**Path:** `Assets/Csv/Collection/Skills/SkillAffectConfig.csv`
```csv
skill_id,projectile_speed,projectile_number,cooldown,projectile_size,duration
[Id],TRUE,TRUE,TRUE,FALSE,FALSE
```

### SkillInfo.csv
**Path:** `Assets/Csv/Collection/Skills/SkillInfo.csv`
```csv
id,skill_type,passive_for_evol,skill_evol_id,is_evol_skill,is_evol_replace,power_id,available_in_pool,is_active,is_passive,passive_combinations
```
| Type | skill_type | is_passive | is_active |
|------|------------|------------|-----------|
| Active Magic | Magic | FALSE | TRUE |
| Active Physic | Physic | FALSE | TRUE |
| Passive | Passive | TRUE | TRUE |

**ID Ranges:** 1-99 Basic | 1000-1999 Hero | 2000-2999 Advanced | 7000+ Passive

## 6. CHECKLIST
- [ ] `Skill[Id].cs` → `SkillBaseController`
- [ ] `ProjectileSkill[Id].cs` → `AttackBaseController`
- [ ] `Skill_[Id].csv` created
- [ ] `SkillAffectConfig.csv` updated
- [ ] `SkillInfo.csv` updated
- [ ] No errors