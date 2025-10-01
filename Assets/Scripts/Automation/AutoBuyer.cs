using UnityEngine;

public class AutoBuyer : MonoBehaviour
{
    public GameManager gameManager;
    public bool autoWorkerEnabled = false;

    public float autoBuyTimer = 0f;
    public float autoBuyInterval = 2f;

    void Update()
    {
        if (!autoWorkerEnabled) return;

        autoBuyTimer += Time.deltaTime;

        if (autoBuyTimer >= autoBuyInterval)
        {
            autoBuyTimer = 0f;
            TryAutoBuyWorker();
        }
    }

    void TryAutoBuyWorker()
    {
        if (gameManager == null) return;

        int workerCost = gameManager.GetWorkerCost();

        if (gameManager.resourceManager.gold >= workerCost)
        {
            gameManager.BuyWorker();
        }
    }

    public void ToggleAutoWorker()
    {
        autoWorkerEnabled = !autoWorkerEnabled;
    }
}