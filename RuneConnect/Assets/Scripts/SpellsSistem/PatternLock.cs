using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using System.Collections;

public class PatternLock : MonoBehaviour
{
    public List<GameObject> points;
    public LineRenderer lineRenderer;
    public float detectionRadius = 0.5f; 
    [SerializeField] private float lineFollowSpeed = 25f;
    [SerializeField] private float runeRotationSpeed = 180f; // Grados por segundo al girar
    
    private List<int> selectedPoints = new List<int>();
    private List<GameObject> rotatingRunes = new List<GameObject>(); // Guarda las runas que deben girar
    private bool isActive = false;      
    private bool isDrawing = false;     
    private Camera mainCamera;
    private Vector3 smoothedMousePos;

    // Colores personalizados
    private Color neonPink;
    private Color neonCyan = new Color(0f, 1f, 1f, 1f);

    public event Action<List<int>> OnPatternCompleted;

    void Awake()
    {
        mainCamera = Camera.main;
        gameObject.SetActive(false);

        if (ColorUtility.TryParseHtmlString("#FF6EC7", out Color parsedColor))
        {
            neonPink = parsedColor;
        }
        else
        {
            neonPink = new Color(1f, 0.43f, 0.78f, 1f);
        }

        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }
        
        // Configuración de la línea Rosa Neón
        lineRenderer.startWidth = 0.18f; 
        lineRenderer.endWidth = 0.06f; 
        lineRenderer.positionCount = 0;

        // Asignar los colores del LineRenderer
        lineRenderer.startColor = neonPink;
        lineRenderer.endColor = neonPink;

        // Intentar buscar un material que soporte transparencia/brillo si no se asignó uno en el editor
        if (lineRenderer.material == null || lineRenderer.material.name.Contains("Default"))
        {
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }
    }

    void Update()
    {
        if (!isActive) return;

        // Centrado de la interfaz en la pantalla
        Vector3 centerScreenPos = mainCamera.ScreenToWorldPoint(
            new Vector3(Screen.width / 2, Screen.height / 2, mainCamera.nearClipPlane + 2f)
        );
        centerScreenPos.z = 0; 
        transform.position = centerScreenPos;

        // Manejo del Input
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            isDrawing = true;
            ClearActiveDrawing();
            smoothedMousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            smoothedMousePos.z = 0;
            CheckHoveredPoints(Mouse.current.position.ReadValue());
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame && isDrawing)
        {
            FinishDrawing();
        }

        if (isDrawing)
        {
            UpdateLineRenderer(Mouse.current.position.ReadValue());
            CheckHoveredPoints(Mouse.current.position.ReadValue());
        }

        // Hacer girar de forma continua las runas seleccionadas
        AnimateSelectedRunes();
    }

    private void AnimateSelectedRunes()
    {
        for (int i = rotatingRunes.Count - 1; i >= 0; i--)
        {
            if (rotatingRunes[i] != null)
            {
                // Rotar en el eje Z de forma constante hacia la derecha
                rotatingRunes[i].transform.Rotate(Vector3.forward, -runeRotationSpeed * Time.deltaTime);
            }
        }
    }
    
    public void TogglePatternLock()
    {
        if (!isActive)
        {
            isActive = true;
            gameObject.SetActive(true);
            ClearActiveDrawing();
        }
        else
        {
            if (isDrawing) FinishDrawing();
            DeactivateInterface();
        }
    }

    private void FinishDrawing()
    {
        isDrawing = false;

        if (selectedPoints.Count > 0)
        {
            bool isValid = selectedPoints.Count >= 3;
            ShowFeedback(isValid);
            OnPatternCompleted?.Invoke(new List<int>(selectedPoints));
        }
        else
        {
            lineRenderer.positionCount = 0;
        }
    }

    public void DeactivateInterface()
    {
        isActive = false;
        isDrawing = false;
        ClearActiveDrawing();
        gameObject.SetActive(false);
    }

    public void ClearActiveDrawing()
    {
        selectedPoints.Clear();
        rotatingRunes.Clear();
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 0;
            lineRenderer.startColor = neonPink;
            lineRenderer.endColor = neonPink;
        }
        ResetRunesToDefault();
    }

    void CheckHoveredPoints(Vector2 screenPosition)
    {
        Vector2 worldPos = mainCamera.ScreenToWorldPoint(screenPosition);

        foreach (GameObject point in points)
        {
            int index = points.IndexOf(point);
            float distance = Vector2.Distance(worldPos, point.transform.position);
            bool isHovered = distance <= detectionRadius;
            bool isSelected = selectedPoints.Contains(index);

            HighlightPoint(point, isHovered, isSelected);

            if (isHovered && !isSelected)
            {
                selectedPoints.Add(index);
                
                if (!rotatingRunes.Contains(point))
                {
                    rotatingRunes.Add(point);
                }
                
                point.transform.localScale = Vector3.one * 1.4f;
            }
        }
    }

    void UpdateLineRenderer(Vector2 screenPosition)
    {
        if (selectedPoints.Count == 0) return;

        lineRenderer.positionCount = selectedPoints.Count + 1;
        for (int i = 0; i < selectedPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, points[selectedPoints[i]].transform.position);
        }
        
        Vector3 rawMouseWorldPos = mainCamera.ScreenToWorldPoint(screenPosition);
        rawMouseWorldPos.z = 0;
        smoothedMousePos = Vector3.Lerp(smoothedMousePos, rawMouseWorldPos, lineFollowSpeed * Time.deltaTime);
        
        lineRenderer.SetPosition(selectedPoints.Count, smoothedMousePos);
    }

    private void ShowFeedback(bool isValid)
    {
        Color feedbackColor = isValid ? Color.green : Color.red;
        
        lineRenderer.startColor = feedbackColor;
        lineRenderer.endColor = feedbackColor;

        foreach (GameObject rune in rotatingRunes)
        {
            SpriteRenderer sr = rune.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = feedbackColor;
        }

        StartCoroutine(FlashAndClearLine());
    }

    private IEnumerator FlashAndClearLine()
    {
        for (int i = 0; i < 3; i++)
        {
            lineRenderer.enabled = !lineRenderer.enabled;
            yield return new WaitForSeconds(0.12f);
        }
        lineRenderer.enabled = true;
        
        lineRenderer.positionCount = 0;
        rotatingRunes.Clear();
        ResetRunesToDefault();
    }

    private void ResetRunesToDefault()
    {
        foreach (GameObject point in points)
        {
            SpriteRenderer sr = point.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = Color.white;
            }
            point.transform.localScale = Vector3.one;
            point.transform.rotation = Quaternion.identity; 
        }
    }

    private void HighlightPoint(GameObject point, bool isHovered, bool isSelected)
    {
        SpriteRenderer sr = point.GetComponent<SpriteRenderer>();
        if (sr == null) return;

        if (isSelected)
        {
            sr.color = neonPink;
            return;
        }

        if (isHovered)
        {
            sr.color = neonCyan;
            point.transform.localScale = Vector3.one * 1.2f;
        }
        else
        {
            sr.color = Color.white;
            point.transform.localScale = Vector3.Lerp(point.transform.localScale, Vector3.one, 15f * Time.deltaTime);
        }
    }
}