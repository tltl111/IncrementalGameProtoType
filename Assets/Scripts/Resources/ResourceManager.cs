using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    // Timers for calculations
    private const float FOOD_TIMER = 5f;

    [Header("Resources")]
    public int bread = 5;
    public int gold = 20;
    public int grain = 0;
    public int stone = 0;
    public int wood = 0;

    [Header("Manager References")]
    public BuildingManager buildingManager;
    public WorkerManager workerManager;
    public UpgradeManager upgradeManager;

    // Resource modification methods
    public void AddBread(int amount) => bread += amount;
    public void AddGold(int amount) => gold += amount;
    public void AddGrain(int amount) => grain += amount;
    public void AddStone(int amount) => stone += amount;
    public void AddWood(int amount) => wood += amount;

    public void ConsumeBread(int amount) => bread = Mathf.Max(0, bread - amount);
    public void SpendGold(int amount) => gold = Mathf.Max(0, gold - amount);
    public void SpendStone(int amount) => stone = Mathf.Max(0, stone - amount);

    // Resource conversion (Grain -> Bread)
    public int ConvertGrainToBread(int maxBreadToProduce)
    {
        int grainUsed = Mathf.Min(maxBreadToProduce, grain);
        grain -= grainUsed;
        bread += grainUsed;
        return grainUsed;
    }

    // Resource checking methods
    public bool CanSpendGold(int amount) => gold >= amount;
    public bool CanAfford(int goldCost, int stoneCost) => gold >= goldCost && stone >= stoneCost;



    public struct ResourceRate
    {
        public float breadPerSec;
        public float goldPerSec;
        public float grainPerSec;
        public float stonePerSec;
        public float woodPerSec;
    }

    public ResourceRate CalculateRates()
    {
        ResourceRate rate = new ResourceRate();

        // Get multipliers from upgrade manager
        float farmerMult = upgradeManager?.farmerMultiplier ?? 1f;
        float bakerMult = upgradeManager?.bakerMultiplier ?? 1f;
        float goldMult = upgradeManager?.goldMinerMultiplier ?? 1f;
        float stoneMult = upgradeManager?.stoneMinerMultiplier ?? 1f;
        float woodMult = upgradeManager?.woodCutterMultiplier ?? 1f;

        int effectiveFarmers = Mathf.Min(workerManager.farmers, buildingManager.GetMaxWorkers("Farm"));
        int effectiveBakers = Mathf.Min(workerManager.bakers, buildingManager.GetMaxWorkers("Bakery"));
        
        // Apply upgrade multipliers to production rates
        float grainProduced = effectiveFarmers * farmerMult;
        float breadFromBaking = Mathf.Min(effectiveBakers * bakerMult, grain + grainProduced);

        rate.breadPerSec = breadFromBaking - (workerManager.totalWorkers / FOOD_TIMER);
        rate.grainPerSec = grainProduced - breadFromBaking;

        // Other resources per second with multipliers
        rate.goldPerSec = Mathf.Min(workerManager.goldMiners, buildingManager.GetMaxWorkers("Gold Mine")) * goldMult;
        rate.stonePerSec = Mathf.Min(workerManager.stoneMiners, buildingManager.GetMaxWorkers("Quarry")) * stoneMult;
        rate.woodPerSec = Mathf.Min(workerManager.woodCutters, buildingManager.GetMaxWorkers("Forestry")) * woodMult;

        return rate;
    }

    public bool CanAfford(string buildingName)
    {
        var building = buildingManager.buildings.Find(b => b.name == buildingName);
        if (building == null) return false;
        return gold >= building.costGold && stone >= building.costStone;
    }

    public bool Build(string buildingName)
    {
        var building = buildingManager.buildings.Find(b => b.name == buildingName);
        if (building != null)
        {
            return buildingManager.Build(building, ref gold, ref stone);
        }
        return false;
    }

    public string GetLowestProductionResourceType()
    {
        var rates = CalculateRates();
        float minRate = Mathf.Min(rates.goldPerSec, rates.stonePerSec, rates.woodPerSec);
        
        if (rates.goldPerSec == minRate) return "gold";
        if (rates.stonePerSec == minRate) return "stone";
        if (rates.woodPerSec == minRate) return "wood";
        
        return "gold"; // fallback
    }


}
