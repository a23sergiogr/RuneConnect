using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    [Header("UI & Settings")]
    [SerializeField] private Slider timeSlider;
    [SerializeField] private Image sliderFillImage;
    private Color playerTurnColor = Color.green;
    private Color lowTimeColor = Color.red;
    private Color enemyTurnColor = Color.gray;
    
    public float turnTimeLimit = 10f;
    
    private float currentTime;
    private bool isPlayerTurn = false;
    private List<Enemy> enemies = new List<Enemy>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartTurnSystem()
    {
        StartCoroutine(PlayerTurnSequence());
    }

    private IEnumerator PlayerTurnSequence()
    {
        isPlayerTurn = true;
        currentTime = turnTimeLimit;

        // Configurar Slider para el jugador
        if (timeSlider != null)
        {
            timeSlider.maxValue = turnTimeLimit;
            timeSlider.value = turnTimeLimit;
        }
        if (sliderFillImage != null)
        {
            sliderFillImage.color = playerTurnColor;
        }

        if (Player.Instance != null)
        {
            Player.Instance.StartTurn();
        }
        else
        {
            Debug.LogError("TurnManager: ¡No se encontró la instancia del Player!");
            yield break;
        }

        // Bucle del temporizador
        while (currentTime > 0 && isPlayerTurn)
        {
            currentTime -= Time.deltaTime;
            
            if (timeSlider != null)
            {
                timeSlider.value = currentTime;
            }

            if (sliderFillImage != null && currentTime <= turnTimeLimit * 0.3f)
            {
                sliderFillImage.color = lowTimeColor;
            }

            yield return null;
        }

        if (isPlayerTurn)
        {
            EndPlayerTurn();
        }
    }

    public void EndPlayerTurn()
    {
        if (!isPlayerTurn) return;

        isPlayerTurn = false;
        
        if (Player.Instance != null)
        {
            Player.Instance.EndTurn();
        }

        StartCoroutine(EnemyTurnSequence());
    }

    private IEnumerator EnemyTurnSequence()
    {
        Debug.Log("--- Turno de los enemigos ---");

        if (timeSlider != null) timeSlider.value = 0;
        if (sliderFillImage != null) sliderFillImage.color = enemyTurnColor;

        yield return new WaitForSeconds(0.5f); 

        enemies.RemoveAll(item => item == null);

        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null) continue; 

            enemies[i].StartTurn();
            yield return new WaitForSeconds(0.6f); 
        }

        StartCoroutine(PlayerTurnSequence());
    }

    public void RegisterEnemy(Enemy enemy)
    {
        if (!enemies.Contains(enemy)) enemies.Add(enemy);
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        if (enemies.Contains(enemy)) enemies.Remove(enemy);
    }

    public bool IsPlayerTurn() => isPlayerTurn;
}