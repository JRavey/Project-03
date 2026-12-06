using System;
using System.Collections.Generic;
using UnityEngine;

public class BallManager : MonoBehaviour
{
    [SerializeField]
    public List<Ball> gameBalls = new List<Ball>();

    public event Action OnBallsChanged;
    public event Action OnOutOfBalls;

    private void OnEnable()
    {
        Ball.OnAnyBallCountChanged += HandleBallCountChanged;
    }

    private void OnDisable()
    {
        Ball.OnAnyBallCountChanged -= HandleBallCountChanged;
    }

    private void Start()
    {
        EvaluateOutOfBalls();
    }

    public bool HasBalls()
    {
        CleanupNullBalls();
        return gameBalls != null && gameBalls.Count > 0;
    }

    public bool HasNoBallsRemaining()
    {
        return Ball.ActiveSceneBallCount <= 0 && !HasBalls();
    }

    public Ball PeekNextBall()
    {
        if (!HasBalls())
        {
            return null;
        }

        return gameBalls[0];
    }

    public bool ConsumeBall()
    {
        if (!HasBalls())
        {
            Debug.LogWarning("No balls left in BallManager to remove.");
            return false;
        }

        gameBalls.RemoveAt(0);
        OnBallsChanged?.Invoke();
        EvaluateOutOfBalls();
        return true;
    }

    private void HandleBallCountChanged()
    {
        CleanupNullBalls();
        EvaluateOutOfBalls();
    }

    private void CleanupNullBalls()
    {
        if (gameBalls == null)
        {
            gameBalls = new List<Ball>();
            return;
        }

        for (int i = gameBalls.Count - 1; i >= 0; i--)
        {
            if (gameBalls[i] == null)
            {
                gameBalls.RemoveAt(i);
            }
        }
    }

    private void EvaluateOutOfBalls()
    {
        if (HasNoBallsRemaining())
        {
            OnOutOfBalls?.Invoke();
        }
    }
}