using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ReportData
{
    public string userId;
    public string userName;
    public int score;
    public int errors;
    public float durationSeconds;
    public bool passed;
    public bool glasses;
    public bool gloves;
    public int torque;
    public bool robotAssembled;
    public float assemblyTime;
    public string timestamp;
}

[System.Serializable]
public class PostResponse
{
    public int id;
}

public class ReportClient : MonoBehaviour
{
    public string url = "https://jsonplaceholder.typicode.com/posts";

    public TMP_Text statusText;
    public Button retryButton;

    public RobotAssembly assembly;

    private string lastJson;

    void Start()
    {
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(Resend);
            retryButton.gameObject.SetActive(false);
        }
        if (statusText != null) statusText.text = "";
    }

    public void SendReport(SafetyWizard wizard)
    {
        ReportData data = new ReportData
        {
            userId = wizard.userId,
            userName = wizard.userName,
            score = wizard.score,
            errors = wizard.errors,
            durationSeconds = wizard.durationSeconds,
            passed = wizard.passed,
            glasses = wizard.form.savedGlasses,
            gloves = wizard.form.savedGloves,
            torque = wizard.form.savedTorque,
            robotAssembled = assembly != null && assembly.assembled,
            assemblyTime = assembly != null ? assembly.assemblyTime : 0f,
            timestamp = System.DateTime.UtcNow.ToString("o")
        };

        lastJson = JsonUtility.ToJson(data);
        Debug.Log("POST body: " + lastJson);

        StopAllCoroutines();
        StartCoroutine(Post(lastJson));
    }

    void Resend()
    {
        if (string.IsNullOrEmpty(lastJson)) return;
        StopAllCoroutines();
        StartCoroutine(Post(lastJson));
    }

    public void ResetStatus()
    {
        StopAllCoroutines();
        if (statusText != null) statusText.text = "";
        if (retryButton != null) retryButton.gameObject.SetActive(false);
    }

    IEnumerator Post(string json)
    {
        SetStatus("Sending report...", Color.yellow);
        if (retryButton != null) retryButton.gameObject.SetActive(false);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] body = Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 10;

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                SetStatus("Error: " + request.error, Color.red);
                if (retryButton != null) retryButton.gameObject.SetActive(true);
                Debug.LogWarning("POST failed: " + request.error);
                yield break;
            }

            string answer = request.downloadHandler.text;
            Debug.Log("POST answer (" + request.responseCode + "): " + answer);

            PostResponse response = JsonUtility.FromJson<PostResponse>(answer);
            SetStatus("Report sent (server id " + response.id + ")", Color.green);
        }
    }

    void SetStatus(string text, Color color)
    {
        if (statusText == null) return;
        statusText.text = text;
        statusText.color = color;
    }
}