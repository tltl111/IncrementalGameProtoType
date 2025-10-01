using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    // Resource UI
    public TMP_Text breadText, goldText, grainText, stoneText, woodText;

    // Worker UI
    public TMP_Text workerText, idleWorkerText;
    public TMP_Text bakerText, goldMinerText, farmerText, stoneMinerText, woodCutterText;

    // Building UI
    public TMP_Text bakeryText, farmText, forestryText, goldMineText, houseText, quarryText;

    private string FormatDelta(float value) => value > 0 ? $"+{value:0.0}" : $"{value:0.0}";

    private void UpdateUIText(TMP_Text textField, string name, int value, float rate)
    {
        textField.text = $"{name}: {value} ({FormatDelta(rate)})";
    }

    private void UpdateWorkerUI(TMP_Text textField, string name, int count)
    {
        textField.text = $"{name}: {count}";
    }
    private void UpdateWorkerUI(TMP_Text textField, string name, string count)
    {
        textField.text = $"{name}: {count}";
    }

    public void UpdateUI(ResourceManager rm)
    {
        var rate = rm.CalculateRates();
        int idleWorkers = rm.workerManager.totalWorkers - rm.workerManager.GetAssignedWorkers();

        // Resources
        UpdateUIText(breadText, "Bread", rm.bread, rate.breadPerSec);
        UpdateUIText(goldText, "Gold", rm.gold, rate.goldPerSec);
        UpdateUIText(grainText, "Grain", rm.grain, rate.grainPerSec);
        UpdateUIText(stoneText, "Stone", rm.stone, rate.stonePerSec);
        UpdateUIText(woodText, "Wood", rm.wood, rate.woodPerSec);

        // Workers
        UpdateWorkerUI(workerText, "Workers", $"{rm.workerManager.totalWorkers} / {rm.buildingManager.GetMaxWorkers("House")}");
        UpdateWorkerUI(idleWorkerText, "Idle Workers", idleWorkers);
        UpdateWorkerUI(bakerText, "Bakers", $"{rm.workerManager.bakers} / {rm.buildingManager.GetMaxWorkers("Bakery")}");
        UpdateWorkerUI(goldMinerText, "Gold Miners", $"{rm.workerManager.goldMiners} / {rm.buildingManager.GetMaxWorkers("Gold Mine")}");
        UpdateWorkerUI(farmerText, "Farmers", $"{rm.workerManager.farmers} / {rm.buildingManager.GetMaxWorkers("Farm")}");
        UpdateWorkerUI(stoneMinerText, "Stone Miners", $"{rm.workerManager.stoneMiners} / {rm.buildingManager.GetMaxWorkers("Quarry")}");
        UpdateWorkerUI(woodCutterText, "Wood Cutters", $"{rm.workerManager.woodCutters} / {rm.buildingManager.GetMaxWorkers("Forestry")}");

        // Buildings
        UpdateBuildingUI(rm.buildingManager);
    }

    public void UpdateBuildingUI(BuildingManager bm)
    {
        bakeryText.text = $"Bakery: {bm.GetOwned("Bakery")}";
        farmText.text = $"Farm: {bm.GetOwned("Farm")}";
        forestryText.text = $"Forestry: {bm.GetOwned("Forestry")}";
        goldMineText.text = $"Gold Mine: {bm.GetOwned("Gold Mine")}";
        houseText.text = $"House: {bm.GetOwned("House")}";
        quarryText.text = $"Quarry: {bm.GetOwned("Quarry")}";
    }
}