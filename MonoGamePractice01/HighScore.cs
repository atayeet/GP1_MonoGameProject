using System;
using System.IO;

namespace BatysEscape;
// Loads and persists the player's best score to a local text file.
class HighScore
{
    string fullPath;
    public int best;

    public HighScore()
    {
        // Store save file under SaveData/highscore.txt next to the executable
        string directory = Path.Combine(AppContext.BaseDirectory, "SaveData");
        Directory.CreateDirectory(directory);

        fullPath = Path.Combine(directory, "highscore.txt");
        best = Load();
    }

    // Reads the saved high score from disk, or returns 0 if none exists yet.
    int Load()
    {
        if (File.Exists(fullPath))
        {
            string text = File.ReadAllText(fullPath);
            return int.Parse(text);
        }
        return 0;
    }

    // Saves the score if it beats the current record; returns true on a new record.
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