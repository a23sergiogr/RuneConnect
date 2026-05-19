using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SpellFactory
{
    public static ISpellCommand CreateSpell(List<int> pattern)
    {
        if (pattern == null || pattern.Count == 0) return null;

        List<int> sortedPattern = pattern.OrderBy(p => p).ToList();

        string relativeKey = ConverToRelativeKey(sortedPattern);

        Debug.Log($"[Fábrica] Patrón original: {string.Join(",", pattern)} -> Clave Relativa: {relativeKey}");

        switch (relativeKey)
        {
            case "(0,0);(1,0);(2,0)":
                return new MagicArrow();
            case "(0,0);(-1,1);(0,1);(1,1);(0,2)": 
                return new Heal(healAmount: 10); 
            default:
                Debug.LogWarning($"[Fábrica] La forma '{relativeKey}' no corresponde a ningún hechizo.");
                return null;
        }
    }


    private static string ConverToRelativeKey(List<int> sortedPattern)
    {
        List<string> relativeCoordinates = new List<string>();
        int originX = sortedPattern[0] % 4;
        int originY = sortedPattern[0] / 4;

        foreach (int point in sortedPattern)
        {
            int currentX = point % 4;
            int currentY = point / 4;

            int relX = currentX - originX;
            int relY = currentY - originY;

            relativeCoordinates.Add($"({relX},{relY})");
        }

        return string.Join(";", relativeCoordinates);
    }
}