using UnityEngine;
using System.Collections.Generic;

public class WorkerManager : MonoBehaviour
{
    public ResourceManager resourceManager;
    public BuildingManager buildingManager;

    // Total workers
    public int totalWorkers = 0;

    // Assigned workers
    public int bakers = 0;
    public int farmers = 0;
    public int goldMiners = 0;
    public int stoneMiners = 0;
    public int woodCutters = 0;

    public int GetAssignedWorkers()
    {
        return bakers + farmers + goldMiners + stoneMiners + woodCutters;
    }

    public int GetAssignedCount(string type)
    {
        return type switch
        {
            "Baker" => bakers,
            "Farmer" => farmers,
            "GoldMiner" => goldMiners,
            "StoneMiner" => stoneMiners,
            "WoodCutter" => woodCutters,
            _ => 0,
        };
    }

    public bool BuyWorker(ref int gold, int cost)
    {
        if (gold >= cost)
        {
            gold -= cost;
            totalWorkers++;
            return true;
        }
        return false;
    }

    public void AssignWorker(string type)
    {
        int maxAssignable = 0;

        switch (type)
        {
            case "Baker":
                maxAssignable = buildingManager.GetMaxWorkers("Bakery");
                if (bakers < maxAssignable && totalWorkers > GetAssignedWorkers()) bakers++;
                break;
            case "Farmer":
                maxAssignable = buildingManager.GetMaxWorkers("Farm");
                if (farmers < maxAssignable && totalWorkers > GetAssignedWorkers()) farmers++;
                break;
            case "GoldMiner":
                maxAssignable = buildingManager.GetMaxWorkers("Gold Mine");
                if (goldMiners < maxAssignable && totalWorkers > GetAssignedWorkers()) goldMiners++;
                break;
            case "StoneMiner":
                maxAssignable = buildingManager.GetMaxWorkers("Quarry");
                if (stoneMiners < maxAssignable && totalWorkers > GetAssignedWorkers()) stoneMiners++;
                break;
            case "WoodCutter":
                maxAssignable = buildingManager.GetMaxWorkers("Forestry");
                if (woodCutters < maxAssignable && totalWorkers > GetAssignedWorkers()) woodCutters++;
                break;
        }
    }

    public void UnassignWorker(string type)
    {
        switch (type)
        {
            case "Baker": if (bakers > 0) bakers--; break;
            case "Farmer": if (farmers > 0) farmers--; break;
            case "GoldMiner": if (goldMiners > 0) goldMiners--; break;
            case "StoneMiner": if (stoneMiners > 0) stoneMiners--; break;
            case "WoodCutter": if (woodCutters > 0) woodCutters--; break;
        }
    }

    public int HandleStarvation(int breadAvailable)
    {
        int breadNeeded = totalWorkers;
        int breadEaten = Mathf.Min(breadNeeded, breadAvailable);

        //  Workers starve if not enough bread
        if (breadEaten < breadNeeded)
        {
            int workersLost = breadNeeded - breadEaten;
            workersLost = Mathf.Min(workersLost, totalWorkers);

            totalWorkers -= workersLost;

            //  Remove from assignments
            while (workersLost > 0 && GetAssignedWorkers() > totalWorkers)
            {
                if (bakers > 0) { bakers--; }
                else if (farmers > 0) { farmers--; }
                else if (goldMiners > 0) { goldMiners--; }
                else if (stoneMiners > 0) { stoneMiners--; }
                else if (woodCutters > 0) { woodCutters--; }
                workersLost--;
            }
        }
        return breadEaten;
    }

    public int GetWorkerAssignmentCost(string type)
    {
        int currentWorkers = GetAssignedCount(type);
        // Base cost is 5 gold, increases by 3 gold per worker already assigned
        return 5 + (currentWorkers * 3);
    }

    public bool HasIdleWorkers()
    {
        return totalWorkers > GetAssignedWorkers();
    }

    public bool CanAssignWorker(string jobType)
    {
        if (!HasIdleWorkers()) return false;
        
        int currentAssigned = GetAssignedCount(jobType);
        string buildingName = GetBuildingNameForJob(jobType);
        int maxCapacity = buildingManager.GetMaxWorkers(buildingName);
        
        return currentAssigned < maxCapacity;
    }

    string GetBuildingNameForJob(string jobType)
    {
        return jobType switch
        {
            "Farmer" => "Farm",
            "Baker" => "Bakery", 
            "GoldMiner" => "Gold Mine",
            "StoneMiner" => "Quarry",
            "WoodCutter" => "Forestry",
            _ => ""
        };
    }

    public bool HasAvailableCapacity()
    {
        // Check if any building has open slots for workers
        int totalCapacity = buildingManager.GetMaxWorkers("Farm") +
                           buildingManager.GetMaxWorkers("Bakery") +
                           buildingManager.GetMaxWorkers("Gold Mine") +
                           buildingManager.GetMaxWorkers("Quarry") +
                           buildingManager.GetMaxWorkers("Forestry");
        
        return GetAssignedWorkers() < totalCapacity;
    }
}