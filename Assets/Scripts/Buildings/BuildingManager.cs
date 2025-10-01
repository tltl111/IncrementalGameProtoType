using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Building
{
    public string name;
    public int costGold;
    public int costStone;
    public int maxWorkers;
    public int amountOwned;

    public Building(string name, int costGold, int costStone, int maxWorkers)
    {
        this.name = name;
        this.costGold = costGold;
        this.costStone = costStone;
        this.maxWorkers = maxWorkers;
        this.amountOwned = 0;
    }

    // Calculate current cost based on how many buildings we own
    public int GetCurrentGoldCost()
    {
        return costGold + (amountOwned * 5); // Each building increases cost by 5 gold
    }

    public int GetCurrentStoneCost()
    {
        return costStone + (amountOwned * 2); // Each building increases cost by 2 stone
    }
}

public class BuildingManager : MonoBehaviour
{
    public List<Building> buildings;

    void Start()
    {
        buildings = new List<Building>
        {
            new("Bakery", 10, 5, 5),
            new("Farm", 10, 5, 5),
            new("Forestry", 10, 5, 5),
            new("Gold Mine", 15, 10, 3),
            new("House", 10, 5, 5),
            new("Quarry", 20, 0, 4)
        };
    }

    public bool CanBuild(Building building, int gold, int stone)
    {
        return gold >= building.GetCurrentGoldCost() && stone >= building.GetCurrentStoneCost();
    }

    public bool Build(Building building, ref int gold, ref int stone)
    {
        if (CanBuild(building, gold, stone))
        {
            gold -= building.GetCurrentGoldCost();
            stone -= building.GetCurrentStoneCost();
            building.amountOwned++;
            return true;
        }
        return false;
    }

    public Building GetBuilding(string name)
    {
        return buildings.Find(b => b.name == name);
    }

    public int GetMaxWorkers(string buildingName)
    {
        var building = GetBuilding(buildingName);
        return building != null ? building.amountOwned * building.maxWorkers : 0;
    }

    public int GetOwned(string buildingName)
    {
        var building = buildings.Find(b => b.name == buildingName);
        return building != null ? building.amountOwned : 0;
    }
}