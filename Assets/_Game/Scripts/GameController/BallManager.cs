using System;
using System.Collections.Generic;
using UnityEngine;

public class BallManager : MonoBehaviour
{
    [SerializeField]
    public List<Ball> gameBalls = new List<Ball>();

    public event Action OnBallsChanged;

    public bool HasBalls()
    {
        return gameBalls != null && gameBalls.Count > 0;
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
        return true;
    }
}