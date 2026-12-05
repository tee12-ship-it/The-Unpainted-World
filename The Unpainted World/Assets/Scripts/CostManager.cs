using UnityEngine;

public enum RestorationCostType
{
    LoseDoubleJump,
    LosePigment,
    LosePlatform
}

public sealed class CostManager : MonoBehaviour
{
    public static CostManager Instance { get; private set; }

    [SerializeField] private PlayerController player;
    public int Restorations { get; private set; }
    public bool DoubleJumpLost { get; private set; }

    public void Configure(PlayerController playerController)
    {
        player = playerController;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        GameRunState.EnsureStarted();
        Restorations = GameRunState.RestorationCount;
        DoubleJumpLost = GameRunState.DoubleJumpLost;
    }

    public void ApplyFirstRestorationCost()
    {
        ApplyCost(RestorationCostType.LoseDoubleJump, Pigment.Crimson);
    }

    public bool ApplyCost(RestorationCostType costType, Pigment pigment, GameObject platformToLose = null)
    {
        if (costType == RestorationCostType.LoseDoubleJump)
        {
            if (!GameRunState.TryLoseDoubleJump()) return false;
            DoubleJumpLost = true;
            if (player != null) player.LoseDoubleJump();
        }
        else if (costType == RestorationCostType.LosePigment)
        {
            if (!GameRunState.TryLosePigment(pigment)) return false;
        }
        else
        {
            if (platformToLose == null || !platformToLose.activeSelf) return false;
            if (!GameRunState.TryLosePlatform()) return false;
            platformToLose.SetActive(false);
        }

        GameRunState.RecordRestoration();
        Restorations = GameRunState.RestorationCount;
        return true;
    }
}
