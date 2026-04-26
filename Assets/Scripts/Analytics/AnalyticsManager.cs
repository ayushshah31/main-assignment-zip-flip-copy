using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class AnalyticsManager : MonoBehaviour
{
    [SerializeField] private string URL;

    private long _sessionID;

    // --- Basic Metrics ---
    public static int deaths = 0;
    public static int deathsByMonster = 0;
    public static int deathsByLava = 0;
    public static int keysCollected = 0;
    public static int coinsCollected = 0;
    public static bool bonusRoomEntered = false;
    public static bool exitReached = false;
    public static int websBroken = 0;
    public static float totalTimePlayed = 0f;
    public static int failedWebAttempts = 0;

    // --- Checkpoint Metric ---
    public static HashSet<string> checkpointsReached = new HashSet<string>();

    // --- Heatmap Position Lists ---
    public static List<string> deathPositions        = new List<string>();
    public static List<string> monsterDeathPositions = new List<string>();
    public static List<string> lavaDeathPositions    = new List<string>();
    public static List<string> keyPositions          = new List<string>();
    public static List<string> webBrokenPositions    = new List<string>();

    public static AnalyticsManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _sessionID = DateTime.Now.Ticks;
        }
        else { Destroy(gameObject); }
    }

    private void Update()
    {
        totalTimePlayed += Time.deltaTime;
    }

    public static string PosToString(Vector2 pos)
    {
        string level = UnityEngine.SceneManagement.SceneManager
                    .GetActiveScene().name;
        return level + ":" + 
            Mathf.Round(pos.x * 10f) / 10f + "," +
            Mathf.Round(pos.y * 10f) / 10f;
    }

    private string JoinList(List<string> list)
    {
        return list.Count > 0 ? string.Join("|", list) : "none";
    }

    public static string GetCheckpointString()
    {
        string[] levels = { "Level 0", "Level 1", "Level 2" };
        List<string> results = new List<string>();
        foreach (string level in levels)
            results.Add(checkpointsReached.Contains(level) ? "True" : "False");
        return string.Join(",", results);
    }

    public void Send()
    {
        StartCoroutine(Post(
            _sessionID.ToString(),
            deaths.ToString(),
            deathsByMonster.ToString(),
            deathsByLava.ToString(),
            keysCollected.ToString(),
            bonusRoomEntered.ToString(),
            exitReached.ToString(),
            failedWebAttempts.ToString(),
            websBroken.ToString(),
            ((int)totalTimePlayed).ToString(),
            coinsCollected.ToString(),
            JoinList(deathPositions),
            JoinList(monsterDeathPositions),
            JoinList(lavaDeathPositions),
            JoinList(keyPositions),
            JoinList(webBrokenPositions),
            GetCheckpointString()
        ));
    }

    private IEnumerator Post(
        string sessionID, string death, string monsterDeath, string lavaDeath,
        string keys, string bonusRoom, string exit, string webs, string timePlayed,
        string coins, string deathPos, string monsterPos, string lavaPos,
        string keyPos, string webPos, string failedWebs,
        string checkpoints)
    {
        WWWForm form = new WWWForm();
        form.AddField("entry.894721161",  sessionID);
        form.AddField("entry.408983757",  death);
        form.AddField("entry.435936738",  monsterDeath);
        form.AddField("entry.793170609",  lavaDeath);
        form.AddField("entry.834855420",  keys);
        form.AddField("entry.609389156",  bonusRoom);
        form.AddField("entry.1655095286", exit);
        form.AddField("entry.622626331",  webs);
        form.AddField("entry.1898619044", timePlayed);
        form.AddField("entry.1440376056", coins);
        form.AddField("entry.142958558",  deathPos);
        form.AddField("entry.557426857",  monsterPos);
        form.AddField("entry.1369994740", lavaPos);
        form.AddField("entry.1331053410", keyPos);
        form.AddField("entry.1512185754", webPos);
        form.AddField("entry.1116765527", failedWebs);
        form.AddField("entry.1280214844", checkpoints);

        using (UnityWebRequest www = UnityWebRequest.Post(URL, form))
        {
            yield return www.SendWebRequest();
            if (www.result != UnityWebRequest.Result.Success)
                Debug.Log("Analytics Error: " + www.error);
            else
                Debug.Log("Analytics sent!");
        }
    }

    public static void ResetMetrics()
    {
        deaths = 0;
        deathsByMonster = 0;
        deathsByLava = 0;
        keysCollected = 0;
        coinsCollected = 0;
        bonusRoomEntered = false;
        exitReached = false;
        websBroken = 0;
        totalTimePlayed = 0f;
        deathPositions.Clear();
        monsterDeathPositions.Clear();
        lavaDeathPositions.Clear();
        keyPositions.Clear();
        webBrokenPositions.Clear();
        failedWebAttempts = 0;
        checkpointsReached.Clear();
    }
}