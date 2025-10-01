using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

[Serializable]
public class Upgrade
{
    public string id;
    public string name;
    public string description;
    public int baseCostGold;
    public int baseCostStone;
    public UpgradeTarget target;
    public float multiplier;
    public int timesPurchased;

    public Upgrade(string id, string name, string description, int baseCostGold, int baseCostStone, UpgradeTarget target, float multiplier)
    {
        this.id = id;
        this.name = name;
        this.description = description;
        this.baseCostGold = baseCostGold;
        this.baseCostStone = baseCostStone;
        this.target = target;
        this.multiplier = multiplier;
        this.timesPurchased = 0;
    }

    public int GetCurrentGoldCost()
    {
        return baseCostGold + (timesPurchased * baseCostGold / 2);
    }

    public int GetCurrentStoneCost()
    {
        return baseCostStone + (timesPurchased * baseCostStone / 2);
    }
}

public enum UpgradeTarget
{
    Farmer, Baker, GoldMiner, StoneMiner, WoodCutter
}

public class UpgradeManager : MonoBehaviour
{
    public GameManager gameManager;
    public List<Upgrade> upgrades = new List<Upgrade>();

    public float farmerMultiplier = 1f;
    public float bakerMultiplier = 1f;
    public float goldMinerMultiplier = 1f;
    public float stoneMinerMultiplier = 1f;
    public float woodCutterMultiplier = 1f;

    void Awake()
    {
        upgrades = new List<Upgrade>
        {
            new Upgrade("upgrade_farmer_1", "Efficient Farming", "Farmers produce 20% more grain.", 100, 50, UpgradeTarget.Farmer, 1.2f),
            new Upgrade("upgrade_baker_1", "Better Baking", "Bakers produce 20% more bread.", 150, 75, UpgradeTarget.Baker, 1.2f),
            new Upgrade("upgrade_goldminer_1", "Advanced Tools", "Gold Miners produce 20% more gold.", 200, 100, UpgradeTarget.GoldMiner, 1.2f),
            new Upgrade("upgrade_stoneminer_1", "Improved Techniques", "Stone Miners produce 20% more stone.", 200, 100, UpgradeTarget.StoneMiner, 1.2f),
            new Upgrade("upgrade_woodcutter_1", "Sharp Axes", "Wood Cutters produce 20% more wood.", 200, 100, UpgradeTarget.WoodCutter, 1.2f)
        };
    }

    public Upgrade GetUpgrade(string id) => upgrades.Find(u => u.id == id);

    public bool CanPurchase(Upgrade u)
    {
        if (u == null) return false;
        return gameManager.resourceManager.gold >= u.GetCurrentGoldCost() && gameManager.resourceManager.stone >= u.GetCurrentStoneCost();
    }

    public bool Purchase(string id)
    {
        var u = GetUpgrade(id);
        if (!CanPurchase(u)) return false;

        gameManager.resourceManager.SpendGold(u.GetCurrentGoldCost());
        gameManager.resourceManager.SpendStone(u.GetCurrentStoneCost());
        u.timesPurchased++;
        RecalculateMultipliers();
        gameManager.uiManager?.UpdateUI(gameManager.resourceManager);
        return true;
    }

    void RecalculateMultipliers()
    {
        farmerMultiplier = bakerMultiplier = goldMinerMultiplier = stoneMinerMultiplier = woodCutterMultiplier = 1f;

        foreach (var u in upgrades)
        {
            if (u.timesPurchased > 0)
            {
                float totalMultiplier = Mathf.Pow(u.multiplier, u.timesPurchased);
                switch (u.target)
                {
                    case UpgradeTarget.Farmer: farmerMultiplier *= totalMultiplier; break;
                    case UpgradeTarget.Baker: bakerMultiplier *= totalMultiplier; break;
                    case UpgradeTarget.GoldMiner: goldMinerMultiplier *= totalMultiplier; break;
                    case UpgradeTarget.StoneMiner: stoneMinerMultiplier *= totalMultiplier; break;
                    case UpgradeTarget.WoodCutter: woodCutterMultiplier *= totalMultiplier; break;
                }
            }
        }
    }
}