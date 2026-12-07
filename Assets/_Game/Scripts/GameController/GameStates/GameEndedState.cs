using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameEndedState : State
{
    private GameFSM _stateMachine;
    private GameController _controller;

    public GameEndedState(GameFSM stateMachine, GameController controller)
    {
        _stateMachine = stateMachine;
        _controller = controller;
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("STATE: Ended Game");
        Debug.Log("Listen for Player Inputs");
        Debug.Log("Display Game End Screen");

        SaveManager.Instance.Load();

        _controller.GameHUDController.UpdateEndScore(_controller.GameScore.Score);

        if(_controller.GameScore.Score > SaveManager.Instance.ActiveSaveData.Score)
        {
            SaveManager.Instance.ActiveSaveData.Score = _controller.GameScore.Score;
        }

        _controller.GameHUDController.UpdateHighScore(SaveManager.Instance.ActiveSaveData.Score);
        _controller.GameHUDController.DisplayGameEndedMenu();
        SaveManager.Instance.Save();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void FixedTick()
    {
        base.FixedTick();
    }

    public override void Tick()
    {
        base.Tick();
    }
}
