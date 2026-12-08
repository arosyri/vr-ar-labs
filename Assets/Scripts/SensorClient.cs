using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class WeatherCurrent
{
    public string time;
    public float temperature_2m;
    public float wind_speed_10m;
}

[System.Serializable]
public class WeatherResponse
{
    public WeatherCurrent current;
}

public class SensorClient : MonoBehaviour
{
    public string url = "https://api.open-meteo.com/v1/forecast?latitude=35.0295&longitude=135.7556&current=temperature_2m,wind_speed_10m&timezone=Asia%2FTokyo";

    public TMP_Text temperatureText;
    public TMP_Text windText;
    public TMP_Text timeText;
    public TMP_Text netStatusText;
    public Button refreshButton;

    void Start()
    {
        refreshButton.onClick.AddListener(Refresh);
        Refresh();
    }

    public void Refresh()
    {
        StopAllCoroutines();
        StartCoroutine(GetSensors());
    }

    IEnumerator GetSensors()
    {
        SetStatus("loading...", Color.yellow);

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = 10;

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                SetStatus("error: " + request.error, Color.red);
                Debug.LogWarning("GET failed: " + request.error);
                yield break;
            }

            string json = request.downloadHandler.text;
            Debug.Log("GET answer: " + json);

            WeatherResponse data = JsonUtility.FromJson<WeatherResponse>(json);
            if (data == null || data.current == null)
            {
                SetStatus("error: bad data", Color.red);
                yield break;
            }
            Debug.Log("Request time: " + System.DateTime.Now);
            Debug.Log("Weather data time: " + data.current.time);
            temperatureText.text = "Temperature: " + data.current.temperature_2m.ToString("F1") + " °C";
            windText.text = "Wind: " + data.current.wind_speed_10m.ToString("F1") + " km/h";
            timeText.text = "Updated: " + data.current.time;
            SetStatus("OK", Color.green);
        }
    }

    void SetStatus(string text, Color color)
    {
        netStatusText.text = "Network: " + text;
        netStatusText.color = color;
    }
}