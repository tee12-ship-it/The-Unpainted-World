using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public sealed class CorruptionManager : MonoBehaviour
{
    public static CorruptionManager Instance { get; private set; }

    [SerializeField] private PlayerController player;
    [SerializeField] private float secondsUntilLoss = 75f;
    [SerializeField] private float advanceSpeed = 0.5f;
    [SerializeField] private float startX = -14f;

    private float elapsed;
    private bool hasLost;
    private bool hasWon;
    private string lossReason;

    private void Awake()
    {
        Instance = this;
    }

    public void Configure(PlayerController target, float timeLimit, float speed, float initialX)
    {
        player = target;
        secondsUntilLoss = timeLimit;
        advanceSpeed = speed;
        startX = initialX;
        elapsed = 0f;
        hasLost = false;
        hasWon = false;
        transform.position = new Vector3(startX, transform.position.y, transform.position.z);
    }

    private void Start()
    {
        elapsed = 0f;
        transform.position = new Vector3(startX, transform.position.y, transform.position.z);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (hasLost)
        {
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame) RestartRun();
            return;
        }
        if (hasWon) return;

        elapsed += Time.deltaTime;
        transform.position += Vector3.right * (advanceSpeed * Time.deltaTime);

        if (elapsed >= secondsUntilLoss)
        {
            Lose("The ink consumed the canvas.");
            return;
        }

        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
            RestartRun();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasLost && other.GetComponent<PlayerController>() != null)
            Lose("The advancing ink caught the painter.");
    }

    private void Lose(string reason)
    {
        hasLost = true;
        lossReason = reason;
        if (player != null)
        {
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body != null) body.linearVelocity = Vector2.zero;
            player.enabled = false;
        }
        Time.timeScale = 0f;
    }

    private void RestartRun()
    {
        Time.timeScale = 1f;
        GameRunState.ResetRun();
        SceneManager.LoadScene("ForgottenGarden");
    }

    public void WinRun()
    {
        if (hasWon || hasLost) return;
        hasWon = true;
        if (player != null)
        {
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body != null) body.linearVelocity = Vector2.zero;
            player.enabled = false;
        }
        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        if (hasWon)
        {
            if (DrawEndCard("THE WORLD IS RESTORED", "The escape cost was paid.\nEvery win has a cost.", "START A NEW RUN"))
                RestartRun();
            return;
        }

        if (!hasLost)
        {
            int remaining = Mathf.Max(0, Mathf.CeilToInt(secondsUntilLoss - elapsed));
            string timer = string.Format("INK REACHES YOU IN  {0:00}:{1:00}", remaining / 60, remaining % 60);
            GUIStyle timerStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 19,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.93f, 0.76f, 1f) }
            };
            GUI.Box(new Rect(Screen.width - 350, 16, 328, 42), timer, timerStyle);
            return;
        }

        if (DrawEndCard("THE CANVAS IS LOST", lossReason + "\nYour choices stay with this run.", "RESTART RUN  (R)"))
            RestartRun();
    }

    private static bool DrawEndCard(string title, string message, string buttonText)
    {
        Color oldColor = GUI.color;
        Color oldBackground = GUI.backgroundColor;
        GUI.color = new Color(0.025f, 0.035f, 0.055f, 0.78f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        float width = Mathf.Min(680f, Screen.width * 0.84f);
        float height = 290f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.color = new Color(0.13f, 0.105f, 0.17f, 0.98f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = new Color(0.88f, 0.72f, 0.43f, 1f);
        GUI.DrawTexture(new Rect(panel.x, panel.y, panel.width, 5f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(panel.x, panel.yMax - 5f, panel.width, 5f), Texture2D.whiteTexture);

        GUI.color = Color.white;
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 31,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(1f, 0.85f, 0.62f, 1f) }
        };
        GUIStyle messageStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 21,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            normal = { textColor = new Color(0.96f, 0.93f, 0.88f, 1f) }
        };
        GUI.Label(new Rect(panel.x + 28f, panel.y + 28f, panel.width - 56f, 54f), title, titleStyle);
        GUI.Label(new Rect(panel.x + 42f, panel.y + 90f, panel.width - 84f, 90f), message, messageStyle);

        GUI.backgroundColor = new Color(0.9f, 0.72f, 0.43f, 1f);
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 19,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        bool pressed = GUI.Button(new Rect(panel.x + (panel.width - 280f) * 0.5f, panel.y + 210f, 280f, 52f), buttonText, buttonStyle);
        GUI.backgroundColor = oldBackground;
        GUI.color = oldColor;
        return pressed;
    }
}
