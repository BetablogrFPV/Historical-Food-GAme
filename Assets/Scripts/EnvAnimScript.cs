using UnityEngine;

public class EnvAnimScript : MonoBehaviour
{   
    private Animator _animator;

    public float timer;
    public float playingTime;

    /*
    public float counter = 0;
    public float fCounter;
    public float animCount;
    public float rndmNmbr;
    */

    public bool playing = false;
 
     // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake() 
    {
        _animator = GetComponent<Animator>();
        playingTime = UnityEngine.Random.Range(1,3);
        timer = UnityEngine.Random.Range(1, 15);
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < 0)
        {
            playingTime -= Time.deltaTime;
            
            if(!playing)
            {
                _animator.Play("EnvAnimGrass1");
            }

            playing = true;

            if(playingTime < 0 && playing)
            {
                playing = false;
                _animator.Play("Base");
                playingTime = UnityEngine.Random.Range(1,3);
                timer = UnityEngine.Random.Range(1, 15);
            }
        }
        if(playing == false)
        {
            _animator.Play("Base");
            timer -= Time.deltaTime;
        }
    }
}

/*
        - - - 
        if(counter<0 && !playing){
            _animator.Play("EnvAnimGrass1");
            playing = true;
        } 
        counter -= 1;

        if(playing)
        {
            if (fCounter < animCount)
            {
                fCounter += Time.deltaTime;
            }

            if (fCounter >= animCount)
            {
                _animator.Play("Base");
                counter = UnityEngine.Random.Range(0, 1);
                animCount = UnityEngine.Random.Range(1,3);
                counter = 0;
                fCounter = 0;
                playing = false;
            }
        }
        
    }
}
*/
/*
        if (counter < rndmNmbr && !playing)
        {
            _animator.Play("Base");
            counter += Time.deltaTime;
        }
        if (counter >= rndmNmbr && !playing)
        {
            _animator.Play("EnvAnimGrass1");
            playing = true;
        }
        if (playing)
        {
            if (fCounter < animCount)
            {
                fCounter += Time.deltaTime;
            }
            if (fCounter >= animCount)
            {
                _animator.Play("Base");
                rndmNmbr = UnityEngine.Random.Range(6, 15);
                animCount = UnityEngine.Random.Range(1,3);
                counter = 0;
                fCounter = 0;
                playing = false;
            }
        }

    }
}*/

/*

using UnityEngine;

public class EnvAnimScript : MonoBehaviour
{
    [Header("Animation Settings")]
    [Tooltip("The animation to play when the environment is calm.")]
    public string baseAnimationName = "Base";
    [Tooltip("The animation to play for the initial 'grass' effect.")]
    public string grassAnimationName = "EnvAnimGrass1";

    [Header("Timing")]
    [Tooltip("Minimum duration for the base animation cycle.")]
    public float minBaseAnimDuration = 1.0f;
    [Tooltip("Maximum duration for the base animation cycle.")]
    public float maxBaseAnimDuration = 3.0f;
    [Tooltip("The length of the initial grass animation segment.")]
    public float initialGrassDuration = 5.0f;


    // --- STATE MACHINE ENUM ---
    private enum AnimationState
    {
        Idle,
        RunningGrassCycle,
        RunningBaseCycle
    }

    // --- INTERNAL STATE VARIABLES ---
    private Animator _animator;
    private AnimationState _currentState = AnimationState.Idle;

    // Cycle timers
    private float _currentCycleTimer;
    private float _baseAnimationTargetDuration;


    void Awake() 
    {
        _animator = GetComponent<Animator>();
        // Ensure the animator component is present
        if (_animator == null)
        {
            Debug.LogError("Animator component missing on " + gameObject.name);
        }
    }

    void Start()
    {
        // Start the cycle automatically
        StartNewCycle();
    }

    void Update()
    {   
        // State machine logic determines what happens every frame
        switch (_currentState)
        {
            case AnimationState.RunningGrassCycle:
                HandleGrassCycle();
                break;
            case AnimationState.RunningBaseCycle:
                HandleBaseCycle();
                break;
            case AnimationState.Idle:
                // Should not happen if StartNewCycle is called, but good practice to handle it.
                break;
        }
    }

    /// <summary>
    /// Initializes the cycle by transitioning to the first state (Grass).
    /// </summary>
    private void StartNewCycle()
    {
        // Transition to Grass first, simulating the original intent
        TransitionToState(AnimationState.RunningGrassCycle);
        _currentCycleTimer = initialGrassDuration;
    }

    /// <summary>
    /// Logic for the initial grass animation segment.
    /// </summary>
    private void HandleGrassCycle()
    {
        // 1. Time Update (Crucial fix: time must decrease)
        _currentCycleTimer -= Time.deltaTime;

        // 2. Play Animation
        if (_animator != null)
        {
            _animator.Play(grassAnimationName);
        }

        // 3. Check for Completion
        if (_currentCycleTimer <= 0)
        {
            // Grass animation finished, move to the main Base cycle
            TransitionToState(AnimationState.RunningBaseCycle);
            
            // Set up the parameters for the new Base cycle
            _baseAnimationTargetDuration = Random.Range(minBaseAnimDuration, maxBaseAnimDuration);
            _currentCycleTimer = 0; // Start the counter fresh
        }
    }

    /// <summary>
    /// Logic for the main, looping base animation segment.
    /// </summary>
    private void HandleBaseCycle()
    {
        // 1. Time Update
        _currentCycleTimer += Time.deltaTime;

        // 2. Play Animation (Keep playing Base until the cycle completes)
        if (_animator != null)
        {
            // Optional: You might want to use the Animator's parameter system 
            // here (e.g., _animator.SetFloat("Speed", _currentCycleTimer / _baseAnimationTargetDuration);)
            _animator.Play(baseAnimationName); 
        }

        // 3. Check for Completion
        if (_currentCycleTimer >= _baseAnimationTargetDuration)
        {
            Debug.Log("Base cycle completed. Restarting cycle.");
            
            // Reset the counter and transition back to the beginning (Grass)
            TransitionToState(AnimationState.RunningGrassCycle);
            _currentCycleTimer = 0; // Reset timer for the grass segment
        }
    }
    
    /// <summary>
    /// Utility function to manage state transitions cleanly.
    /// </summary>
    private void TransitionToState(AnimationState newState)
    {
        _currentState = newState;
        Debug.Log($"--- State Transition: -> {newState} ---");
    }
}
*/