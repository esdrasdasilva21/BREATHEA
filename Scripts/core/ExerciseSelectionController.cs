
using UnityEngine;
using UnityEngine.UI;

[SerializeField] private ExerciseManager exerciseManager;
[SerializeField] private SessionHistoryManager historyManager;
[SerializeField] private UITransitionController transitionController;

public class ExerciseCompletionController : MonoBehaviour
{
    [Header("References")]
    public ExerciseManager exerciseManager;
    public SessionHistoryManager historyManager;
    public UITransitionController transitionController;

    [Header("Panels")]
    public GameObject completionPanel;
    public GameObject selectionPanel;

    [Header("Canvas Groups")]
    public CanvasGroup completionCanvasGroup;

    [Header("UI")]
    public Button backToSelectionButton;
    public Text exerciseNameText;
    public Text sessionStatsText;

    private int completedCycles;
    private float sessionDuration;
    private float sessionStartTime;

private void Start()
{
    if (!referencesAreValid)
    {
        Debug.LogError(
            "ExerciseCompletionController não pode ser inicializado. Verifica as referências no Inspector.",
            this
        );

        enabled = false;
        return;
    }

    InitializeUI();
}


    private void OnEnable()
    {
        if (exerciseManager == null)
            return;

        exerciseManager.OnExerciseStarted += StartSession;
        exerciseManager.OnCycleCompleted += RegisterCycle;
        exerciseManager.OnExerciseFinished += ShowCompletionPanel;
    }

    private void OnDisable()
    {
        if (exerciseManager == null)
            return;

        exerciseManager.OnExerciseStarted -= StartSession;
        exerciseManager.OnCycleCompleted -= RegisterCycle;
        exerciseManager.OnExerciseFinished -= ShowCompletionPanel;
    }

    private void StartSession()
    {
        completedCycles = 0;
        sessionDuration = 0f;
        sessionStartTime = Time.time;
    }

    private void RegisterCycle(int current, int total)
    {
        completedCycles = current;
    }

    private void ShowCompletionPanel()
    {
        sessionDuration = Time.time - sessionStartTime;

        string exerciseName =
            exerciseManager.CurrentExercise.exerciseName;

        exerciseNameText.text = "Exercício: " + exerciseName;

        sessionStatsText.text =
            "Ciclos concluídos: " + completedCycles + "\n" +
            "Duração: " + Mathf.RoundToInt(sessionDuration) + " segundos";

        SessionData session = new SessionData(
            exerciseName,
            completedCycles,
            sessionDuration
        );

        if (historyManager != null)
            historyManager.AddSession(session);

        transitionController.ShowPanel(completionCanvasGroup);
    }

    private void ReturnToSelection()
    {
        transitionController.HidePanel(completionCanvasGroup);
        transitionController.ShowPanel(
            selectionPanel.GetComponent<CanvasGroup>()
        );
    }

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

    if (completionCanvasGroup == null)
    {
        Debug.LogError(
            "CompletionCanvasGroup não está atribuído!",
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
    completionPanel.SetActive(false);

    backToSelectionButton.onClick.RemoveListener(
        ReturnToSelection
    );

    backToSelectionButton.onClick.AddListener(
        ReturnToSelection
    );
}


}
