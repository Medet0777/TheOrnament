using UnityEngine;
using UnityEditor;
using System.IO;

public class PlaceholderSpriteGenerator : EditorWindow
{
    [MenuItem("Tools/Generate Placeholder Sprites")]
    public static void Generate()
    {
        string spritePath = "Assets/Sprites";
        if (!Directory.Exists(spritePath))
            Directory.CreateDirectory(spritePath);

        // Card back - dark blue with diamond pattern
        CreateCardBack(spritePath);

        // 15 ornament placeholders with different colors and patterns
        Color[] colors = new Color[]
        {
            new Color(0.8f, 0.2f, 0.2f), // red
            new Color(0.2f, 0.6f, 0.2f), // green
            new Color(0.2f, 0.3f, 0.8f), // blue
            new Color(0.8f, 0.7f, 0.1f), // yellow
            new Color(0.7f, 0.3f, 0.7f), // purple
            new Color(0.9f, 0.5f, 0.1f), // orange
            new Color(0.1f, 0.7f, 0.7f), // teal
            new Color(0.8f, 0.4f, 0.5f), // pink
            new Color(0.4f, 0.3f, 0.2f), // brown
            new Color(0.5f, 0.5f, 0.8f), // lavender
            new Color(0.2f, 0.5f, 0.4f), // dark teal
            new Color(0.9f, 0.3f, 0.5f), // magenta
            new Color(0.6f, 0.7f, 0.2f), // lime
            new Color(0.3f, 0.3f, 0.6f), // navy
            new Color(0.7f, 0.5f, 0.3f), // tan
        };

        string[] patternNames = {
            "cross", "diamond", "circle", "star4", "triangle",
            "hlines", "vlines", "checker", "ring", "plus",
            "zigzag", "dots", "square", "arrow", "wave"
        };

        for (int i = 0; i < 15; i++)
        {
            CreateOrnament(spritePath, i, colors[i], patternNames[i]);
        }

        AssetDatabase.Refresh();

        // Set all sprites to Sprite type with consistent Pixels Per Unit
        string[] allSprites = Directory.GetFiles(spritePath, "*.png");
        foreach (string file in allSprites)
        {
            string assetPath = file.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 256; // 256px texture = 1 unit in world
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
        }

        Debug.Log("Placeholder sprites generated and configured in Assets/Sprites/");
    }

    static void CreateCardBack(string path)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color bg = new Color(0.15f, 0.15f, 0.35f);
        Color accent = new Color(0.3f, 0.3f, 0.6f);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                // Border
                if (x < 4 || x >= size - 4 || y < 4 || y >= size - 4)
                {
                    tex.SetPixel(x, y, accent);
                    continue;
                }

                // Diamond pattern
                int cx = Mathf.Abs(x - size / 2);
                int cy = Mathf.Abs(y - size / 2);
                if ((cx + cy) % 40 < 3)
                    tex.SetPixel(x, y, accent);
                else
                    tex.SetPixel(x, y, bg);
            }
        }

        tex.Apply();
        byte[] png = tex.EncodeToPNG();
        File.WriteAllBytes(Path.Combine(path, "card_back.png"), png);
        Object.DestroyImmediate(tex);
    }

    static void CreateOrnament(string path, int index, Color color, string pattern)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color bg = new Color(0.95f, 0.92f, 0.85f); // warm white background
        Color border = new Color(color.r * 0.6f, color.g * 0.6f, color.b * 0.6f);

        // Fill background
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, bg);

        // Draw border (rounded rect feel)
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (x < 6 || x >= size - 6 || y < 6 || y >= size - 6)
                    tex.SetPixel(x, y, border);
            }
        }

        // Draw pattern in center
        int center = size / 2;
        for (int x = 20; x < size - 20; x++)
        {
            for (int y = 20; y < size - 20; y++)
            {
                bool draw = false;
                int dx = x - center;
                int dy = y - center;
                int adx = Mathf.Abs(dx);
                int ady = Mathf.Abs(dy);

                switch (pattern)
                {
                    case "cross":
                        draw = (adx < 15 && ady < 80) || (ady < 15 && adx < 80);
                        break;
                    case "diamond":
                        draw = (adx + ady < 70) && (adx + ady > 50);
                        break;
                    case "circle":
                        int dist = dx * dx + dy * dy;
                        draw = dist < 5000 && dist > 3500;
                        break;
                    case "star4":
                        draw = (adx < 12 || ady < 12) && (adx + ady < 80);
                        break;
                    case "triangle":
                        draw = (dy > -60 && dy < 60) && (adx < (dy + 70) / 2) && (adx > (dy + 50) / 2);
                        break;
                    case "hlines":
                        draw = (ady % 25 < 8) && adx < 80;
                        break;
                    case "vlines":
                        draw = (adx % 25 < 8) && ady < 80;
                        break;
                    case "checker":
                        draw = ((x / 30 + y / 30) % 2 == 0) && adx < 80 && ady < 80;
                        break;
                    case "ring":
                        int d = dx * dx + dy * dy;
                        draw = (d < 6400 && d > 4900) || (d < 2500 && d > 1600);
                        break;
                    case "plus":
                        draw = (adx < 20 && ady < 70) || (ady < 20 && adx < 70)
                            || (adx < 60 && ady < 60 && adx > 40 && ady < 20)
                            || (ady < 60 && adx < 60 && ady > 40 && adx < 20);
                        break;
                    case "zigzag":
                        draw = Mathf.Abs(dy - (int)(30 * Mathf.Sin(x * 0.08f))) < 10 && adx < 90;
                        break;
                    case "dots":
                        draw = ((dx % 35) * (dx % 35) + (dy % 35) * (dy % 35)) < 100 && adx < 90 && ady < 90;
                        break;
                    case "square":
                        draw = (adx < 70 && ady < 70) && (adx > 50 || ady > 50);
                        break;
                    case "arrow":
                        draw = (adx < 10 && dy > -70 && dy < 50)
                            || (dy > 30 && adx < (dy - 30) && adx < 40);
                        break;
                    case "wave":
                        draw = Mathf.Abs(dy - (int)(25 * Mathf.Sin(x * 0.05f))) < 8 && adx < 100;
                        draw |= Mathf.Abs(dy - 30 - (int)(25 * Mathf.Sin(x * 0.05f))) < 8 && adx < 100;
                        break;
                }

                if (draw)
                    tex.SetPixel(x, y, color);
            }
        }

        // Number in corner for easy identification
        tex.Apply();
        byte[] png = tex.EncodeToPNG();
        File.WriteAllBytes(Path.Combine(path, $"ornament_{index:D2}.png"), png);
        Object.DestroyImmediate(tex);
    }
}
