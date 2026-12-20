using UnityEngine;

public class StateMachine : MonoBehaviour
{

    State state;
    public bool frozen = false;

    void Start()
    {
        state = GetComponent<WalkState>();
        state.Enter();
    }

    // Update is called once per frame
    void Update()
    {
        if (frozen)
        {
            return;
        }
        state.StateUpdate();
    }

    private void FixedUpdate()
    {
        if (frozen)
        {
            return;
        }
        state.StateFixedUpdate();
    }

    public void TransitionTo(State newState)
    {
        state.Exit();
        state = newState;
        state.Enter();
    }
    public void OnCollisionEnter(Collision collision)
    {
        state.OnCollision(collision);
    }

    public State GetState() { return state; }
}
