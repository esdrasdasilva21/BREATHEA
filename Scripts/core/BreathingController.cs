
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BreathingController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ExerciseManager exerciseManager;
    [SerializeField] private Transform breathingSphere;
    [SerializeField] private Text instructionText;

    [Header("Animation Settings")]
    [SerializeField] private float minScale = 1f;
    [SerializeField] private float maxScale = 2f;

    private Coroutine animationCoroutine;

    private bool referencesAreValid;

    private const string INHALE_MESSAGE = "INSPIRAR";
    private const string EXHALE_MESSAGE = "EXPIRAR";
    private const string FINISHED_MESSAGE = "EXERCICIO CONCLUIDO!";
    private const string STOPPED_MESSAGE = "EXERCICIO INTERROMPIDO";

    private void Awake()
    {
        ValidateAnimationSettings();

        referencesAreValid = ValidateReferences();
    }

    private void OnEnable()
    {
        if (!referencesAreValid)
            return;

        SubscribeToEvents();
    }

    private void Start()
    {
        ResetSphere();
    }

    private void OnDisable()
    {
        UnsubscribeFromEvents();

        ResetSphere();
    }

    // Validar referências necessárias.
    private bool ValidateReferences()
    {
        bool isValid = true;

        if (exerciseManager == null)
        {
            Debug.LogError(
                "ExerciseManager não foi atribuído no Inspector.",
                this
            );

            isValid = false;
        }

        if (breathingSphere == null)
        {
            Debug.LogError(
                "BreathingSphere não foi atribuída no Inspector.",
                this
            );

            isValid = false;
        }

        return isValid;
    }

    // Validar configurações da animação.
    private void ValidateAnimationSettings()
    {
        minScale = Mathf.Max(0.01f, minScale);

        maxScale = Mathf.Max(
            minScale,
            maxScale
        );
    }

    // Subscrever os eventos.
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

        exerciseManager.OnInhaleStarted -= HandleInhale;
        exerciseManager.OnExhaleStarted -= HandleExhale;
        exerciseManager.OnExerciseFinished -= HandleFinished;
        exerciseManager.OnExerciseStopped -= HandleStopped;

        exerciseManager.OnInhaleStarted += HandleInhale;
        exerciseManager.OnExhaleStarted += HandleExhale;
        exerciseManager.OnExerciseFinished += HandleFinished;
        exerciseManager.OnExerciseStopped += HandleStopped;

        Debug.Log(
            "Eventos do BreathingController subscritos com sucesso.",
            this
        );
    }

    // Remover as subscrições dos eventos.
    private void UnsubscribeFromEvents()
    {
        if (exerciseManager == null)
            return;

        exerciseManager.OnInhaleStarted -= HandleInhale;
        exerciseManager.OnExhaleStarted -= HandleExhale;
        exerciseManager.OnExerciseFinished -= HandleFinished;
        exerciseManager.OnExerciseStopped -= HandleStopped;
    }

    // Quando começa a inspiração.
    private void HandleInhale(float duration)
    {
        SetInstruction(INHALE_MESSAGE);

        AnimateSphere(
            minScale,
            maxScale,
            duration
        );
    }

    // Quando começa a expiração.
    private void HandleExhale(float duration)
    {
        SetInstruction(EXHALE_MESSAGE);

        AnimateSphere(
            maxScale,
            minScale,
            duration
        );
    }

    // Quando o exercício termina.
    private void HandleFinished()
    {
        SetInstruction(FINISHED_MESSAGE);

        ResetSphere();
    }

    // Quando o exercício é interrompido.
    private void HandleStopped()
    {
        SetInstruction(STOPPED_MESSAGE);

        ResetSphere();
    }

    // Atualizar a instrução apresentada.
    private void SetInstruction(string message)
    {
        if (instructionText == null)
        {
            Debug.LogWarning(
                "InstructionText não foi encontrado.",
                this
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            Debug.LogWarning(
                "Não é possível apresentar uma instrução vazia.",
                this
            );

            return;
        }

        if (instructionText.text == message)
            return;

        instructionText.text = message;
    }

    // Iniciar a animação da esfera.
    private void AnimateSphere(
        float startScale,
        float endScale,
        float duration)
    {
        if (breathingSphere == null)
        {
            Debug.LogError(
                "Não foi possível iniciar a animação: BreathingSphere não encontrada.",
                this
            );

            return;
        }

        if (duration <= 0f ||
            float.IsNaN(duration) ||
            float.IsInfinity(duration))
        {
            Debug.LogWarning(
                "A duração da animação deve ser um valor positivo e válido.",
                this
            );

            return;
        }

        if (startScale <= 0f ||
            endScale <= 0f ||
            float.IsNaN(startScale) ||
            float.IsNaN(endScale) ||
            float.IsInfinity(startScale) ||
            float.IsInfinity(endScale))
        {
            Debug.LogWarning(
                "As escalas da animação devem ser valores positivos e válidos.",
                this
            );

            return;
        }

        StopSphereAnimation();

        animationCoroutine = StartCoroutine(
            SphereAnimation(
                startScale,
                endScale,
                duration
            )
        );
    }

    // Interromper a animação em execução.
    private void StopSphereAnimation()
    {
        if (animationCoroutine == null)
            return;

        StopCoroutine(animationCoroutine);

        animationCoroutine = null;
    }

    // Executar a animação progressiva.
    private IEnumerator SphereAnimation(
        float startScale,
        float endScale,
        float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            float smoothProgress = Mathf.SmoothStep(
                0f,
                1f,
                progress
            );

            float currentScale = Mathf.Lerp(
                startScale,
                endScale,
                smoothProgress
            );

            breathingSphere.localScale =
                Vector3.one * currentScale;

            yield return null;
        }

        breathingSphere.localScale =
            Vector3.one * endScale;

        animationCoroutine = null;
    }

    // Restaurar o tamanho original da esfera.
    private void ResetSphere()
    {
        StopSphereAnimation();

        if (breathingSphere == null)
            return;

        breathingSphere.localScale =
            Vector3.one * minScale;
    }
}
