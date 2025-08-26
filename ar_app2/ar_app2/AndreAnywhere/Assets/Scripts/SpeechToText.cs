using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public static class SpeechToText
{
    public static string latestTranscript = "";

    private static AudioClip recordedClip;
    private static string micDevice;

    public static IEnumerator RecordAndTranscribe()
    {
        Debug.Log("Starting microphone recording...");

#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
        {
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
            Debug.LogWarning("Microphone permission not granted. Requesting permission...");
            yield break;
        }
#endif

        micDevice = Microphone.devices.Length > 0 ? Microphone.devices[0] : null;

        if (micDevice == null)
        {
            Debug.LogError("No microphone detected!");
            yield break;
        }

        recordedClip = Microphone.Start(micDevice, false, 5, 16000);
        yield return new WaitForSeconds(5);
        Microphone.End(micDevice);

        Debug.Log("Microphone recording finished.");

        byte[] rawPcmData = WavUtility.GetRawPCM(recordedClip);
        Debug.Log("PCM byte length: " + rawPcmData.Length);

        string base64Audio = System.Convert.ToBase64String(rawPcmData);
        Debug.Log("Base64 string length: " + base64Audio.Length);

        yield return RequestTranscription(base64Audio);
    }

    private static IEnumerator RequestTranscription(string base64Audio)
    {
        Debug.Log("Sending audio to Google STT...");

        string jsonRequest = @"
        {
            ""config"": {
                ""encoding"": ""LINEAR16"",
                ""sampleRateHertz"": 16000,
                ""languageCode"": ""en-US""
            },
            ""audio"": {
                ""content"": """ + base64Audio + @"""
            }
        }";

        byte[] postData = Encoding.UTF8.GetBytes(jsonRequest);

        UnityWebRequest req = new UnityWebRequest(
            "https://speech.googleapis.com/v1/speech:recognize?key=", // api key removed for personal security :)
            "POST"
        );

        req.uploadHandler = new UploadHandlerRaw(postData);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Google STT request failed: " + req.error);
        }
        else
        {
            string jsonResponse = req.downloadHandler.text;
            latestTranscript = ParseTranscript(jsonResponse);
            Debug.Log("Transcribed text: " + latestTranscript);
        }
    }

    [System.Serializable]
    private class TranscriptAlt
    {
        public string transcript;
    }

    [System.Serializable]
    private class TranscriptResult
    {
        public TranscriptAlt[] alternatives;
    }

    [System.Serializable]
    private class GoogleSTTResponse
    {
        public TranscriptResult[] results;
    }

    private static string ParseTranscript(string json)
    {
        try
        {
            GoogleSTTResponse result = JsonUtility.FromJson<GoogleSTTResponse>(json);
            if (result.results.Length > 0 && result.results[0].alternatives.Length > 0)
            {
                return result.results[0].alternatives[0].transcript;
            }
        }
        catch
        {
            Debug.LogError("Failed to parse Google STT response.");
        }

        return "";
    }
}
