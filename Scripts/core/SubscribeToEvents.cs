private void SubscribeToEvents()
{
    if (exerciseManager == null)
    {
        Debug.LogError(
            "Não foi possível subscrever os eventos: ExerciseManager não encontrado.",
            this
        );

        return;
    }