using System.Collections.Generic;
using UnityEngine;

public class SkillMgr : MonoBehaviour {
    private ResSvc resSvc;
    private TimerSvc timeSvc;

    public void Init() {
        resSvc = ResSvc.Instance;
        timeSvc = TimerSvc.Instance;
        PECommon.Log("Init SkillMgr Done.");
    }

    public void SkillAttack(EntityBase entity, int skillID) {
        entity.skMoveCBLst.Clear();
        entity.skActionCBLst.Clear();

        AttackDamage(entity, skillID);
        AttackEffect(entity, skillID);
    }

    public void AttackDamage(EntityBase entity, int skillID) {
        SkillCfg skillData = resSvc.GetSkillCfg(skillID);
        List<int> actonLst = skillData.skillActionLst;
        int sum = 0;
        for (int i = 0; i < actonLst.Count; i++) {
            SkillActionCfg skillAction = resSvc.GetSkillActionCfg(actonLst[i]);
            sum += skillAction.delayTime;
            int index = i;
            if (sum > 0) {
                int actid = timeSvc.AddTimeTask((int tid) => {
                    if (entity != null) {
                        SkillAction(entity, skillData, index);
                        entity.RmvActionCB(tid);
                    }
                }, sum);
                entity.skActionCBLst.Add(actid);
            }
            else {
                SkillAction(entity, skillData, index);
            }
        }
    }

    public void SkillAction(EntityBase caster, SkillCfg skillCfg, int index) {
        SkillActionCfg skillActionCfg = resSvc.GetSkillActionCfg(skillCfg.skillActionLst[index]);

        int damage = skillCfg.skillDamageLst[index];
        if (caster.entityType == EntityType.Monster) {
            EntityPlayer target = caster.battleMgr.entitySelfPlayer;
            if (target == null) {
                return;
            }
            if (InRange(caster.GetPos(), target.GetPos(), skillActionCfg.radius)
                && InAngle(caster.GetTrans(), target.GetPos(), skillActionCfg.angle)) {
                CalcDamage(caster, target, skillCfg, damage);
            }
        }
        else if (caster.entityType == EntityType.Player) {
            List<EntityMonster> monsterLst = caster.battleMgr.GetEntityMonsters();
            for (int i = 0; i < monsterLst.Count; i++) {
                EntityMonster em = monsterLst[i];
                if (InRange(caster.GetPos(), em.GetPos(), skillActionCfg.radius)
                    && InAngle(caster.GetTrans(), em.GetPos(), skillActionCfg.angle)) {
                    CalcDamage(caster, em, skillCfg, damage);
                }
            }
        }
    }

    System.Random rd = new System.Random();
    private void CalcDamage(EntityBase caster, EntityBase target, SkillCfg skillCfg, int damage) {
        int dmgSum = damage;
        if (skillCfg.dmgType == DamageType.AD) {
            int dodgeNum = PETools.RDInt(1, 100, rd);
            if (dodgeNum <= target.Props.dodge) {
                target.SetDodge();
                return;
            }
            dmgSum += caster.Props.ad;

            int criticalNum = PETools.RDInt(1, 100, rd);
            if (criticalNum <= caster.Props.critical) {
                float criticalRate = 1 + (PETools.RDInt(1, 100, rd) / 100.0f);
                dmgSum = (int)criticalRate * dmgSum;
                target.SetCritical(dmgSum);
            }

            int addef = (int)((1 - caster.Props.pierce / 100.0f) * target.Props.addef);
            dmgSum -= addef;
        }
        else if (skillCfg.dmgType == DamageType.AP) {
            dmgSum += caster.Props.ap;
            dmgSum -= target.Props.apdef;
        }
        else { }

        if (dmgSum < 0) {
            dmgSum = 0;
            return;
        }
        target.SetHurt(dmgSum);

        if (target.HP < dmgSum) {
            target.HP = 0;
            target.Die();
            if (target.entityType == EntityType.Monster) {
                target.battleMgr.RmvMonster(target.Name);
            }
            else if (target.entityType == EntityType.Player) {
                target.battleMgr.EndBattle(false, 0);
                target.battleMgr.entitySelfPlayer = null;
            }

        }
        else {
            target.HP -= dmgSum;
            if (target.entityState == EntityState.None && target.GetBreakState()) {
                target.Hit();
            }
        }
    }

    private bool InRange(Vector3 from, Vector3 to, float range) {
        float dis = Vector3.Distance(from, to);
        if (dis <= range) {
            return true;
        }
        return false;
    }

    private bool InAngle(Transform trans, Vector3 to, float angle) {
        if (angle == 360) {
            return true;
        }
        else {
            Vector3 start = trans.forward;
            Vector3 dir = (to - trans.position).normalized;

            float ang = Vector3.Angle(start, dir);

            if (ang <= angle / 2) {
                return true;
            }
            return false;
        }
    }

    public void AttackEffect(EntityBase entity, int skillID) {
        SkillCfg skillData = resSvc.GetSkillCfg(skillID);

        if (!skillData.isCollide) {
            Physics.IgnoreLayerCollision(9, 10);
            timeSvc.AddTimeTask((int tid) => {
                Physics.IgnoreLayerCollision(9, 10, false);
            }, skillData.skillTime);
        }

        if (entity.entityType == EntityType.Player) {
            if (entity.GetDirInput() == Vector2.zero) {
                Vector2 dir = entity.CalcTargetDir();
                if (dir != Vector2.zero) {
                    entity.SetAtkRotation(dir);
                }
            }
            else {
                entity.SetAtkRotation(entity.GetDirInput(), true);
            }
        }

        entity.SetAction(skillData.aniAction);
        entity.SetFX(skillData.fx, skillData.skillTime);

        CalcSkillMove(entity, skillData);

        entity.canControl = false;
        entity.SetDir(Vector2.zero);

        if (!skillData.isBreak) {
            entity.entityState = EntityState.BatiState;
        }

        entity.skEndCB = timeSvc.AddTimeTask((int tid) => {
            entity.Idle();
        }, skillData.skillTime);
    }
    private void CalcSkillMove(EntityBase entity, SkillCfg skillData) {
        List<int> skillMoveLst = skillData.skillMoveLst;
        int sum = 0;
        for (int i = 0; i < skillMoveLst.Count; i++) {
            SkillMoveCfg skillMoveCfg = resSvc.GetSkillMoveCfg(skillData.skillMoveLst[i]);
            float speed = skillMoveCfg.moveDis / (skillMoveCfg.moveTime / 1000f);
            sum += skillMoveCfg.delayTime;
            if (sum > 0) {
                int moveid = timeSvc.AddTimeTask((int tid) => {
                    entity.SetSkillMoveState(true, speed);
                    entity.RmvMoveCB(tid);
                }, sum);
                entity.skMoveCBLst.Add(moveid);
            }
            else {
                entity.SetSkillMoveState(true, speed);
            }

            sum += skillMoveCfg.moveTime;
            int stopid = timeSvc.AddTimeTask((int tid) => {
                entity.SetSkillMoveState(false);
                entity.RmvMoveCB(tid);
            }, sum);
            entity.skMoveCBLst.Add(stopid);
        }
    }
}