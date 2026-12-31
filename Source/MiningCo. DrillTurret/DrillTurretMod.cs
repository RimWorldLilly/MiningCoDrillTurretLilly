using Mlie;
using UnityEngine;
using Verse;

namespace DrillTurret;

public class DrillTurretMod : Mod
{
    public static DrillTurretModSettings Settings;
    private static string currentVersion;
    private string drillDamagePercentBuffer = string.Empty;
    private string fixedDrillDamageBuffer = string.Empty;
    private string drillIntervalTicksBuffer = string.Empty;
    private string targetSearchIntervalTicksBuffer = string.Empty;
    private string updateIntervalTicksBuffer = string.Empty;
    private string operateJobDurationTicksBuffer = string.Empty;
    private string idlePowerConsumptionWattsBuffer = string.Empty;
    private string lowPowerWattageBuffer = string.Empty;
    private string mediumPowerWattageBuffer = string.Empty;
    private string highPowerWattageBuffer = string.Empty;
    private string lowPowerSpeedMultiplierBuffer = string.Empty;
    private string mediumPowerSpeedMultiplierBuffer = string.Empty;
    private string highPowerSpeedMultiplierBuffer = string.Empty;
    private string baseDrillEfficiencyBuffer = string.Empty;
    private string operatorEfficiencyBonusBuffer = string.Empty;
    private string researchEfficiencyBonusBuffer = string.Empty;
    private string unresearchedYieldMultiplierBuffer = string.Empty;
    private string operatorMiningSkillLevelDivisorBuffer = string.Empty;
    private string miningExperiencePerWorkTickBuffer = string.Empty;
    private Vector2 settingsScrollPosition;

    public DrillTurretMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<DrillTurretModSettings>();
        currentVersion = VersionFromManifest.GetVersionFromModMetaData(content.ModMetaData);
    }

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var viewRect = new Rect(0f, 0f, inRect.width - 16f, 1350f);
        Widgets.BeginScrollView(inRect, ref settingsScrollPosition, viewRect);

        var listing = new Listing_Standard();
        listing.Begin(viewRect);

        listing.Label("MCDT.GeneralSettings".Translate());
        listing.GapLine();
        listing.CheckboxLabeled("MCDT.EnableIdlePowerDraw".Translate(), ref Settings.EnableIdlePowerDraw,
            "MCDT.EnableIdlePowerDrawTT".Translate());
        listing.CheckboxLabeled("MCDT.AllowUnmannedDrilling".Translate(), ref Settings.AllowUnmannedDrilling,
            "MCDT.AllowUnmannedDrillingTT".Translate());
        listing.CheckboxLabeled("MCDT.UnlimitedRange".Translate(), ref Settings.UnlimitedRange,
            "MCDT.UnlimitedRangeTT".Translate());
        listing.CheckboxLabeled("MCDT.IgnoreWalls".Translate(), ref Settings.IgnoreWalls,
            "MCDT.IgnoreWallsTT".Translate());
        listing.CheckboxLabeled("MCDT.PrioritizeDesignatedTargets".Translate(),
            ref Settings.PrioritizeDesignatedTargets, "MCDT.PrioritizeDesignatedTargetsTT".Translate());

        listing.Gap();
        listing.Label("MCDT.DrillDamageSettings".Translate());
        listing.GapLine();
        listing.CheckboxLabeled("MCDT.UseFixedDrillDamage".Translate(), ref Settings.UseFixedDrillDamage,
            "MCDT.UseFixedDrillDamageTT".Translate());
        if (Settings.UseFixedDrillDamage)
        {
            listing.Label("MCDT.FixedDrillDamage".Translate(Settings.FixedDrillDamage));
            sliderWithNumericField(listing, ref Settings.FixedDrillDamage, ref fixedDrillDamageBuffer, 1, 1000);
        }
        else
        {
            listing.Label("MCDT.DrillDamagePercent".Translate(Settings.DrillDamagePercent));
            sliderWithNumericField(listing, ref Settings.DrillDamagePercent, ref drillDamagePercentBuffer, 10, 500);
        }

        listing.Label("MCDT.DrillIntervalTicks".Translate(Settings.DrillIntervalTicks));
        sliderWithNumericField(listing, ref Settings.DrillIntervalTicks, ref drillIntervalTicksBuffer, 1, 600);
        listing.Label("MCDT.TargetSearchIntervalTicks".Translate(Settings.TargetSearchIntervalTicks));
        sliderWithNumericField(listing, ref Settings.TargetSearchIntervalTicks, ref targetSearchIntervalTicksBuffer, 1, 600);
        listing.Label("MCDT.UpdateIntervalTicks".Translate(Settings.UpdateIntervalTicks));
        sliderWithNumericField(listing, ref Settings.UpdateIntervalTicks, ref updateIntervalTicksBuffer, 1, 600);

        listing.Gap();
        listing.Label("MCDT.PowerSettings".Translate());
        listing.GapLine();
        listing.Label("MCDT.IdlePowerConsumptionWatts".Translate(Settings.IdlePowerConsumptionWatts));
        sliderWithNumericField(listing, ref Settings.IdlePowerConsumptionWatts, ref idlePowerConsumptionWattsBuffer, 0, 10000);
        listing.Label("MCDT.LowPowerWattage".Translate(Settings.LowPowerWattage));
        sliderWithNumericField(listing, ref Settings.LowPowerWattage, ref lowPowerWattageBuffer, 0, 50000);
        listing.Label("MCDT.MediumPowerWattage".Translate(Settings.MediumPowerWattage));
        sliderWithNumericField(listing, ref Settings.MediumPowerWattage, ref mediumPowerWattageBuffer, 0, 50000);
        listing.Label("MCDT.HighPowerWattage".Translate(Settings.HighPowerWattage));
        sliderWithNumericField(listing, ref Settings.HighPowerWattage, ref highPowerWattageBuffer, 0, 50000);

        listing.Label("MCDT.LowPowerSpeedMultiplier".Translate(Settings.LowPowerSpeedMultiplier));
        sliderWithNumericField(listing, ref Settings.LowPowerSpeedMultiplier, ref lowPowerSpeedMultiplierBuffer, 0.1f, 10f);
        listing.Label("MCDT.MediumPowerSpeedMultiplier".Translate(Settings.MediumPowerSpeedMultiplier));
        sliderWithNumericField(listing, ref Settings.MediumPowerSpeedMultiplier, ref mediumPowerSpeedMultiplierBuffer, 0.1f, 10f);
        listing.Label("MCDT.HighPowerSpeedMultiplier".Translate(Settings.HighPowerSpeedMultiplier));
        sliderWithNumericField(listing, ref Settings.HighPowerSpeedMultiplier, ref highPowerSpeedMultiplierBuffer, 0.1f, 10f);

        listing.Gap();
        listing.Label("MCDT.EfficiencySettings".Translate());
        listing.GapLine();
        listing.Label("MCDT.BaseDrillEfficiency".Translate(Settings.BaseDrillEfficiency));
        sliderWithNumericField(listing, ref Settings.BaseDrillEfficiency, ref baseDrillEfficiencyBuffer, 0f, 1f);
        listing.Label("MCDT.OperatorEfficiencyBonus".Translate(Settings.OperatorEfficiencyBonus));
        sliderWithNumericField(listing, ref Settings.OperatorEfficiencyBonus, ref operatorEfficiencyBonusBuffer, 0f, 2f);
        listing.Label("MCDT.ResearchEfficiencyBonus".Translate(Settings.ResearchEfficiencyBonus));
        sliderWithNumericField(listing, ref Settings.ResearchEfficiencyBonus, ref researchEfficiencyBonusBuffer, 0f, 1f);
        listing.Label("MCDT.UnresearchedYieldMultiplier".Translate(Settings.UnresearchedYieldMultiplier));
        sliderWithNumericField(listing, ref Settings.UnresearchedYieldMultiplier, ref unresearchedYieldMultiplierBuffer, 0f, 1f);

        listing.Gap();
        listing.Label("MCDT.OperatorSettings".Translate());
        listing.GapLine();
        listing.Label("MCDT.OperatorMiningSkillLevelDivisor".Translate(Settings.OperatorMiningSkillLevelDivisor));
        sliderWithNumericField(listing, ref Settings.OperatorMiningSkillLevelDivisor, ref operatorMiningSkillLevelDivisorBuffer, 1, 100);
        listing.Label("MCDT.MiningExperiencePerWorkTick".Translate(Settings.MiningExperiencePerWorkTick));
        sliderWithNumericField(listing, ref Settings.MiningExperiencePerWorkTick, ref miningExperiencePerWorkTickBuffer, 0f, 1f);
        listing.Label("MCDT.OperateJobDurationTicks".Translate(Settings.OperateJobDurationTicks));
        sliderWithNumericField(listing, ref Settings.OperateJobDurationTicks, ref operateJobDurationTicksBuffer, 60, 60000);

        if (currentVersion != null)
        {
            listing.Gap();
            GUI.contentColor = Color.gray;
            listing.Label("MCDT.CurrentModVersion".Translate(currentVersion));
            GUI.contentColor = Color.white;
        }

        listing.End();
        Widgets.EndScrollView();
        base.DoSettingsWindowContents(inRect);
    }

    private static void sliderWithNumericField(Listing_Standard listing, ref int value, ref string buffer, int min,
        int max)
    {
        var rowRect = listing.GetRect(30f);
        var fieldWidth = Mathf.Min(90f, rowRect.width * 0.35f);
        var sliderWidth = Mathf.Max(0f, rowRect.width - fieldWidth - 10f);
        var sliderRect = new Rect(rowRect.x, rowRect.y, sliderWidth, rowRect.height);
        var fieldRect = new Rect(sliderRect.xMax + 10f, rowRect.y, fieldWidth, rowRect.height);

        var previousValue = value;
        var sliderValue = Mathf.RoundToInt(Widgets.HorizontalSlider(sliderRect, value, min, max));
        if (sliderValue != previousValue)
        {
            value = sliderValue;
            buffer = value.ToString();
        }

        Widgets.TextFieldNumeric(fieldRect, ref value, ref buffer, min, max);
        value = Mathf.Clamp(value, min, max);
    }

    private static void sliderWithNumericField(Listing_Standard listing, ref float value, ref string buffer, float min,
        float max)
    {
        var rowRect = listing.GetRect(30f);
        var fieldWidth = Mathf.Min(90f, rowRect.width * 0.35f);
        var sliderWidth = Mathf.Max(0f, rowRect.width - fieldWidth - 10f);
        var sliderRect = new Rect(rowRect.x, rowRect.y, sliderWidth, rowRect.height);
        var fieldRect = new Rect(sliderRect.xMax + 10f, rowRect.y, fieldWidth, rowRect.height);

        if (string.IsNullOrEmpty(buffer))
            buffer = value.ToString("0.##");

        var previousValue = value;
        var sliderValue = Widgets.HorizontalSlider(sliderRect, value, min, max, false, null, null, null, 0.01f);
        if (!Mathf.Approximately(sliderValue, previousValue))
        {
            value = sliderValue;
            buffer = value.ToString("0.##");
        }

        Widgets.TextFieldNumeric<float>(fieldRect, ref value, ref buffer, min, max);
        value = Mathf.Clamp(value, min, max);
    }

    public override string SettingsCategory()
    {
        return "MiningCo. Drill turret";
    }
}