private bool isSessionActive;
private bool hasCompletedSession;
public void SubscribeToEvents()
{
    if (exerciseManager == null)
    {
        Debug.LogError(
            "Não foi possível subscrever os eventos: ExerciseManager não encontrado.",
            this
        );

        return;
    }
        exerciseManager.OnExerciseStarted -= StartSession;
    exerciseManager.OnCycleCompleted -= RegisterCycle;
    exerciseManager.OnExerciseFinished -= ShowCompletionPanel;

    exerciseManager.OnExerciseStarted += StartSession;
    exerciseManager.OnCycleCompleted += RegisterCycle;
    exerciseManager.OnExerciseFinished += ShowCompletionPanel;

    Debug.Log(
        "Eventos do ExerciseManager subscritos com sucesso.",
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

    Debug.Log(
        "Eventos do ExerciseManager removidos.",
        this
    );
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
