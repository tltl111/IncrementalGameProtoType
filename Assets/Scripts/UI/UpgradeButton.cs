using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    public string upgradeId;
    public UpgradeManager upgradeManager;
    public Button button;

    void Start()
    {
        button.onClick.AddListener(OnClick);
    }

    void Update()
    {
        if (upgradeManager == null) return;

        var upgrade = upgradeManager.GetUpgrade(upgradeId);
        if (upgrade != null)
        {
            button.interactable = upgradeManager.CanPurchase(upgrade);
        }
    }

    void OnClick()
    {
        if (upgradeManager != null)
        {
            upgradeManager.Purchase(upgradeId);
        }
    }
 }