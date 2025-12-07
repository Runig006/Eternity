using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using TMPro;

public enum GameState
{
    Starting,
    Playing
}

public class GameManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlatformManager platformManager;
    [SerializeField] private EnemyManager enemyManager;

    [Header("UI")]
    [SerializeField] private GameObject startUI;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private TMP_Text previousScoreText;

    private const string BEST_SCORE_KEY = "BestScore";

    private GameState currentState = GameState.Starting;
    private float currentScore = 0f;
    private float bestScore = 0f;
    private Vector3 playerStartPos;
    private Vector3 worldForward; 
    
    private InputSystemUIInputModule uiInputModule;
    private InputAction submitAction;
    private InputAction clickAction;
    private InputAction cancelAction;

    private void Start()
    {
        EventSystem eventSystem = EventSystem.current;
        this.uiInputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
        this.submitAction = this.uiInputModule.submit.action;
        this.clickAction = this.uiInputModule.leftClick.action;
        this.cancelAction = this.uiInputModule.cancel.action;

        this.playerStartPos = this.playerMovement.transform.position;
        this.worldForward = this.playerMovement.transform.forward;

        this.bestScore = PlayerPrefs.GetFloat(BEST_SCORE_KEY, 0f);

        this.StopGame();
    }

    private void Update()
    {
        if (this.currentState == GameState.Starting)
        {
            if (this.submitAction.triggered || this.clickAction.triggered)
            {
                this.StartGame();
            }
        }

        if (this.cancelAction.triggered)
        {
            this.QuitGame();
        }
    }

    private void StopGame()
    {
        this.playerMovement.enabled = false;
        
        this.playerMovement.transform.position = this.playerStartPos;
        this.playerMovement.transform.localEulerAngles = Vector3.zero;
        this.playerMovement.RestartCamera();

        this.currentState = GameState.Starting;
        
        this.platformManager.StopGame();
        this.enemyManager.StopGame();

        this.startUI.SetActive(true);

        this.bestScoreText.text = $"Best Score: {this.bestScore:F1}m ";
        this.previousScoreText.text = $"{this.currentScore:F1}m :Last Score";
    }

    private void StartGame()
    {
        this.currentState = GameState.Playing;
        this.startUI.SetActive(false);

        
        this.platformManager.StartGame();
        
        if (this.enemyManager != null)
        {
            this.enemyManager.StartGame();
        }
        
        this.playerMovement.enabled = true;
    }

    public void GameOver()
    {
        Vector3 currentPos = this.playerMovement.transform.position;
        Vector3 displacement = currentPos - this.playerStartPos;
        float distanceZ = Vector3.Dot(displacement, this.worldForward);
        this.currentScore = Mathf.Max(0f, distanceZ);
        
        if (this.currentScore > this.bestScore)
        {
            this.bestScore = this.currentScore;
            PlayerPrefs.SetFloat(BEST_SCORE_KEY, this.bestScore);
            PlayerPrefs.Save();
        }
        
        this.StopGame();
    }

    private void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

