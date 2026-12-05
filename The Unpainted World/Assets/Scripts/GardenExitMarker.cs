using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public sealed class GardenExitMarker : MonoBehaviour
{
    [SerializeField] private PaintableObject requiredObjective;
    [SerializeField] private PaintableObject secondObjective;
    [SerializeField] private PrototypeHUD hud;
    [SerializeField] private string nextSceneName;
    private bool transitionStarted;

    public void Configure(PaintableObject objective, PrototypeHUD gameHud, string nextScene = "")
    {
        requiredObjective = objective;
        hud = gameHud;
        nextSceneName = nextScene;
    }

    public void Configure(PaintableObject first, PaintableObject second, PrototypeHUD gameHud, string nextScene = "")
    {
        requiredObjective = first;
        secondObjective = second;
        hud = gameHud;
        nextSceneName = nextScene;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (transitionStarted || other.GetComponent<PlayerController>() == null || hud == null) return;
        if (requiredObjective != null && !requiredObjective.IsPainted || secondObjective != null && !secondObjective.IsPainted)
        {
            string missing = requiredObjective != null && !requiredObjective.IsPainted ? "the lost flower" : "the Azure lantern";
            hud.ShowStatus("THE GARDEN EXIT IS STILL INKED  |  Restore " + missing + " first.");
            return;
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            transitionStarted = true;
            hud.ShowStatus("GARDEN RESTORED  |  Entering the Colourless Village...");
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        hud.ShowStatus("STAGE REACHED  |  The next scene is not connected yet.");
    }
}
