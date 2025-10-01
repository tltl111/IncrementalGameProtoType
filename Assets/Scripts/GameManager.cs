using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Timers
    private const float RESOURCE_TIMER = 1f;
    private const float FOOD_TIMER = 5f;

    [Header("Manager References")]
    public ResourceManager resourceManager;
    public BuildingManager buildingManager;
    public WorkerManager workerManager;
    public UIManager uiManager;
    public UpgradeManager upgradeManager;

    void Start()
    {
        // Start game loops
        InvokeRepeating("ProduceResources", RESOURCE_TIMER, RESOURCE_TIMER);
        InvokeRepeating("ConsumeFood", FOOD_TIMER, FOOD_TIMER);
        
        // Initialize UI
        uiManager.UpdateUI(resourceManager);
    }

    void ProduceResources()
    {
        // Get multipliers from upgrade manager
        float farmerMult = upgradeManager?.farmerMultiplier ?? 1f;
        float bakerMult = upgradeManager?.bakerMultiplier ?? 1f;
        float goldMult = upgradeManager?.goldMinerMultiplier ?? 1f;
        float stoneMult = upgradeManager?.stoneMinerMultiplier ?? 1f;
        float woodMult = upgradeManager?.woodCutterMultiplier ?? 1f;

        // Calculate production with building capacity limits
        int effectiveFarmers = Mathf.Min(workerManager.farmers, buildingManager.GetMaxWorkers("Farm"));
        resourceManager.AddGrain(Mathf.FloorToInt(effectiveFarmers * farmerMult));

        int effectiveBakers = Mathf.Min(workerManager.bakers, buildingManager.GetMaxWorkers("Bakery"));
        int bakerOutput = Mathf.RoundToInt(effectiveBakers * bakerMult);
        int grainUsed = resourceManager.ConvertGrainToBread(bakerOutput);

        int effectiveGoldMiners = Mathf.Min(workerManager.goldMiners, buildingManager.GetMaxWorkers("Gold Mine"));
        resourceManager.AddGold(Mathf.RoundToInt(effectiveGoldMiners * goldMult));

        int effectiveStoneMiners = Mathf.Min(workerManager.stoneMiners, buildingManager.GetMaxWorkers("Quarry"));
        resourceManager.AddStone(Mathf.RoundToInt(effectiveStoneMiners * stoneMult));

        int effectiveWoodCutters = Mathf.Min(workerManager.woodCutters, buildingManager.GetMaxWorkers("Forestry"));
        resourceManager.AddWood(Mathf.RoundToInt(effectiveWoodCutters * woodMult));

        uiManager.UpdateUI(resourceManager);
    }

    void ConsumeFood()
    {
        if (workerManager.totalWorkers > 0)
        {
            int breadEaten = workerManager.HandleStarvation(resourceManager.bread);
            resourceManager.ConsumeBread(breadEaten);
        }

        uiManager.UpdateUI(resourceManager);
    }

    // Player Actions
    public void BuyWorker()
    {
        int cost = GetWorkerCost();
        int maxWorkers = buildingManager.GetMaxWorkers("House");
        
        if (workerManager.totalWorkers < maxWorkers && resourceManager.CanSpendGold(cost))
        {
            if (workerManager.BuyWorker(ref resourceManager.gold, cost))
            {
                uiManager.UpdateUI(resourceManager);
            }
        }
    }

    public int GetWorkerCost()
    {
        return 10 + (workerManager.totalWorkers * 5);
    }

    public void AssignWorker(string type)
    {
        workerManager.AssignWorker(type);
        uiManager.UpdateUI(resourceManager);
    }

    public void UnassignWorker(string type)
    {
        workerManager.UnassignWorker(type);
        uiManager.UpdateUI(resourceManager);
    }

    public void BuildBuilding(string buildingName)
    {
        var building = buildingManager.GetBuilding(buildingName);
        if (building != null && resourceManager.CanAfford(building.GetCurrentGoldCost(), building.GetCurrentStoneCost()))
        {
            if (buildingManager.Build(building, ref resourceManager.gold, ref resourceManager.stone))
            {
                uiManager.UpdateUI(resourceManager);
            }
        }
    }
}