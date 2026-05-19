using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;

public class Player : Entity
{
    public static Player Instance { get; private set; }

    [SerializeField] private float moveCooldown = 0.2f; // Tiempo entre movimientos (para WASD)
    [SerializeField] private PatternLock patternLock; 
    private bool canMove = true;
    private bool canUsePattern = true;
    private bool hasUsedPatternThisTurn = false;
    private int remainingMovement; 
    private List<int> currentPattern = new List<int>(); // Patrón actual del turno

    // Input System
    private RuneConnectInputs inputActions;
    private InputAction moveAction;
    private InputAction clickAction;
    private InputAction patternLockAction;


    public void Init( int startX, int startY, int movementRange, int health)
    {
        // Llamamos a la inicialización de Entity
        base.InitEntity(startX, startY, movementRange, health);

        // Inicializamos lo propio del Player
        this.remainingMovement = movementRange;
        this.canMove = true;
        this.canUsePattern = true;
        this.isPlayer = true;
        Debug.Log($"Player inicializado en ({startX}, {startY}) con rango {movementRange}");
    }

    void Awake()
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

        // Inicializar Input System
        inputActions = new RuneConnectInputs();
        moveAction = inputActions.Player.Move;
        clickAction = inputActions.Player.Click;
        patternLockAction = inputActions.Player.ActivatePatternLock;

        // Habilitar acciones
        inputActions.Player.Enable();

        // Suscribir eventos
        moveAction.performed += OnMove;
        clickAction.performed += OnClick;
        patternLockAction.performed += OnActivatePatternLock;
        patternLock.OnPatternCompleted += OnPatternCompleted;
    }

    private void OnDestroy()
    {
        // Desuscribir eventos
        moveAction.performed -= OnMove;
        clickAction.performed -= OnClick;
        patternLockAction.performed -= OnActivatePatternLock;
        inputActions.Player.Disable();
    }

    // Manejar movimiento con WASD
    private void OnMove(InputAction.CallbackContext context)
    {
        if (!TurnManager.Instance.IsPlayerTurn() || !canMove || remainingMovement <= 0)
            return;

        Vector2 input = context.ReadValue<Vector2>();
        int targetX = x;
        int targetY = y;

        if (input.y > 0) targetY++;      // W
        else if (input.y < 0) targetY--; // S
        else if (input.x < 0) targetX--; // A
        else if (input.x > 0) targetX++; // D

        if (GameManager.Instance.TryMoveEntity(this, targetX, targetY))
        {
            remainingMovement--;
            canMove = false;
            Invoke(nameof(ResetMoveCooldown), moveCooldown);
        }
    }

    // Manejar clic del ratón para moverse
    private void OnClick(InputAction.CallbackContext context)
    {
        if (!TurnManager.Instance.IsPlayerTurn() || !canMove || remainingMovement <= 0)
            return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        int newX = Mathf.RoundToInt(worldPos.x);
        int newY = Mathf.RoundToInt(worldPos.y);
    }


    // Manejar activación del PatternLock con Ctrl
    private void OnActivatePatternLock(InputAction.CallbackContext context)
    {
        // Si ya usó un patrón con éxito este turno, no le dejamos volver a abrir la interfaz
        if (hasUsedPatternThisTurn) 
        {
            Debug.Log("Ya ejecutaste un patrón este turno.");
            return;
        }

        // Permitimos abrir la interfaz SOLO si es el turno del jugador
        if (TurnManager.Instance.IsPlayerTurn() || patternLock.gameObject.activeSelf)
        {
            patternLock.TogglePatternLock();
        }
    }

    private void ResetMoveCooldown()
    {
        canMove = true;
    }


    public void OnPatternCompleted(List<int> pattern)
    {
        ISpellCommand spellToExecute = SpellFactory.CreateSpell(pattern);

        if (spellToExecute != null)
        {
            hasUsedPatternThisTurn = true; 
            patternLock.DeactivateInterface(); 

            spellToExecute.Execute();
        }
        else
        {
            Debug.Log("El patrón no es válido. La interfaz se queda abierta para reintentar.");
            patternLock.ClearActiveDrawing(); 
        }
    }

    public override void StartTurn()
    {
        remainingMovement = movementRange;
        canMove = true;
        canUsePattern = true;
        hasUsedPatternThisTurn = false;
        currentPattern.Clear();
        Debug.Log("Turno del jugador. Movimientos restantes: " + remainingMovement);
    }

    public override void EndTurn()
    {
    }

}