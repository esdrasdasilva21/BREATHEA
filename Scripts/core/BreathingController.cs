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
    public class BreathingController : MonoBehaviour
    {
        [Header("References")]
        public ExerciseManager exerciseManager;

        public Transform breathingSphere;

        public Text instructionText;

        [Header("Animation Settings")]
        public float minScale = 1f;
        public float maxScale = 2f;

        private Coroutine animationCoroutine;
        private void OnEnable()
        {
            if (!referencesAreValid)
                return;

            SubscribeToEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromEvents();

            isBreathingActive = false;

            StopSphereAnimation();
        }

        private void Start()
        {
            ResetSphere();
        }

        // Quando comeca a inspiracao
        private const string INHALE_MESSAGE = "INSPIRAR";
         private const string EXHALE_MESSAGE = "EXPIRAR";
        private const string FINISHED_MESSAGE = "EXERCICIO CONCLUIDO!";
        private const string STOPPED_MESSAGE = "EXERCICIO INTERROMPIDO";
        private void HandleInhale(float duration)
        {
            isBreathingActive = true;

            SetInstruction(INHALE_MESSAGE);

            AnimateSphere(minScale, maxScale, duration);
        }

        // Quando comeca a expiracao
        private void HandleExhale(float duration)
        {
            SetInstruction(EXHALE_MESSAGE);

            AnimateSphere(maxScale, minScale, duration);
        }

        // Quando o exercicio termina
       private void HandleFinished()
        {
            isBreathingActive = false;

            SetInstruction(FINISHED_MESSAGE);

            ResetSphere();
        }

        // Quando o exercicio e interrompido
       private void HandleStopped()
        {
            isBreathingActive = false;

            SetInstruction(STOPPED_MESSAGE);

            ResetSphere();
        }
        private void SetInstruction(string message)
{
    if (instructionText == null)
    {
        Debug.LogWarning(
            "Não foi possível atualizar a instrução: InstructionText não encontrado.",
            this
        );

        return;
    }

    if (string.IsNullOrWhiteSpace(message))
    {
        Debug.LogWarning(
            "Não foi possível atualizar a instrução: mensagem vazia ou inválida.",
            this
        );

        return;
    }

    if (instructionText.text == message)
        return;

    instructionText.text = message;
}

        // Iniciar animacao da esfera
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

            if (duration <= 0f)
            {
                Debug.LogWarning(
                    "A duração da animação deve ser superior a zero.",
                    this
                );

                return;
            }
            if (startScale <= 0f || endScale <= 0f)
            {
                Debug.LogWarning(
                    "As escalas da animação devem ser superiores a zero.",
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



        // Animacao progressiva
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
        // Restaurar tamanho original
        private void ResetSphere()
        {
            isBreathingActive = false;

            StopSphereAnimation();

            if (breathingSphere == null)
                return;

            breathingSphere.localScale =
                Vector3.one * minScale;
        }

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
                    "BreathingSphere não foi atribuído no Inspector.",
                    this
                );

                isValid = false;
            }
            if (instructionText == null)
            {
                Debug.LogError(
                    "InstructionText não foi atribuído no Inspector.",
                    this
                );

                isValid = false;
            }

            return isValid;
        }

    }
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

    private void UnsubscribeFromEvents()
    {
        if (exerciseManager == null)
            return;
        exerciseManager.OnInhaleStarted -= HandleInhale;
        exerciseManager.OnExhaleStarted -= HandleExhale;
        exerciseManager.OnExerciseFinished -= HandleFinished;
        exerciseManager.OnExerciseStopped -= HandleStopped;
        Debug.Log(
         "Eventos do BreathingController removidos.",
         this
     );
    }
    private void StopSphereAnimation()
    {
        if (animationCoroutine == null)
            return;

        StopCoroutine(animationCoroutine);
        animationCoroutine = null;
    }
    private void AnimateSphere(
        float startScale,
        float endScale,
        float duration)
    {
        StopSphereAnimation();

        animationCoroutine = StartCoroutine(
            SphereAnimation(
                startScale,
                endScale,
                duration
            )
        );
    }

    private void ValidateAnimationSettings()
{
    minScale = Mathf.Max(0.01f, minScale);

    maxScale = Mathf.Max(
        minScale,
        maxScale
    );
}
private void Awake()
{
    ValidateAnimationSettings();

    referencesAreValid = ValidateReferences();
}
private bool isBreathingActive; 
}


