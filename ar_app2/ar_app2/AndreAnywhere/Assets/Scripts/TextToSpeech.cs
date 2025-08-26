using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public static class TextToSpeech
{
    public static IEnumerator Speak(string text, AudioSource audioSource)
    {
        string apiKey = "___"; // api key removed for personal security :)

        string json = @"
        {
            ""input"": { ""text"": """ + text + @""" },
            ""voice"": {
                ""languageCode"": ""en-US"",
                ""name"": ""en-US-Neural2-D""
                },
            ""audioConfig"": {
                ""audioEncoding"": ""LINEAR16"",
                ""speakingRate"": 0.9,
                ""pitch"": -2.0,
                ""volumeGainDb"": 0.0
            }
        }";

        byte[] jsonBytes = Encoding.UTF8.GetBytes(json);

        UnityWebRequest req = new UnityWebRequest(
            "https://texttospeech.googleapis.com/v1/text:synthesize?key=" + apiKey,
            "POST"
        );

        req.uploadHandler = new UploadHandlerRaw(jsonBytes);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("TTS request failed: " + req.error);
            yield break;
        }

        string jsonResponse = req.downloadHandler.text;
        string base64Audio = ExtractBase64(jsonResponse);
        byte[] audioData = System.Convert.FromBase64String(base64Audio);

        AudioClip clip = WavUtility.ToAudioClip(audioData, "AndreTTS");

        if (clip == null)
        {
            Debug.LogError("Failed to decode audio into AudioClip.");
            yield break;
        }

        audioSource.clip = clip;
        audioSource.Play();
    }

    private static string ExtractBase64(string json)
    {
        int start = json.IndexOf("\"audioContent\":") + 17;
        int end = json.IndexOf("\"", start);
        return json.Substring(start, end - start).Replace("\\n", "").Trim();
    }
}
