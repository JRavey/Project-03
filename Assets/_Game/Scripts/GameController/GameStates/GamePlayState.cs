using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayState : State
{
    private GameFSM _stateMachine;
    private GameController _controller;

    private float _transitionDelay = 0.5f;
    private float _transitionTimer = 0f;
    private bool _isTransitioning = false;

    public GamePlayState(GameFSM stateMachine, GameController controller)
    {
        _stateMachine = stateMachine;
        _controller = controller;
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log("STATE: Game Play");
        Debug.Log("Listen for Player Inputs");
        Debug.Log("Display Player HUD");

        _isTransitioning = false;
        _transitionTimer = 0f;

        if (_controller != null && _controller.BallManager != null)
        {
            _controller.BallManager.OnOutOfBalls += HandleEndConditionMet;
        }

        Block.OnAllBlocksDestroyed += HandleEndConditionMet;
    }

    public override void Exit()
    {
        base.Exit();

        if (_controller != null && _controller.BallManager != null)
        {
            _controller.BallManager.OnOutOfBalls -= HandleEndConditionMet;
        }

        Block.OnAllBlocksDestroyed -= HandleEndConditionMet;
    }

    public override void FixedTick()
    {
        base.FixedTick();
    }

    public override void Tick()
    {
        base.Tick();

        if (_controller == null)
        {
            return;
        }

        if (_isTransitioning)
        {
            _transitionTimer += Time.deltaTime;
            if (_transitionTimer >= _transitionDelay)
            {
                TransitionToEndedState();
            }
            return;
        }

        bool outOfBalls = _controller.BallManager != null && _controller.BallManager.HasNoBallsRemaining();

        if (_controller.IsGameEnded || outOfBalls)
        {
            StartTransitionDelay();
        }
    }

    private void HandleEndConditionMet()
    {
        StartTransitionDelay();
    }

    private void StartTransitionDelay()
    {
        if (_isTransitioning)
        {
            return;
        }

        _isTransitioning = true;
        _transitionTimer = 0f;
    }

    private void TransitionToEndedState()
    {
        if (_stateMachine == null || _stateMachine.CurrentState == _stateMachine.EndedState)
        {
            return;
        }

        _stateMachine.ChangeState(_stateMachine.EndedState);
    }
}
