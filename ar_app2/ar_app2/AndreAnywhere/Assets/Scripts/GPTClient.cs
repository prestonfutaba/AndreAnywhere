using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public static class GPTClient
{
    public static string latestReply = "";
    private static List<(string role, string content)> history = new List<(string, string)>();
    private const int maxMessages = 20;

    public static IEnumerator GetAndreReply(string userText)
    {
        string apiUrl = "https://api.groq.com/openai/v1/chat/completions";
        string apiKey = "Bearer ___"; // api key removed for personal security :)

        history.Add(("user", userText));

        if (history.Count > maxMessages)
        {
            history.RemoveAt(1); 
        }

        StringBuilder jsonBuilder = new StringBuilder();
        jsonBuilder.Append("{");
        jsonBuilder.Append("\"model\": \"llama3-8b-8192\",");
        jsonBuilder.Append("\"messages\": [");

        jsonBuilder.Append("{\"role\": \"system\", \"content\": ");
        jsonBuilder.Append(JsonEscape("You are Andre, a confident and slightly pushy man who always opens with 'Yo boss, one question.' You ask people for money for charity."));
        jsonBuilder.Append("},");

        for (int i = 0; i < history.Count; i++)
        {
            var (role, content) = history[i];
            jsonBuilder.Append("{\"role\": \"").Append(role).Append("\", \"content\": ").Append(JsonEscape(content)).Append("}");
            if (i < history.Count - 1) jsonBuilder.Append(",");
        }

        jsonBuilder.Append("]}");

        string jsonBody = jsonBuilder.ToString();
        Debug.Log("Sending to Groq (" + history.Count + " messages stored, " + (maxMessages - history.Count) + " left):\n" + jsonBody);

        UnityWebRequest req = new UnityWebRequest(apiUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Authorization", apiKey);
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Groq request failed: " + req.error);
            latestReply = "[Andre didn’t say anything.]";
        }
        else
        {
            string response = req.downloadHandler.text;
            Debug.Log("Groq raw response: " + response);
            latestReply = ParseGroqResponse(response);
            Debug.Log("Andre replied: " + latestReply);

            history.Add(("assistant", latestReply));
        }
    }

    public static void ResetHistory()
    {
        history.Clear();
        Debug.Log("Andre’s memory was wiped.");
    }

    private static string ParseGroqResponse(string json)
    {
        try
        {
            int start = json.IndexOf("\"content\":\"") + 11;
            int end = json.IndexOf("\"", start);
            if (start > 10 && end > start)
                return json.Substring(start, end - start).Replace("\\n", "\n").Replace("\\\"", "\"");
        }
        catch
        {
            Debug.LogWarning("Failed to parse Groq response.");
        }
        return "[Parsing error]";
    }

    private static string JsonEscape(string value)
    {
        return "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r") + "\"";
    }
}
