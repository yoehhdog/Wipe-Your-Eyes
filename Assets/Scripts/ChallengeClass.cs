using System.Data;
using System.Numerics;
using System.Transactions;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;
public class ChallengeClass : MonoBehaviour
{
    public enum InputType
    {
        Typing,
        MouseMovement
    }
    public string challengeName;
    public InputType inputType;
    [SerializeField] public Vector3 mMovement;
    [SerializeField] public string targetWord;
    public float time;
    public float timeRemaining;
    public bool failed = false;
    
    public ChallengeClass(string name, InputType type, string targetWord, Vector3 mouseMove, float timer)
    {
        challengeName = name;
        inputType = type;
        this.targetWord = targetWord;
        time = timer;
        timeRemaining = timer;
        mMovement = mouseMove;
    }

    public void updateTimer(float decrement)
    {
        timeRemaining -= decrement;
        if (timeRemaining < 0)
        {
            timeRemaining = 0;
        }
    }

    public bool checkTimer()
    {
        if (timeRemaining == 0)
        {
            return failed = true;
        }
        else
        {
            return failed = false;
        }
    }

    public bool InputCheck()
    {
        switch (inputType)
        {
            case InputType.Typing:
                return true;

            case InputType.MouseMovement:
                return true;

            default:
                return false;
        }
    }
}
