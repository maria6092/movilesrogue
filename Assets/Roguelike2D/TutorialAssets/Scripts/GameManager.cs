using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Energía necesaria para actuar y energía ganada por cada punto de velocidad y tick
    public const int ActionThreshold = 100;
    public const int EnergyPerSpeed = 25;

    public TurnManager TurnManager { get; private set; }
    public bool GameOver { get; private set; }

    public BoardManager Board;
    public PlayerController Player;
    public TextMeshProUGUI FoodText;
    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI StatsText;
    public GameObject GameOverText;

    private int m_FoodAmount = 20;
    private int m_Level = 1;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        TurnManager = new TurnManager();
    }

    void Start()
    {
        UpdateFoodText();
        StartLevel();
    }

    void Update()
    {
        if (GameOver && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void NewLevel()
    {
        m_Level++;
        StartLevel();
    }

    void StartLevel()
    {
        Board.NewLevel(m_Level);
        Player.Spawn(Board, new Vector2Int(1, 1));
        LevelText.text = "Nivel: " + m_Level;
        UpdateStatsText();
    }

    // El jugador termina una acción que cuesta 'cost' de energía
    public void EndPlayerAction(int cost)
    {
        Player.Energy -= cost;
        ChangeFood(-1);

        // El tiempo avanza hasta que el jugador pueda volver a actuar
        while (Player.Energy < ActionThreshold && !GameOver)
        {
            TurnManager.Tick();
            Player.Energy += Mathf.Max(1, Player.Speed) * EnergyPerSpeed;
        }
    }

    public void ChangeFood(int amount)
    {
        if (GameOver) return;

        m_FoodAmount += amount;
        UpdateFoodText();

        if (m_FoodAmount <= 0)
        {
            GameOver = true;
            GameOverText.SetActive(true);
        }
    }

    void UpdateFoodText()
    {
        FoodText.text = "Comida: " + m_FoodAmount;
    }

    public void UpdateStatsText()
    {
        StatsText.text = "Fuerza: " + Player.Strength + "  Defensa: " + Player.Defense + "  Velocidad: " + Player.Speed;
    }
}