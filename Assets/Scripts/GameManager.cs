using UnityEngine;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TypingController typingController;
    [SerializeField] private ChallengeClass currentChallenge;
    [SerializeField] private AudioManager audioManager;

    private string targetWord;
    private bool wordCompleted = false;

    private void Start()
    {
        // Get TypingController if not manually assigned
        if (typingController == null)
        {
            TypingController[] controllers = Object.FindObjectsByType<TypingController>(FindObjectsSortMode.None);
            if (controllers.Length > 0)
            {
                typingController = controllers[0];
                Debug.Log($"[GameManager] Linked to TypingController on '{typingController.gameObject.name}'");
            }
            else
            {
                Debug.LogError("[GameManager] No TypingController found in scene!");
                return;
            }
        }

        // Get ChallengeClass if not manually assigned
        if (currentChallenge == null)
        {
            ChallengeClass[] challenges = Object.FindObjectsByType<ChallengeClass>(FindObjectsSortMode.None);
            if (challenges.Length > 0)
            {
                currentChallenge = challenges[0];
                Debug.Log($"[GameManager] Using challenge '{currentChallenge.challengeName}'");
            }
            else
            {
                Debug.LogError("[GameManager] No ChallengeClass found in scene!");
                return;
            }
        }

        // Pull the target word from the ChallengeClass
        targetWord = currentChallenge.targetWord;

        typingController.OnTextChanged.AddListener(OnPlayerTyped);
        Debug.Log($"[GameManager] Target word: {targetWord}");
    }

    private void OnDestroy()
    {
        if (typingController != null)
            typingController.OnTextChanged.RemoveListener(OnPlayerTyped);
    }

    private void OnPlayerTyped(string currentInput)
    {
        if (wordCompleted) return;

        if (currentInput.Equals(targetWord, System.StringComparison.OrdinalIgnoreCase))
        {
            wordCompleted = true;
            OnWordCompleted();
        }
        else if (targetWord.StartsWith(currentInput, System.StringComparison.OrdinalIgnoreCase))
        {
            OnPartialMatch(currentInput);
        }
        else
        {
            OnMismatch(currentInput);
        }
    }

    private void OnWordCompleted()
    {
        Debug.Log($"✅ Correct! Word '{targetWord}' completed for challenge '{currentChallenge.challengeName}'!");
        typingController.ClearInput();
        audioManager.PlayMusic("Tile Walk 1");
        // Optional: trigger challenge completion logic
        currentChallenge.failed = false;
    }

    private void OnPartialMatch(string input)
    {
        Debug.Log($"🟡 Typing... '{input}' matches so far");
    }

    private void OnMismatch(string input)
    {
        Debug.Log($"🔴 '{input}' does not match '{targetWord}'");
        typingController.ForceBackspace();
    }
}