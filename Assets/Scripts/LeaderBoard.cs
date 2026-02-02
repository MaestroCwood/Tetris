using System;
using UnityEngine;
using YG;
using YG.Utils.LB;

public class LeaderBoard : MonoBehaviour
{
    [SerializeField] Board board;
    [SerializeField] GameManager gameManager;
    public int ScoreLb { get; private set; }
    private void Start()
    {
        board.OnLineFull += Board_OnLineFull;
        board.OnGameOver += Board_OnGameOver;
    }

    private void Board_OnGameOver(object sender, System.EventArgs e)
    {
        YG2.SetLeaderboard("Score", gameManager.maxScoreThisGame);
    }

    //private void GetLeder(LBData data)
    //{
    //    YG2.onGetLeaderboard -= GetLeder;
    //    ScoreLb = data.currentPlayer.score;
    //    if (gameManager.currentScore >)
    //    {
    //        YG2.SetLeaderboard("Score", gameManager.currentScore);
            
    //    }
    //}

    private void Board_OnLineFull(object sender, Board.EventLinePos e)
    {   

        
    }
}
