using UnityEngine;

public sealed class PrototypeHUD : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private string stageTitle = "FIRST RESTORATION";
    private string statusMessage;

    public void SetStageTitle(string title)
    {
        stageTitle = title;
    }

    public void ShowStatus(string message)
    {
        statusMessage = message;
    }

    private void OnGUI()
    {
        Color previousColor = GUI.color;
        GUI.color = new Color(0.11f, 0.14f, 0.18f, 0.8f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, 153), Texture2D.whiteTexture);
        GUI.color = previousColor;
        GUIStyle label = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20,
            normal = { textColor = Color.white }
        };
        GUIStyle panel = new GUIStyle(GUI.skin.box)
        {
            fontSize = 19,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            normal = { textColor = Color.white }
        };

        GUI.Label(new Rect(22, 18, 780, 34), "THE UNPAINTED WORLD  |  " + stageTitle, label);
        GUI.Label(new Rect(22, 52, 1120, 30), "Move: A/D or arrows     Sprint: Shift     Jump: Space     Restore: E     Cancel: Q", label);

        CostManager costs = CostManager.Instance;
        string jumpStatus = player != null && player.HasDoubleJump ? "DOUBLE JUMP: AVAILABLE" : "DOUBLE JUMP: SACRIFICED";
        GUI.Label(new Rect(22, 88, 460, 30), jumpStatus + "     Restorations: " + (costs != null ? costs.Restorations : 0), label);
        PigmentPalette palette = PigmentPalette.Instance;
        if (palette != null)
            GUI.Label(new Rect(22, 118, 1000, 30), palette.GetPaletteLabel(), label);

        PaintableObject nearby = player != null ? player.NearbyObject : null;
        if (nearby != null)
        {
            string requirement = "Requires " + nearby.RequiredPigment.ToString().ToUpperInvariant() + " pigment.";
            string cost = nearby.CostType == RestorationCostType.LoseDoubleJump
                ? "Cost: permanently lose DOUBLE JUMP."
                : nearby.CostType == RestorationCostType.LosePigment
                    ? "Cost: permanently lose " + nearby.RequiredPigment.ToString().ToUpperInvariant() + " pigment."
                    : "Cost: the highlighted platform will permanently disappear.";
            string message = nearby.IsPreviewing
                ? "RESTORATION PREVIEW\n" + requirement + "  " + cost + "\nSelect its color with 1/2/3, then E to commit or Q to cancel."
                : "A lost garden object waits.\nE: preview what this restoration will cost";
            GUI.Box(new Rect(Screen.width * 0.5f - 300, 156, 600, 132), message, panel);
        }

        if (!string.IsNullOrEmpty(statusMessage))
            GUI.Box(new Rect(Screen.width * 0.5f - 260, Screen.height - 112, 520, 72), statusMessage, panel);
    }
}
