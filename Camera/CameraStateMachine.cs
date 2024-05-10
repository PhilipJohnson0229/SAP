using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraStateMachine : MonoBehaviour
{
    //public if we want to read it but private if we want to overwrite it
    public CameraState currentState { get; private set; }

    public void Initialize(CameraState _startState)
    {
        currentState = _startState;
        currentState.Enter();
    }

    public void ChangeState(CameraState _newState)
    {
        currentState.Exit();
        currentState = _newState;
        currentState.Enter();
    }
}
