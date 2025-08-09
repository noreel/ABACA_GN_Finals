using Platformer;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerDataFetcher : MonoBehaviour
{
    [System.Serializable]
    public class PlayerData
    {
        public string playerName;
        public int playerHealth;
        public int score;
        public Vector3 playerPosition;
    }

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();

        if (health == null)
        {
            Debug.LogError("Health component is missing!");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SendUpdate();
        }
    }

    public void Start()
    {
        StartCoroutine(GetFromServer());
    }

    public void SendUpdate()
    {
        PlayerData data = new PlayerData
        {
            playerName = "PLAYA",
            playerHealth = health.currentHealth,
            score = health.currentScore,
            playerPosition = transform.position
        };

        string json = JsonUtility.ToJson(data);
        StartCoroutine(PostToServer(json));

    }

    IEnumerator GetFromServer()
    {
        string url = "https://localhost:7047/api/data";

        UnityWebRequest request = UnityWebRequest.Get(url);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.certificateHandler = new BypassCertificate();

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError ||
            request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Fetch Error: " + request.error);
        }
        else
        {
            string json = request.downloadHandler.text;
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log("Fetched Data: " + json);

            health.ApplyFetchedData(data.playerHealth, data.score);

            transform.position = data.playerPosition;
        }
    }


    IEnumerator PostToServer(string json)
    {
        string url = "https://localhost:7047/api/data";

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        request.certificateHandler = new BypassCertificate();

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError ||
            request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Upload Error: " + request.error);
        }
        else
        {
            Debug.Log("Data successfully sent to server!");
        }

    }

    class BypassCertificate : CertificateHandler
    {
        protected override bool ValidateCertificate(byte[] certificateData) => true;
    }
}

