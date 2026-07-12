using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class LeaderBoardUI : MonoBehaviour
{
    public Transform contentParent;
    public GameObject playerItemPrefab;
    public TextMeshProUGUI timer;

    private Coroutine countdownRoutine;

    private void OnEnable()
    {
        if (LeaderBoard.Instance != null)
        {
            LeaderBoard.Instance.OnLeaderboardReceived += UpdateUI;
            LeaderBoard.Instance.OnLoginComplete += OnLoginFinished; // wait for login
        }
    }

    private void OnDisable()
    {
        if (LeaderBoard.Instance != null)
        {
            LeaderBoard.Instance.OnLeaderboardReceived -= UpdateUI;
            LeaderBoard.Instance.OnLoginComplete -= OnLoginFinished;
        }

        if (countdownRoutine != null)
        {
            StopCoroutine(countdownRoutine);
            countdownRoutine = null;
        }
    }

    private void OnLoginFinished(bool success)
    {
        if (success)
        {
            LeaderBoard.Instance.GetHighScores();
        }
        else
        {
            timer.text = "Login failed. Unable to fetch leaderboard.";
        }
    }

    private void UpdateUI(List<PlayFab.ClientModels.PlayerLeaderboardEntry> entries, DateTime? nextReset)
    {
        // Clear old
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // Populate new
        if (entries != null)
        {
            foreach (var item in entries)
            {
                GameObject playerItem = Instantiate(playerItemPrefab, contentParent, false);
                var leaderBoardContents = playerItem.GetComponent<PlayerItemUI>();
                if (leaderBoardContents != null)
                {
                    leaderBoardContents.rankText.text = (item.Position + 1).ToString();
                    if (item.DisplayName != null)
                    {
                        leaderBoardContents.playerNameText.text = item.DisplayName;
                    }
                    else
                    {
                        leaderBoardContents.playerNameText.text = "Player Name Does Not Exist";
                    }
                    leaderBoardContents.scoreText.text = item.StatValue.ToString();
                }
            }
        }

        // Start countdown if reset exists
        if (nextReset.HasValue)
        {
            if (countdownRoutine != null) StopCoroutine(countdownRoutine);
            countdownRoutine = StartCoroutine(UpdateCountdown(nextReset.Value));
        }
        else
        {
            timer.text = "No scheduled reset.";
        }
    }

    private System.Collections.IEnumerator UpdateCountdown(DateTime resetTimeUtc)
    {
        while (true)
        {
            TimeSpan remaining = resetTimeUtc - DateTime.UtcNow;
            if (remaining <= TimeSpan.Zero)
            {
                timer.text = "Leaderboard has just reset!";
                LeaderBoard.Instance.GetHighScores(); // refresh after reset
                countdownRoutine = null;
                yield break;
            }

            timer.text = "Ends in: " + string.Format("{0:D2}h:{1:D2}m:{2:D2}s",
                (int)remaining.TotalHours,
                remaining.Minutes,
                remaining.Seconds);

            yield return new WaitForSeconds(1f);
        }
    }
}
