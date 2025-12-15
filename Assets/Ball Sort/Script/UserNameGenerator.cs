using UnityEngine;

public class UserNameGenerator : MonoBehaviour
{
    private const string LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    private const int USERNAME_LENGTH = 10;

    private static System.Random random = new System.Random(); // Reuse one instance

    public static string GenerateRandomUserName()
    {
        char[] userName = new char[USERNAME_LENGTH];
        for (int i = 0; i < userName.Length; i++)
        {
            userName[i] = LETTERS[random.Next(LETTERS.Length)];
        }
        return "Player_" + new string(userName);
    }

    public static string GetUserName()
    {
        if (PlayerPrefs.HasKey("UserName"))
        {
            return PlayerPrefs.GetString("UserName");
        }

        string newUserName = GenerateRandomUserName();
        PlayerPrefs.SetString("UserName", newUserName);
        PlayerPrefs.Save();

        return newUserName;
    }
}
