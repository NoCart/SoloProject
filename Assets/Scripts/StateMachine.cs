using UnityEngine;

public class StateMachine : MonoBehaviour
{

    State state;

    void Start()
    {
        state = GetComponent<WalkState>();
        state.Enter();
    }

    // Update is called once per frame
    void Update()
    {
        state.StateUpdate();
    }

    private void FixedUpdate()
    {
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
}
