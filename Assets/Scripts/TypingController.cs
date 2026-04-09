using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[System.Serializable]
public class StringEvent : UnityEvent<string> { }

public class TypingController : MonoBehaviour
{
    [Header("Debug")]
    [SerializeField] private bool debug = false;

    [Header("Events")]
    public StringEvent OnTextChanged;
    public UnityEvent<char> OnCharacterTyped;

    private string currentInput = "";
    private Keyboard keyboard;

    void Start()
    {
        // Cache the keyboard if available
        keyboard = Keyboard.current;
        if (keyboard == null)
        {
            Debug.LogWarning("⌨️ No keyboard detected at start. Waiting for Input System to initialize...");
        }
    }

    void Update()
    {
        // Check each frame if the keyboard becomes available
        if (keyboard == null)
        {
            keyboard = Keyboard.current;
            if (keyboard == null)
            {
                // Still not found — skip this frame safely
                return;
            }
            else
            {
                Debug.Log("✅ Keyboard initialized successfully.");
            }
        }

        HandleKeyboardInput();
    }

    private void HandleKeyboardInput()
    {
        bool inputChanged = false;

        // Handle backspace
        if (keyboard.backspaceKey != null && keyboard.backspaceKey.wasPressedThisFrame)
        {
            if (currentInput.Length > 0)
            {
                currentInput = currentInput[..^1];
                inputChanged = true;
            }
        }

        // Handle printable keys
        foreach (var key in keyboard.allKeys)
        {
            if (key == null) continue;

            if (key.wasPressedThisFrame)
            {
                // Ignore system keys
                if (key == keyboard.backspaceKey ||
                    key == keyboard.enterKey ||
                    key == keyboard.tabKey ||
                    key == keyboard.escapeKey ||
                    key == keyboard.shiftKey ||
                    key == keyboard.capsLockKey ||
                    key == keyboard.leftCtrlKey ||
                    key == keyboard.rightCtrlKey ||
                    key == keyboard.leftAltKey ||
                    key == keyboard.rightAltKey)
                    continue;

                string keyName = key.displayName;
                if (!string.IsNullOrEmpty(keyName) && keyName.Length == 1)
                {
                    bool uppercase = keyboard.shiftKey.isPressed || keyboard.capsLockKey.isPressed;
                    char c = keyName[0];
                    c = uppercase ? char.ToUpper(c) : char.ToLower(c);

                    currentInput += c;
                    OnCharacterTyped?.Invoke(c);
                    inputChanged = true;
                }
                else if (key == keyboard.spaceKey)
                {
                    currentInput += ' ';
                    OnCharacterTyped?.Invoke(' ');
                    inputChanged = true;
                }
            }
        }

        if (inputChanged)
        {
            if (debug)
                Debug.Log($"Typed: {currentInput}");
            OnTextChanged?.Invoke(currentInput);
        }
    }

    public void ClearInput()
    {
        currentInput = "";
        OnTextChanged?.Invoke(currentInput);
    }

    public void ForceBackspace()
    {
        if (currentInput.Length > 0)
        {
            currentInput = currentInput[..^1];
        }
    }

    public string GetCurrentInput() => currentInput;
}
