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
        GUIStyle label = new GUIStyle(GUI.skin.label)
        {
            fontSize = 19,
            normal = { textColor = Color.white }
        };

        if (hasWon)
        {
            GUIStyle winPanel = new GUIStyle(GUI.skin.box)
            {
                fontSize = 23,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            GUI.Box(new Rect(Screen.width * 0.5f - 270, Screen.height * 0.5f - 105, 540, 210), "THE UNPAINTED WORLD RESTORED\nTHE ESCAPE COST WAS PAID\nEvery win has a cost.", winPanel);
            if (GUI.Button(new Rect(Screen.width * 0.5f - 115, Screen.height * 0.5f + 48, 230, 44), "NEW RUN"))
                RestartRun();
            return;
        }

        if (!hasLost)
        {
            int remaining = Mathf.Max(0, Mathf.CeilToInt(secondsUntilLoss - elapsed));
            string timer = string.Format("INK REACHES YOU IN  {0:00}:{1:00}", remaining / 60, remaining % 60);
            GUI.Box(new Rect(Screen.width - 350, 16, 328, 42), timer, label);
            return;
        }

        GUIStyle panel = new GUIStyle(GUI.skin.box)
        {
            fontSize = 23,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            normal = { textColor = Color.white }
        };
        Rect overlay = new Rect(Screen.width * 0.5f - 260, Screen.height * 0.5f - 115, 520, 230);
        GUI.Box(overlay, "THE CANVAS IS LOST\n" + lossReason + "\nCosts reset on restart.", panel);
        if (GUI.Button(new Rect(overlay.x + 145, overlay.y + 166, 230, 44), "RESTART  (R)"))
            RestartRun();
    }
}
