using UnityEngine;

public class AutomationManager : MonoBehaviour
{
    public GameManager gameManager;
    public bool automationEnabled = false;

    private float automationTimer = 0f;
    public float automationInterval = 2f; // Check every 2 seconds

    void Update()
    {
        if (!automationEnabled || gameManager == null) return;

        automationTimer += Time.deltaTime;

        if (automationTimer >= automationInterval)
        {
            automationTimer = 0f;
            RunAutomation();
        }
    }

    void RunAutomation()
    {
        var rates = gameManager.resourceManager.CalculateRates();
        
        // Step 1: Assign any idle workers
        AssignIdleWorkers(rates);
        
        // Step 2: Buy affordable upgrades
        if (TryBuyUpgrades()) return;
        
        // Step 3: Fix the lowest income
        if (FixLowestIncome(rates)) return;
        
        // Step 4: Expand if buildings are full
        if (IsCapacityFull())
        {
            ExpandCapacity(rates);
            return;
        }
        
        // Step 5: Buy workers for growth
        if (!gameManager.workerManager.HasIdleWorkers())
        {
            TryBuyWorker();
        }
    }

    void AssignIdleWorkers(ResourceManager.ResourceRate rates)
    {
        while (gameManager.workerManager.HasIdleWorkers())
        {
            string job = DecideNextJob(rates);
            if (job == null) break;
            
            gameManager.AssignWorker(job);
            rates = gameManager.resourceManager.CalculateRates();
        }
    }

    string DecideNextJob(ResourceManager.ResourceRate rates)
    {
        // Find the lowest income and assign worker to raise it
        string lowestJob = GetLowestIncomeJob(rates);
        if (lowestJob != null && gameManager.workerManager.CanAssignWorker(lowestJob))
            return lowestJob;

        // Fill any remaining capacity
        if (gameManager.workerManager.CanAssignWorker("GoldMiner")) return "GoldMiner";
        if (gameManager.workerManager.CanAssignWorker("StoneMiner")) return "StoneMiner";
        if (gameManager.workerManager.CanAssignWorker("WoodCutter")) return "WoodCutter";
        if (gameManager.workerManager.CanAssignWorker("Farmer")) return "Farmer";
        if (gameManager.workerManager.CanAssignWorker("Baker")) return "Baker";

        return null;
    }

    string GetLowestIncomeJob(ResourceManager.ResourceRate rates)
    {
        // Find which resource has the lowest income
        float minIncome = Mathf.Min(rates.goldPerSec, rates.breadPerSec, rates.grainPerSec, rates.stonePerSec, rates.woodPerSec);
        
        // If all resources are positive, prioritize gold
        if (minIncome > 0)
        {
            return "GoldMiner";
        }
        
        // Otherwise fix the lowest income
        if (rates.goldPerSec == minIncome) return "GoldMiner";
        if (rates.breadPerSec == minIncome) return "Baker";
        if (rates.grainPerSec == minIncome) return "Farmer";
        if (rates.stonePerSec == minIncome) return "StoneMiner";
        if (rates.woodPerSec == minIncome) return "WoodCutter";
        
        return "GoldMiner"; // Fallback
    }

    bool FixLowestIncome(ResourceManager.ResourceRate rates)
    {
        // Find the lowest income resource
        string lowestJob = GetLowestIncomeJob(rates);
        string buildingName = GetBuildingForJob(lowestJob);
        
        // Check capacity for that job type
        int assigned = gameManager.workerManager.GetAssignedCount(lowestJob);
        int capacity = gameManager.buildingManager.GetMaxWorkers(buildingName);
        
        // If no buildings exist OR buildings are full, build more
        if (capacity == 0 || assigned >= capacity)
        {
            TryBuild(buildingName);
            return true;
        }
        
        // Have capacity, try to buy a worker (this will build house if needed)
        TryBuyWorker();
        return true;
    }

    string GetBuildingForJob(string jobType)
    {
        return jobType switch
        {
            "GoldMiner" => "Gold Mine",
            "StoneMiner" => "Quarry",
            "WoodCutter" => "Forestry",
            "Farmer" => "Farm",
            "Baker" => "Bakery",
            _ => "Gold Mine"
        };
    }

    bool TryBuild(string buildingType)
    {
        var building = gameManager.buildingManager.GetBuilding(buildingType);
        if (building != null && gameManager.buildingManager.CanBuild(building, gameManager.resourceManager.gold, gameManager.resourceManager.stone))
        {
            gameManager.BuildBuilding(buildingType);
            return true;
        }
        return false;
    }

    void ExpandCapacity(ResourceManager.ResourceRate rates)
    {
        // Build cheapest affordable building
        string[] buildingTypes = { "Farm", "Bakery", "Gold Mine", "Quarry", "Forestry", "House" };

        foreach (string buildingType in buildingTypes)
        {
            if (TryBuild(buildingType)) return;
        }
    }

    void TryBuyWorker()
    {
        // Check if we need housing first
        if (gameManager.workerManager.totalWorkers >= gameManager.buildingManager.GetMaxWorkers("House"))
        {
            TryBuild("House");
            return;
        }

        int workerCost = gameManager.GetWorkerCost();
        if (gameManager.resourceManager.gold >= workerCost)
        {
            gameManager.BuyWorker();
        }
    }

    bool TryBuyUpgrades()
    {
        // Try to buy any affordable upgrade
        foreach (var upgrade in gameManager.upgradeManager.upgrades)
        {
            if (gameManager.upgradeManager.CanPurchase(upgrade))
            {
                gameManager.upgradeManager.Purchase(upgrade.id);
                return true; // Bought one upgrade, check again next cycle
            }
        }
        
        return false; // No affordable upgrades
    }

    bool IsCapacityFull()
    {
        int totalAssigned = gameManager.workerManager.GetAssignedWorkers();
        int totalCapacity = gameManager.buildingManager.GetMaxWorkers("Farm") +
                           gameManager.buildingManager.GetMaxWorkers("Bakery") +
                           gameManager.buildingManager.GetMaxWorkers("Gold Mine") +
                           gameManager.buildingManager.GetMaxWorkers("Quarry") +
                           gameManager.buildingManager.GetMaxWorkers("Forestry");

        return totalCapacity > 0 && totalAssigned >= totalCapacity;
    }

    public void ToggleAutomation()
    {
        automationEnabled = !automationEnabled;
    }
}
