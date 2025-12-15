using System;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;

public class LeaderBoard : MonoBehaviour
{
    public static LeaderBoard Instance;

    [Header("PlayFab Settings")]
    public string leaderboardName = "BubbleSortLeaderBoard";

    public event Action<bool> OnLoginComplete;
    public event Action<bool> OnScorePosted;
    public event Action<List<PlayerLeaderboardEntry>, DateTime?> OnLeaderboardReceived;
    public event Action<bool> OnDisplayNameSet;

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

    private void Start()
    {
        LoginWithDeviceID();
    }

    public void LoginWithDeviceID()
    {
        if (string.IsNullOrEmpty(PlayFabSettings.staticSettings.TitleId))
        {
            PlayFabSettings.staticSettings.TitleId = "1B18D0"; // Your PlayFab Title ID
        }

        string customId;
        if (PlayerPrefs.HasKey("PlayFabCustomId"))
        {
            customId = PlayerPrefs.GetString("PlayFabCustomId");
        }
        else
        {
            customId = Guid.NewGuid().ToString();
            PlayerPrefs.SetString("PlayFabCustomId", customId);
            PlayerPrefs.Save();
        }

        var request = new LoginWithCustomIDRequest
        {
            CustomId = customId,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        OnLoginComplete?.Invoke(true);

        // Ensure username
        string userName = UserNameGenerator.GetUserName();
        SetUserDisplayName(userName);

        // Post score if exists
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 0);
        if (currentLevel > 0)
        {
            PostHighScore(currentLevel);
        }
        GetHighScores(100);
    }

    private void OnLoginFailure(PlayFabError error)
    {
        OnLoginComplete?.Invoke(false);
    }

    public void PostHighScore(int score)
    {
        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate>
            {
                new StatisticUpdate { StatisticName = leaderboardName, Value = score }
            }
        };

        PlayFabClientAPI.UpdatePlayerStatistics(request,
            result =>
            {
                OnScorePosted?.Invoke(true);
                GetHighScores(100); // refresh after posting score
            },
            error =>
            {
                OnScorePosted?.Invoke(false);
            });
    }

    public void GetHighScores(int maxResults = 100)
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = leaderboardName,
            StartPosition = 0,
            MaxResultsCount = maxResults
        };

        PlayFabClientAPI.GetLeaderboard(request, OnGetLeaderboardSuccess, OnGetLeaderboardFailure);
    }

    private void OnGetLeaderboardSuccess(GetLeaderboardResult result)
    {
        OnLeaderboardReceived?.Invoke(result.Leaderboard, result.NextReset);
    }

    private void OnGetLeaderboardFailure(PlayFabError error)
    {
        OnLeaderboardReceived?.Invoke(null, null);
    }

    public void SetUserDisplayName(string displayName)
    {
        var request = new UpdateUserTitleDisplayNameRequest { DisplayName = displayName };

        PlayFabClientAPI.UpdateUserTitleDisplayName(request,
            result =>
            {
                OnDisplayNameSet?.Invoke(true);
                PlayerPrefs.SetString("UserName", result.DisplayName);
                PlayerPrefs.Save();
            },
            error =>
            {
                OnDisplayNameSet?.Invoke(false);
            });
    }
}
