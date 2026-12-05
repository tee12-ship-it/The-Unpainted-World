using UnityEngine;
using UnityEngine.InputSystem;

public enum Pigment
{
    Crimson,
    Azure,
    Gold
}

public sealed class PigmentPalette : MonoBehaviour
{
    public static PigmentPalette Instance { get; private set; }

    public Pigment SelectedPigment => GameRunState.SelectedPigment;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        GameRunState.EnsureStarted();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.digit1Key.wasPressedThisFrame) Select(Pigment.Crimson);
        if (keyboard.digit2Key.wasPressedThisFrame) Select(Pigment.Azure);
        if (keyboard.digit3Key.wasPressedThisFrame) Select(Pigment.Gold);
    }

    public void Select(Pigment pigment)
    {
        GameRunState.SelectPigment(pigment);
    }

    public bool IsAvailable(Pigment pigment)
    {
        return GameRunState.IsPigmentAvailable(pigment);
    }

    public bool CanPaint(Pigment pigment) => SelectedPigment == pigment && IsAvailable(pigment);

    public bool Lose(Pigment pigment)
    {
        return GameRunState.TryLosePigment(pigment);
    }

    public string GetPaletteLabel()
    {
        return "PALETTE  [1] " + Label(Pigment.Crimson) + "  [2] " + Label(Pigment.Azure) + "  [3] " + Label(Pigment.Gold);
    }

    public string GetSelectedLabel() => SelectedPigment.ToString().ToUpperInvariant();

    private string Label(Pigment pigment)
    {
        string value = IsAvailable(pigment) ? pigment.ToString().ToUpperInvariant() : "LOST";
        return SelectedPigment == pigment ? ">" + value + "<" : value;
    }
}
