using UnityEngine;
using System;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public sealed class PaintableObject : MonoBehaviour
{
    [SerializeField] private Color restoredColor = new Color(0.24f, 0.78f, 0.42f);
    [SerializeField] private Sprite restoredSprite;
    [SerializeField] private Pigment requiredPigment = Pigment.Crimson;
    [SerializeField] private RestorationCostType costType = RestorationCostType.LoseDoubleJump;
    [SerializeField] private GameObject platformToLose;
    [SerializeField] private PaintableObject prerequisite;
    [SerializeField] private bool isFinalEscape;
    private SpriteRenderer spriteRenderer;

    public bool IsPainted { get; private set; }
    public bool IsPreviewing { get; private set; }
    public event Action Restored;
    public Pigment RequiredPigment => requiredPigment;
    public RestorationCostType CostType => costType;
    public bool IsFinalEscape => isFinalEscape;
    public PaintableObject Prerequisite => prerequisite;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Interact()
    {
        if (IsPainted) return;

        if (prerequisite != null && !prerequisite.IsPainted)
        {
            PrototypeHUD prerequisiteHud = FindFirstObjectByType<PrototypeHUD>();
            if (prerequisiteHud != null) prerequisiteHud.ShowStatus("RESTORE " + prerequisite.name + " BEFORE THIS OBJECT.");
            return;
        }

        if (!IsPreviewing)
        {
            IsPreviewing = true;
            return;
        }

        PigmentPalette palette = PigmentPalette.Instance;
        if (palette == null || !palette.CanPaint(requiredPigment))
        {
            PrototypeHUD hud = FindFirstObjectByType<PrototypeHUD>();
            if (hud != null) hud.ShowStatus("SELECT " + requiredPigment.ToString().ToUpperInvariant() + " WITH 1, 2, OR 3 BEFORE RESTORING.");
            return;
        }

        CostManager costs = CostManager.Instance;
        if (costs == null || !costs.ApplyCost(costType, requiredPigment, platformToLose))
        {
            PrototypeHUD hud = FindFirstObjectByType<PrototypeHUD>();
            if (hud != null) hud.ShowStatus("THIS RESTORATION COST HAS ALREADY BEEN PAID.");
            return;
        }

        IsPreviewing = false;
        IsPainted = true;
        if (restoredSprite != null)
        {
            spriteRenderer.sprite = restoredSprite;
            spriteRenderer.color = Color.white;
        }
        else
        {
            spriteRenderer.color = restoredColor;
        }
        Restored?.Invoke();
        if (isFinalEscape)
        {
            GameRunState.MarkWon();
            CorruptionManager.Instance?.WinRun();
            PrototypeHUD hud = FindFirstObjectByType<PrototypeHUD>();
            if (hud != null) hud.ShowStatus("EVERY WIN HAS A COST  |  The final escape cost was paid.");
        }
    }

    public void Configure(Pigment pigment, RestorationCostType restorationCost, Color paintColor, GameObject platformCostTarget = null, PaintableObject requires = null, bool finalEscape = false)
    {
        requiredPigment = pigment;
        costType = restorationCost;
        restoredColor = paintColor;
        platformToLose = platformCostTarget;
        prerequisite = requires;
        isFinalEscape = finalEscape;
    }

    public void CancelPreview()
    {
        IsPreviewing = false;
    }
}
