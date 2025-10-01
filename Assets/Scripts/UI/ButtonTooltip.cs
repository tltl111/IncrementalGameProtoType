using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

public class ButtonTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject tooltipPanel;
    public TMP_Text tooltipText;
    public GameButton gameButton;
    public UpgradeButton upgradeButton;
    
    private bool isHovering = false;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (tooltipPanel == null || tooltipText == null)
            return;

        string tooltipContent = "";

        // Handle GameButton tooltips
        if (gameButton != null && gameButton.gameManager != null)
        {
            if (gameButton.buttonType == GameButton.ButtonType.BuyWorker)
            {
                int cost = gameButton.gameManager.GetWorkerCost();
                tooltipContent = $"Cost: {cost} Gold";
            }
            else if (gameButton.buttonType == GameButton.ButtonType.Build)
            {
                var building = gameButton.gameManager.buildingManager.buildings.Find(b => b.name == gameButton.targetName);
                if (building != null)
                {
                    tooltipContent = $"Cost: {building.GetCurrentGoldCost()} Gold, {building.GetCurrentStoneCost()} Stone";
                }
            }
            else if (gameButton.buttonType == GameButton.ButtonType.AssignWorker)
            {
                tooltipContent = $"Assign {gameButton.targetName} (Free)";
            }
            else if (gameButton.buttonType == GameButton.ButtonType.UnassignWorker)
            {
                tooltipContent = $"Unassign {gameButton.targetName} (Free)";
            }
        }
        
        // Handle UpgradeButton tooltips
        if (upgradeButton != null && upgradeButton.upgradeManager != null)
        {
            var upgrade = upgradeButton.upgradeManager.GetUpgrade(upgradeButton.upgradeId);
            if (upgrade != null)
            {
                tooltipContent = $"Cost: {upgrade.GetCurrentGoldCost()} Gold, {upgrade.GetCurrentStoneCost()} Stone";
            }
        }

        if (!string.IsNullOrEmpty(tooltipContent))
        {
            tooltipText.text = tooltipContent;
            
            // Position tooltip once when showing
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 tooltipPos = new Vector3(mousePos.x + 15, mousePos.y - 30, 0);
            tooltipPanel.transform.position = tooltipPos;
            
            tooltipPanel.SetActive(true);
            isHovering = true;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
        isHovering = false;
    }

    void Start()
    {
        // Ensure tooltip starts hidden
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    void Update()
    {
        // Remove the constant position updating - position is set once in OnPointerEnter
    }
}
