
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
    if (!referencesAreValid)
        return;

    SubscribeToEvents();
}

   private void OnDisable()
{
    UnsubscribeFromEvents();
}

   
private void StartSession()
{
    // Reinicializar as estatísticas.
    completedCycles = 0;
    sessionDuration = 0f;

    // Registar o início da sessão.
    sessionStartTime = Time.time;

    // Atualizar o estado da sessão.
    isSessionActive = true;
    hasCompletedSession = false;

    Debug.Log(
        "[ExerciseCompletionController] Nova sessão iniciada.",
        this
    );
}


   private void RegisterCycle(int current, int total)
{
    // Verificar se existe uma sessão ativa.
    if (!isSessionActive)
    {
        Debug.LogWarning(
            "Ciclo ignorado: não existe uma sessão ativa.",
            this
        );

        return;
    }
      // Validar os valores recebidos.
    if (total <= 0)
    {
        Debug.LogWarning(
            "Total de ciclos inválido.",
            this
        );

        return;
    }
     current = Mathf.Max(0, current);

    // Impedir que os ciclos ultrapassem o total.
    current = Mathf.Min(current, total);

    // Atualizar a contagem.
    completedCycles = current;

    Debug.Log(
        $"Progresso do exercício: {completedCycles}/{total} ciclos.",
        this
    );
}





   

private void ShowCompletionPanel()
{
    // Impedir conclusões repetidas.
    if (hasCompletedSession || !isSessionActive)
    {
        Debug.LogWarning(
            "Esta sessão já foi concluída ou não está ativa.",
            this
        );

        return;
    }

    // Finalizar a sessão e calcular a duração.
    EndSession();

    // Validar o exercício atual.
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

    // Obter o nome do exercício.
    string exerciseName =
        exerciseManager.CurrentExercise.exerciseName;

    // Atualizar a interface.
   UpdateCompletionUI(exerciseName);

    // Guardar os dados da sessão.
    
private void SaveSession(string exerciseName)
{
    // Verificar se a gravação está ativada.
    if (!saveSessionHistory)
        return;

    // Verificar se existe um gestor de histórico.
    if (historyManager == null)
    {
        Debug.LogWarning(
            "SessionHistoryManager não está atribuído. " +
            "A sessão não será guardada.",
            this
        );

        return;
    }

    // Criar os dados da sessão.
    SessionData session = new SessionData(
        exerciseName,
        completedCycles,
        sessionDuration
    );

    // Guardar no histórico.
    historyManager.AddSession(session);

    Debug.Log(
        $"Sessão de '{exerciseName}' guardada com sucesso.",
        this
    );
}


    // Apresentar o painel de conclusão.
    if (transitionController != null &&
        completionCanvasGroup != null)
    {
        transitionController.ShowPanel(
            completionCanvasGroup
        );
    }

    Debug.Log(
        $"Exercício '{exerciseName}' concluído com sucesso!",
        this
    );
}


   
private void ReturnToSelection()
{
    if (transitionController == null)
    {
        Debug.LogError(
            "UITransitionController não está disponível.",
            this
        );

        return;
    }

    if (completionCanvasGroup == null)
    {
        Debug.LogError(
            "CompletionCanvasGroup não está atribuído.",
            this
        );

        return;
    }

    if (selectionPanel == null)
    {
        Debug.LogError(
            "SelectionPanel não está atribuído.",
            this
        );

        return;
    }

    // Obter o CanvasGroup do painel de seleção.
    CanvasGroup selectionCanvasGroup =
        selectionPanel.GetComponent<CanvasGroup>();

    if (selectionCanvasGroup == null)
    {
        Debug.LogError(
            "O SelectionPanel precisa de um CanvasGroup.",
            selectionPanel
        );

        return;
    }

    // Esconder o painel de conclusão.
    transitionController.HidePanel(
        completionCanvasGroup
    );

    // Apresentar o painel de seleção.
    transitionController.ShowPanel(
        selectionCanvasGroup
    );

    Debug.Log(
        "Regresso ao painel de seleção solicitado.",
        this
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



private void EndSession()
{
    if (!isSessionActive)
    {
        Debug.LogWarning(
            "Não existe uma sessão ativa para finalizar.",
            this
        );

        return;
    }

    // Calcular a duração total.
    sessionDuration = Time.time - sessionStartTime;

    // Garantir que a duração não é negativa.
    sessionDuration = Mathf.Max(0f, sessionDuration);

    // Atualizar o estado.
    isSessionActive = false;
    hasCompletedSession = true;

    Debug.Log(
        $"Sessão finalizada. Duração: {sessionDuration:F2} segundos.",
        this
    );
}


private bool CanShowCompletionPanel()
{
    if (transitionController == null)
        return false;

    if (completionCanvasGroup == null)
        return false;

    if (exerciseNameText == null)
        return false;

    if (sessionStatsText == null)
        return false;

    return true;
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


private void UpdateCompletionUI(string exerciseName)
{
    if (exerciseNameText == null ||
        sessionStatsText == null)
    {
        Debug.LogError(
            "Não foi possível atualizar a interface de conclusão.",
            this
        );

        return;
    }

    exerciseNameText.text =
        $"Exercício: {exerciseName}";

    sessionStatsText.text =
        $"Ciclos concluídos: {completedCycles}\n" +
        $"Duração: {FormatDuration(sessionDuration)}";

    Debug.Log(
        "Interface de conclusão atualizada.",
        this
    );
}


}
