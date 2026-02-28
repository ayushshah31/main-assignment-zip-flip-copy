using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class AnalyticsManager : MonoBehaviour
{
    [SerializeField] private string URL;

    private long _sessionID;

    // --- Level 1 Metrics ---
    public static int deaths = 0;
    public static int deathsByMonster = 0;
    public static int deathsByLava = 0;
    public static int keysCollected = 0;
    public static bool bonusRoomEntered = false;
    public static bool exitReached = false;
    public static int websBroken = 0;
    public static float totalTimePlayed = 0f;

    public static AnalyticsManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _sessionID = DateTime.Now.Ticks;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        totalTimePlayed += Time.deltaTime;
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
            websBroken.ToString(),
            ((int)totalTimePlayed).ToString()
        ));
    }

    private IEnumerator Post(string sessionID, string death, string monsterDeath, string lavaDeath,
        string keys, string bonusRoom, string exit, string webs, string timePlayed)
    {
        WWWForm form = new WWWForm();
        // Replace the empty strings with your entry IDs in Part 3
        form.AddField("entry.894721161", sessionID);
        form.AddField("entry.408983757", death);
        form.AddField("entry.435936738", monsterDeath);
        form.AddField("entry.793170609", lavaDeath);
        form.AddField("entry.834855420", keys);
        form.AddField("entry.609389156", bonusRoom);
        form.AddField("entry.1655095286", exit);
        form.AddField("entry.622626331", webs);
        form.AddField("entry.1898619044", timePlayed);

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
        bonusRoomEntered = false;
        exitReached = false;
        websBroken = 0;
        totalTimePlayed = 0f;
    }
}