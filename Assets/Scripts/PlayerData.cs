using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static string PlayerName = "";
    public static bool Started = false;

    void OnGUI()
    {
        if (Started)
            return;

        float x = Screen.width / 2f - 150;
        float y = Screen.height / 2f - 100;

        GUI.Box(new Rect(x, y, 300, 200), "Breakout");

        GUI.Label(new Rect(x + 30, y + 35, 240, 25),
            "Enter your name:");

        PlayerName = GUI.TextField(
            new Rect(x + 30, y + 65, 240, 30),
            PlayerName, 25);

        if (GUI.Button(new Rect(x + 30, y + 115, 240, 40), "Start"))
        {
            if (PlayerName.Trim() != "")
                Started = true;
        }
    }
}