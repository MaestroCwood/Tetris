
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using YG;
using YG.Utils.LB;


public class GameManager : MonoBehaviour
{
    [SerializeField] Board board;
    [SerializeField] Piece piece;
    [SerializeField] Tilemap tilemap;
    [SerializeField] GameObject panelGameOver;
    [SerializeField] TextMeshPro textScore;
    [SerializeField] TextMeshProUGUI recordText;
    [SerializeField] int addScoreMin, addScoreMax;
    [SerializeField] LeaderBoard leaderBoard;

    public int currentScore { get; private set; }
    public int maxScoreThisGame { get; private set; }
    string language;
    Vector3Int position;
    private void Start()
    {
        board.OnGameOver += Board_OnGameOver;
        board.OnLineFull += Board_OnLineFull1;
        currentScore = YG2.saves.Score;
        UpdateUiText();

        language = YG2.envir.language;
        maxScoreThisGame = YG2.saves.maxScoreCurrent;
    }

    private void Board_OnLineFull1(object sender, Board.EventLinePos e)
    {
        currentScore += Random.Range(addScoreMin, addScoreMax);
        if (currentScore > maxScoreThisGame)
        {
            maxScoreThisGame = currentScore;
            YG2.saves.maxScoreCurrent = maxScoreThisGame;
            YG2.SaveProgress();
        }
            
        UpdateUiText();
        Invoke("DelaySoundLine", 0.4f);
        position = e.POSITION;
        Vector3 worldPos = tilemap.CellToWorld(e.POSITION);
        VisualManager.Instance.CreateTrailsFx(0, worldPos);
    }

    void DelaySoundLine()
    {
        AudioManager.Instance.PlaySfx(4);
        Color color = Color.white;
        if (piece.data.tile is Tile tile && tile.sprite != null)
        {
            color = SpriteUtils.GetSpriteAverageColor(tile.sprite);
        }
        VisualManager.Instance.CreateFx(1, position, color);

    }
    private void Board_OnGameOver(object sender, System.EventArgs e)
    {
        StartCoroutine(StartFadePanel());
        AudioManager.Instance.PlaySfx(5);
        AudioManager.Instance.StopSound();
        int rec = maxScoreThisGame;
        recordText.text = language == "ru" ? $"Твой рекорд: {rec}" : $"Your record {rec}";
        
    }


    IEnumerator StartFadePanel()
    {   
        panelGameOver.SetActive(true);
        YG2.GetLeaderboard("Score");
        YG2.onGetLeaderboard += OnGetLaedrBoard;
        CanvasGroup canvasGroup = panelGameOver.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;

        float fadeDuration = 1f;
        float elapsedTime = 0f;
        float targetAlpa = .8f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, targetAlpa, elapsedTime / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpa;
        //Time.timeScale = 0f;
     
    }

    IEnumerator DeFadePanel()
    {
        
        CanvasGroup canvasGroup = panelGameOver.GetComponent<CanvasGroup>();
        float targetAlpa = 0f;
        

        float fadeDuration = 1f;
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, targetAlpa, elapsedTime / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpa;
        panelGameOver.SetActive(false);
        Time.timeScale = 1f;

    }

    private void OnGetLaedrBoard(LBData data)
    {
        YG2.onGetLeaderboard -= OnGetLaedrBoard;
        int _currentScore = data.currentPlayer.score;
        if(_currentScore < currentScore)
        {
            SetLeaderBoardScore();
            recordText.text = _currentScore.ToString();
        }
    }

    void UpdateUiText()
    {
        textScore.text = currentScore.ToString();
        YG2.saves.Score = currentScore;
        YG2.SaveProgress();
    }

    void SetLeaderBoardScore()
    {
        YG2.SetLeaderboard("Score", currentScore);
    }


    public void RestartGame()
    {
       // Time.timeScale = 1f;
        StartCoroutine(DeFadePanel());
        currentScore = 0;
        textScore.text = currentScore.ToString();
        tilemap.ClearAllTiles();
        board.RestartGame();
        AudioManager.Instance.PlayMusic(0);
    }
}
