using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, IKeyObserver
{
    private IPlayerState currentState;
    private List<IPlayerStateObserver> observers = new List<IPlayerStateObserver>();
    private Vector3 previousPosition;  // Store the player's previous position

    public IPlayerState CurrentState => currentState;  // Expose the current state for testing
    private Animator animator;

    void Start()
    {
        // Start in roaming state
        currentState = new PlayerRoamingState();
        currentState.EnterState(this);

        // Assign the Animator component
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator component is missing on the Player object!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            UIManager.Instance.ToggleNoteUI();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Update animation to 'collect'
            animator.SetTrigger("Collect?");
        }
    }
    public void SetState(IPlayerState newState)
    {
        currentState.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);

        // Notify observers if entering the exposed state
        if (newState is PlayerExposedState)
        {
            Debug.Log(currentState.ToString());
            NotifyExposedObservers();
        }
    }

    public void ToggleHiddenState(Vector3 hiddenObjectPosition)
    {
        if (currentState is PlayerHiddenState)
        {
            // Transition from hidden to roaming
            Debug.Log("Player is exiting the hidden state and returning to roaming.");
            transform.position = previousPosition;
            SetState(new PlayerRoamingState());
        }
        else
        {
            // Transition from roaming to hidden
            Debug.Log("Player is entering the hidden state.");
            previousPosition = transform.position;
            transform.position = hiddenObjectPosition;
            SetState(new PlayerHiddenState());
        }
    }

    public void OnKeyCollected()
    {
        SetState(new PlayerExposedState());
    }

    public void AddObserver(IPlayerStateObserver observer)
    {
        observers.Add(observer);
    }

    private void NotifyExposedObservers()
    {
        Vector3 playerPosition = transform.position;
        foreach (var observer in observers)
        {
            observer.OnPlayerExposed(playerPosition);
        }
    }
}
