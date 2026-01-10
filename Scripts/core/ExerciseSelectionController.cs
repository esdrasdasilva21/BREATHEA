
using System;
using UnityEngine;
using UnityEngine.UI;

public class ExerciseCompletionController : MonoBehaviour
{
    // ==================================================
    // REFERENCES
    // ==================================================

    [Header("References")]
    [SerializeField] private ExerciseManager exerciseManager;
    [SerializeField] private SessionHistoryManager historyManager;
    [SerializeField] private UITransitionController transitionController;

    // ==================================================
    // PANELS
    // ==================================================

    [Header("Panels")]
    [SerializeField] private GameObject completionPanel;
    [SerializeField] private GameObject selectionPanel;

    // ==================================================
    // CANVAS GROUPS
    // ==================================================

    [Header("Canvas Groups")]
    [SerializeField] private CanvasGroup completionCanvasGroup;

    // ==================================================
    // UI COMPONENTS
    // ==================================================

    [Header("UI Components")]
    [SerializeField] private Button backToSelectionButton;
    [SerializeField] private Text exerciseNameText;
    [SerializeField] private Text sessionStatsText;

    // ==================================================
    // SETTINGS
    // ==================================================

    [Header("Settings")]
    [SerializeField] private bool saveSessionHistory = true;

    // ==================================================
    // SESSION DATA
    // ==================================================

    private int completedCycles;

    private float sessionDuration;
    private float sessionStartTime;

    private bool isSessionActive;
    private bool hasCompletedSession;

    // ==================================================
    // INTERNAL STATE
    // ==================================================

    private bool referencesAreValid;

    // ==================================================
    // UNITY LIFECYCLE
    // ==================================================

    private void Awake()
    {
        referencesAreValid = ValidateReferences();
    }

    private void OnEnable()
    {
        if (!referencesAreValid)
            return;

        SubscribeToEvents();

        backToSelectionButton.onClick.RemoveListener(
            ReturnToSelection
        );

        backToSelectionButton.onClick.AddListener(
            ReturnToSelection
        );
    }

    private void Start()
    {
        if (!referencesAreValid)
        {
            Debug.LogError(
                "ExerciseCompletionController não pode ser inicializado. " +
                "Verifica as referências no Inspector.",
                this
            );

            enabled = false;
            return;
        }

        InitializeUI();
    }

    private void OnDisable()
    {
        UnsubscribeFromEvents();

        if (backToSelectionButton != null)
        {
            backToSelectionButton.onClick.RemoveListener(
                ReturnToSelection
            );
        }
    }

    // ==================================================
    // INITIALIZATION
    // ==================================================

    private bool ValidateReferences()
    {
        bool isValid = true;

        if (exerciseManager == null)
        {
            Debug.LogError(
                "ExerciseManager não está atribuído!",
                this
            );

            isValid = false;
        }

        if (transitionController == null)
        {
            Debug.LogError(
                "UITransitionController não está atribuído!",
                this
            );

            isValid = false;
        }

        if (completionPanel == null)
        {
            Debug.LogError(
                "CompletionPanel não está atribuído!",
                this
            );

            isValid = false;
        }

        if (selectionPanel == null)
        {
            Debug.LogError(
                "SelectionPanel não está atribuído!",
                this
            );

            isValid = false;
        }

        if (completionCanvasGroup == null)
        {
            Debug.LogError(
                "CompletionCanvasGroup não está atribuído!",
                this
            );

            isValid = false;
        }

        if (backToSelectionButton == null)
        {
            Debug.LogError(
                "BackToSelectionButton não está atribuído!",
                this
            );

            isValid = false;
        }

        if (exerciseNameText == null)
        {
            Debug.LogError(
                "ExerciseNameText não está atribuído!",
                this
            );

            isValid = false;
        }

        if (sessionStatsText == null)
        {
            Debug.LogError(
                "SessionStatsText não está atribuído!",
                this
            );

            isValid = false;
        }

        return isValid;
    }

    private void InitializeUI()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);

        Debug.Log(
            "ExerciseCompletionController inicializado.",
            this
        );
    }

    // ==================================================
    // EVENT MANAGEMENT
    // ==================================================

    private void SubscribeToEvents()
    {
        if (exerciseManager == null)
            return;

        exerciseManager.OnExerciseStarted -= StartSession;
        exerciseManager.OnCycleCompleted -= RegisterCycle;
        exerciseManager.OnExerciseFinished -= ShowCompletionPanel;

        exerciseManager.OnExerciseStarted += StartSession;
        exerciseManager.OnCycleCompleted += RegisterCycle;
        exerciseManager.OnExerciseFinished += ShowCompletionPanel;

        Debug.Log(
            "Eventos do ExerciseManager subscritos.",
            this
        );
    }

    private void UnsubscribeFromEvents()
    {
        if (exerciseManager == null)
            return;

        exerciseManager.OnExerciseStarted -= StartSession;
        exerciseManager.OnCycleCompleted -= RegisterCycle;
        exerciseManager.OnExerciseFinished -= ShowCompletionPanel;
    }

    // ==================================================
    // SESSION MANAGEMENT
    // ==================================================

    private void StartSession()
    {
        completedCycles = 0;
        sessionDuration = 0f;

        sessionStartTime = Time.time;

        isSessionActive = true;
        hasCompletedSession = false;

        Debug.Log(
            "Nova sessão iniciada.",
            this
        );
    }

    private void EndSession()
    {
        if (!isSessionActive)
            return;

        sessionDuration = Mathf.Max(
            0f,
            Time.time - sessionStartTime
        );

        isSessionActive = false;
        hasCompletedSession = true;

        Debug.Log(
            $"Sessão finalizada. Duração: {sessionDuration:F2} segundos.",
            this
        );
    }

    // ==================================================
    // CYCLE TRACKING
    // ==================================================

    private void RegisterCycle(int current, int total)
    {
        if (!isSessionActive)
        {
            Debug.LogWarning(
                "Ciclo ignorado: não existe uma sessão ativa.",
                this
            );

            return;
        }

        if (total <= 0)
        {
            Debug.LogWarning(
                "Total de ciclos inválido.",
                this
            );

            return;
        }

        current = Mathf.Clamp(current, 0, total);

        completedCycles = current;

        Debug.Log(
            $"Progresso: {completedCycles}/{total} ciclos.",
            this
        );
    }

    // ==================================================
    // COMPLETION MANAGEMENT
    // ==================================================

    private void ShowCompletionPanel()
    {
        if (hasCompletedSession || !isSessionActive)
        {
            Debug.LogWarning(
                "Sessão já concluída ou inexistente.",
                this
            );

            return;
        }

        if (exerciseManager == null ||
            exerciseManager.CurrentExercise == null)
        {
            Debug.LogError(
                "Não foi possível obter o exercício atual.",
                this
            );

            return;
        }

        if (!CanShowCompletionPanel())
        {
            Debug.LogError(
                "Não é possível apresentar o painel de conclusão.",
                this
            );

            return;
        }

        string exerciseName =
            exerciseManager.CurrentExercise.exerciseName;

        EndSession();

        UpdateCompletionUI(exerciseName);

        SaveSession(exerciseName);

        transitionController.ShowPanel(
            completionCanvasGroup
        );

        Debug.Log(
            $"Exercício '{exerciseName}' concluído com sucesso!",
            this
        );
    }

    private bool CanShowCompletionPanel()
    {
        return transitionController != null &&
               completionCanvasGroup != null &&
               exerciseNameText != null &&
               sessionStatsText != null;
    }

    // ==================================================
    // UI MANAGEMENT
    // ==================================================

    private void UpdateCompletionUI(string exerciseName)
    {
        exerciseNameText.text =
            $"Exercício: {exerciseName}";

        sessionStatsText.text =
            $"Ciclos concluídos: {completedCycles}\n" +
            $"Duração: {FormatDuration(sessionDuration)}";

        Debug.Log(
            "Estatísticas da sessão atualizadas.",
            this
        );
    }

    private string FormatDuration(float duration)
    {
        TimeSpan time = TimeSpan.FromSeconds(
            Mathf.Max(0f, duration)
        );

        if (time.TotalHours >= 1)
        {
            return $"{(int)time.TotalHours:D2}:" +
                   $"{time.Minutes:D2}:" +
                   $"{time.Seconds:D2}";
        }

        return $"{time.Minutes:D2}:" +
               $"{time.Seconds:D2}";
    }

    // ==================================================
    // SESSION HISTORY
    // ==================================================

    private void SaveSession(string exerciseName)
    {
        if (!saveSessionHistory)
            return;

        if (historyManager == null)
        {
            Debug.LogWarning(
                "SessionHistoryManager não está atribuído. " +
                "A sessão não será guardada.",
                this
            );

            return;
        }

        SessionData session = new SessionData(
            exerciseName,
            completedCycles,
            sessionDuration
        );

        historyManager.AddSession(session);

        Debug.Log(
            $"Sessão de '{exerciseName}' guardada com sucesso.",
            this
        );
    }

    // ==================================================
    // NAVIGATION
    // ==================================================

    private void ReturnToSelection()
    {
        if (transitionController == null)
            return;

        if (completionCanvasGroup == null)
            return;

        if (selectionPanel == null)
        {
            Debug.LogError(
                "SelectionPanel não está atribuído.",
                this
            );

            return;
        }

        CanvasGroup selectionCanvasGroup =
            selectionPanel.GetComponent<CanvasGroup>();

        if (selectionCanvasGroup == null)
        {
            Debug.LogError(
                "SelectionPanel precisa de um CanvasGroup.",
                selectionPanel
            );

            return;
        }

        transitionController.HidePanel(
            completionCanvasGroup
        );

        transitionController.ShowPanel(
            selectionCanvasGroup
        );

        Debug.Log(
            "Regresso ao painel de seleção solicitado.",
            this
        );
    }
}
