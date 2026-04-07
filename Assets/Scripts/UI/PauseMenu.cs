using UnityEngine;

[DefaultExecutionOrder(-100)] // Tento script sa inicializuje skôr než väčšina ostatných
public class PauseMenu : MonoBehaviour
{
    // Singleton inštancia pre globálny prístup
    public static PauseMenu Instance { get; private set; }

    [Header("UI referencie")]
    [SerializeField] private GameObject pauseMenuPanel;

    // Statické stavy, aby ich vedeli čítať aj iné scripty
    public static bool IsPaused { get; private set; } = false;
    public static bool IsPhoneOpen { get; private set; } = false;

    void Awake()
    {
        // Nastavíme singleton inštanciu hneď v Awake
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("PauseMenu Instance set: " + gameObject.name);
        }
        else
        {
            // Ak už existuje iná inštancia, túto zničíme
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Na začiatku hry nastavíme normálny čas a všetko zavrieme
        Time.timeScale = 1f;
        IsPaused = false;
        IsPhoneOpen = false;
        pauseMenuPanel.SetActive(false);

        // Obnovíme kurzor podľa aktuálneho stavu
        RefreshCursor();
    }

    void Update()
    {
        // Escape rieši telefón aj pause menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPhoneOpen)
                ClosePhone();
            else if (IsPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // ── Pause ──
    public void ResumeGame()
    {
        // Zavrieme pause menu
        pauseMenuPanel.SetActive(false);

        // Obnovíme čas hry
        Time.timeScale = 1f;
        IsPaused = false;

        // Obnovíme kurzor
        RefreshCursor();
    }

    private void PauseGame()
    {
        // Otvoríme pause menu
        pauseMenuPanel.SetActive(true);

        // Zastavíme čas v hre
        Time.timeScale = 0f;
        IsPaused = true;

        // Obnovíme kurzor
        RefreshCursor();
    }

    // ── Telefón popup ──
    public void OpenPhone()
    {
        // Označíme, že telefón je otvorený
        IsPhoneOpen = true;
        RefreshCursor();
        Debug.Log("OpenPhone called — cursor should be free now");
    }

    public void ClosePhone()
    {
        // Označíme, že telefón už nie je otvorený
        IsPhoneOpen = false;
        RefreshCursor();
    }

    // ── Exit ──
    public void ExitGame()
    {
        // Pred ukončením hry radšej vrátime timeScale na normál
        Time.timeScale = 1f;

#if UNITY_EDITOR
        // V editore ukončíme Play mode
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // V builde ukončíme aplikáciu
        Application.Quit();
#endif
    }

    // ── Kurzor — odomkne sa, ak je otvorený akýkoľvek panel ──
    private void RefreshCursor()
    {
        // Ak je otvorené pause menu alebo telefón, kurzor má byť voľný
        bool anyPanelOpen = IsPaused || IsPhoneOpen;

        Cursor.lockState = anyPanelOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = anyPanelOpen;

        Debug.Log($"RefreshCursor → anyPanelOpen={anyPanelOpen}, lockState={Cursor.lockState}");
    }
}