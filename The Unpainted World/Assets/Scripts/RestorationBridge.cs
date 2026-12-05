using UnityEngine;

public sealed class RestorationBridge : MonoBehaviour
{
    [SerializeField] private PaintableObject objective;
    [SerializeField] private GameObject steppingStones;
    [SerializeField] private PrototypeHUD hud;
    [SerializeField] private string unlockMessage = "THE FLOWER RESTORED  |  A stepping-stone path has appeared.";
    private bool subscribed;

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        if (subscribed && objective != null) objective.Restored -= OpenBridge;
        subscribed = false;
    }

    public void Configure(PaintableObject target, GameObject stones, PrototypeHUD gameHud, string message = "THE FLOWER RESTORED  |  A stepping-stone path has appeared.")
    {
        objective = target;
        steppingStones = stones;
        hud = gameHud;
        unlockMessage = message;
        Subscribe();
    }

    private void Subscribe()
    {
        if (subscribed || objective == null) return;
        objective.Restored += OpenBridge;
        subscribed = true;
    }

    private void Start()
    {
        if (objective != null && objective.IsPainted) OpenBridge();
    }

    private void OpenBridge()
    {
        if (steppingStones != null) steppingStones.SetActive(true);
        if (hud != null) hud.ShowStatus(unlockMessage);
    }
}
