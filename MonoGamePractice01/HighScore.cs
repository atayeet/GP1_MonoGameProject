using System;
using System.IO;

namespace BatysEscape;
class HighScore
{
    string fullPath;
    public int best;

    public HighScore()
    {
        // Oyunun .exe dosyasının yanında "SaveData" klasörü
        string directory = Path.Combine(AppContext.BaseDirectory, "SaveData");
        Directory.CreateDirectory(directory);

        fullPath = Path.Combine(directory, "highscore.txt");
        best = Load();
    }

    int Load()
    {
        if (File.Exists(fullPath))
        {
            string text = File.ReadAllText(fullPath);
            return int.Parse(text);
        }
        return 0;
    }

    public bool TrySave(int score)
    {
        if (score > best)
        {
            best = score;
            File.WriteAllText(fullPath, best.ToString());
            return true;
        }
        return false;
    }
}