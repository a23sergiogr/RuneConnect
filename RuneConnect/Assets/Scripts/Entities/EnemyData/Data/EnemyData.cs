using UnityEngine;
using UnityEditor;
using System;
using System.Reflection;
using System.Linq;

[CreateAssetMenu(fileName = "NuevoEnemigo", menuName = "Enemigos/EnemyData")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHealth;
    public int movementRange;

    [SerializeReference] public IMovementStrategy movementStrategy;
    [SerializeReference] public IAttackStrategy attackStrategy;
}



#if UNITY_EDITOR
[CustomEditor(typeof(EnemyData))]
public class EnemyDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EnemyData data = (EnemyData)target;

        GUILayout.Space(10);
        GUILayout.Label("Configuración de Estrategias (Polimorfismo)", EditorStyles.boldLabel);

        DrawStrategySelector("Estrategia de Movimiento", typeof(IMovementStrategy), 
            data.movementStrategy, type => data.movementStrategy = (IMovementStrategy)type);
        DrawStrategySelector("Estrategia de Ataque", typeof(IAttackStrategy), 
            data.attackStrategy, type => data.attackStrategy = (IAttackStrategy)type);

        if (GUI.changed)
        {
            EditorUtility.SetDirty(data);
        }
    }

    private void DrawStrategySelector(string label, Type interfaceType, object currentStrategy, Action<object> assignAction)
    {
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => interfaceType.IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract)
            .ToList();

        string[] typeNames = new string[types.Count + 1];
        typeNames[0] = "Ninguna (Null)";
        for (int i = 0; i < types.Count; i++)
        {
            typeNames[i + 1] = types[i].Name;
        }

        int currentIndex = 0;
        if (currentStrategy != null)
        {
            int foundIndex = types.IndexOf(currentStrategy.GetType());
            if (foundIndex != -1) currentIndex = foundIndex + 1;
        }

        int newIndex = EditorGUILayout.Popup(label, currentIndex, typeNames);

        if (newIndex != currentIndex)
        {
            if (newIndex == 0)
            {
                assignAction(null);
            }
            else
            {
                Type selectedType = types[newIndex - 1];
                object newInstance = Activator.CreateInstance(selectedType);
                assignAction(newInstance);
            }
        }

        if (currentStrategy != null)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.HelpBox($"Tipo instanciado: {currentStrategy.GetType().Name}", MessageType.None);
            EditorGUI.indentLevel--;
        }
    }
}
#endif