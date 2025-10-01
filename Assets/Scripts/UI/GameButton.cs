using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameButton : MonoBehaviour
{
    public enum ButtonType { Build, BuyWorker, AssignWorker, UnassignWorker }
    public ButtonType buttonType;
    public string targetName;  // Building or worker type
    public GameManager gameManager;
    public Button button;

    void Start()
    {
        button.onClick.AddListener(OnClick);
    }

    void Update()
    {
        if (gameManager == null) return;

        switch (buttonType)
        {
            case ButtonType.Build:
                var building = gameManager.buildingManager.buildings.Find(b => b.name == targetName);
                button.interactable = building != null &&
                    gameManager.resourceManager.gold >= building.GetCurrentGoldCost() &&
                    gameManager.resourceManager.stone >= building.GetCurrentStoneCost();
                break;
            case ButtonType.BuyWorker:
                int cost = gameManager.GetWorkerCost();
                int maxWorkers = gameManager.buildingManager.GetMaxWorkers("House");
                button.interactable = gameManager.resourceManager.gold >= cost && gameManager.workerManager.totalWorkers < maxWorkers;
                break;
            case ButtonType.AssignWorker:
                int idleWorkers = gameManager.workerManager.totalWorkers - gameManager.workerManager.GetAssignedWorkers();
                int maxRole = gameManager.buildingManager.GetMaxWorkers(GetBuildingForWorker(targetName));
                int assigned = gameManager.workerManager.GetAssignedCount(targetName);
                button.interactable = idleWorkers > 0 && assigned < maxRole;
                break;
            case ButtonType.UnassignWorker:
                int assignedCount = gameManager.workerManager.GetAssignedCount(targetName);
                button.interactable = assignedCount > 0;
                break;
        }
    }

    void OnClick()
    {
        switch (buttonType)
        {
            case ButtonType.Build:
                gameManager.BuildBuilding(targetName);
                break;
            case ButtonType.BuyWorker:
                gameManager.BuyWorker();
                break;
            case ButtonType.AssignWorker:
                gameManager.AssignWorker(targetName);
                break;
            case ButtonType.UnassignWorker:
                gameManager.UnassignWorker(targetName);
                break;
        }
    }

    string GetBuildingForWorker(string type)
    {
        switch (type)
        {
            case "Farmer": return "Farm";
            case "Baker": return "Bakery";
            case "GoldMiner": return "Gold Mine";
            case "StoneMiner": return "Quarry";
            case "WoodCutter": return "Forestry";
            default: return "";
        }
    }
}