using UnityEngine;
using Verse;

namespace DrillTurret;

public class DrillTurretModSettings : ModSettings
{
    public bool EnableIdlePowerDraw;
    public bool AllowUnmannedDrilling = true;
    public bool UnlimitedRange;
    public bool IgnoreWalls;
    public bool PrioritizeDesignatedTargets = true;
    public bool UseFixedDrillDamage;

    public int DrillDamagePercent = 100;
    public int FixedDrillDamage = 100;
    public int DrillIntervalTicks = 30;
    public int TargetSearchIntervalTicks = 30;
    public int UpdateIntervalTicks = 30;
    public int OperateJobDurationTicks = 1500;

    public int IdlePowerConsumptionWatts = 25;
    public int LowPowerWattage = 500;
    public int MediumPowerWattage = 1000;
    public int HighPowerWattage = 1500;

    public float LowPowerSpeedMultiplier = 0.5f;
    public float MediumPowerSpeedMultiplier = 1f;
    public float HighPowerSpeedMultiplier = 1.5f;

    public float BaseDrillEfficiency = 0.25f;
    public float OperatorEfficiencyBonus = 0.5f;
    public float ResearchEfficiencyBonus = 0.25f;
    public float UnresearchedYieldMultiplier = 0.75f;
    public int OperatorMiningSkillLevelDivisor = 20;
    public float MiningExperiencePerWorkTick = 0.11f;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref EnableIdlePowerDraw, "EnableIdlePowerDraw");
        Scribe_Values.Look(ref AllowUnmannedDrilling, "AllowUnmannedDrilling", true);
        Scribe_Values.Look(ref UnlimitedRange, "UnlimitedRange");
        Scribe_Values.Look(ref IgnoreWalls, "IgnoreWalls");
        Scribe_Values.Look(ref PrioritizeDesignatedTargets, "PrioritizeDesignatedTargets", true);
        Scribe_Values.Look(ref UseFixedDrillDamage, "UseFixedDrillDamage");

        Scribe_Values.Look(ref DrillDamagePercent, "DrillDamagePercent", 100);
        Scribe_Values.Look(ref FixedDrillDamage, "FixedDrillDamage", 100);
        Scribe_Values.Look(ref DrillIntervalTicks, "DrillIntervalTicks", 30);
        Scribe_Values.Look(ref TargetSearchIntervalTicks, "TargetSearchIntervalTicks", 30);
        Scribe_Values.Look(ref UpdateIntervalTicks, "UpdateIntervalTicks", 30);
        Scribe_Values.Look(ref OperateJobDurationTicks, "OperateJobDurationTicks", 1500);

        Scribe_Values.Look(ref IdlePowerConsumptionWatts, "IdlePowerConsumptionWatts", 25);
        Scribe_Values.Look(ref LowPowerWattage, "LowPowerWattage", 500);
        Scribe_Values.Look(ref MediumPowerWattage, "MediumPowerWattage", 1000);
        Scribe_Values.Look(ref HighPowerWattage, "HighPowerWattage", 1500);

        Scribe_Values.Look(ref LowPowerSpeedMultiplier, "LowPowerSpeedMultiplier", 0.5f);
        Scribe_Values.Look(ref MediumPowerSpeedMultiplier, "MediumPowerSpeedMultiplier", 1f);
        Scribe_Values.Look(ref HighPowerSpeedMultiplier, "HighPowerSpeedMultiplier", 1.5f);

        Scribe_Values.Look(ref BaseDrillEfficiency, "BaseDrillEfficiency", 0.25f);
        Scribe_Values.Look(ref OperatorEfficiencyBonus, "OperatorEfficiencyBonus", 0.5f);
        Scribe_Values.Look(ref ResearchEfficiencyBonus, "ResearchEfficiencyBonus", 0.25f);
        Scribe_Values.Look(ref UnresearchedYieldMultiplier, "UnresearchedYieldMultiplier", 0.75f);
        Scribe_Values.Look(ref OperatorMiningSkillLevelDivisor, "OperatorMiningSkillLevelDivisor", 20);
        Scribe_Values.Look(ref MiningExperiencePerWorkTick, "MiningExperiencePerWorkTick", 0.11f);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            DrillDamagePercent = Mathf.Clamp(DrillDamagePercent, 10, 500);
            FixedDrillDamage = Mathf.Clamp(FixedDrillDamage, 1, 1000);
            DrillIntervalTicks = Mathf.Clamp(DrillIntervalTicks, 1, 600);
            TargetSearchIntervalTicks = Mathf.Clamp(TargetSearchIntervalTicks, 1, 600);
            UpdateIntervalTicks = Mathf.Clamp(UpdateIntervalTicks, 1, 600);
            OperateJobDurationTicks = Mathf.Clamp(OperateJobDurationTicks, 60, 60000);

            IdlePowerConsumptionWatts = Mathf.Clamp(IdlePowerConsumptionWatts, 0, 10000);
            LowPowerWattage = Mathf.Clamp(LowPowerWattage, 0, 50000);
            MediumPowerWattage = Mathf.Clamp(MediumPowerWattage, 0, 50000);
            HighPowerWattage = Mathf.Clamp(HighPowerWattage, 0, 50000);

            LowPowerSpeedMultiplier = Mathf.Clamp(LowPowerSpeedMultiplier, 0.1f, 10f);
            MediumPowerSpeedMultiplier = Mathf.Clamp(MediumPowerSpeedMultiplier, 0.1f, 10f);
            HighPowerSpeedMultiplier = Mathf.Clamp(HighPowerSpeedMultiplier, 0.1f, 10f);

            BaseDrillEfficiency = Mathf.Clamp01(BaseDrillEfficiency);
            OperatorEfficiencyBonus = Mathf.Clamp(OperatorEfficiencyBonus, 0f, 2f);
            ResearchEfficiencyBonus = Mathf.Clamp01(ResearchEfficiencyBonus);
            UnresearchedYieldMultiplier = Mathf.Clamp01(UnresearchedYieldMultiplier);
            OperatorMiningSkillLevelDivisor = Mathf.Clamp(OperatorMiningSkillLevelDivisor, 1, 100);
            MiningExperiencePerWorkTick = Mathf.Clamp(MiningExperiencePerWorkTick, 0f, 1f);
        }
    }
}