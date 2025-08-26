using UnityEngine;
using System.Collections;

public class AndreController : MonoBehaviour
{
    private AudioSource audioSource;
    private bool canBeTapped = true;
    public float tapCooldown = 2f; 

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.touchCount > 0 && canBeTapped)
        {
            Touch touch = Input.GetTouch(0);
            Ray ray = Camera.main.ScreenPointToRay(touch.position);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.CompareTag("Andre"))
                {
                    Debug.Log("Andre tapped!");
                    StartCoroutine(HandleTap());
                }
            }
        }
    }

    IEnumerator HandleTap()
    {
        canBeTapped = false;

        yield return SpeechToText.RecordAndTranscribe();

        string userText = SpeechToText.latestTranscript;
        Debug.Log("User said: " + userText);

        if (WeatherManager.IsWeatherQuery(userText))
        {
            Debug.Log("User asked about the weather!");

            yield return WeatherManager.GetWeatherInfo((weatherReply) =>
            {
                StartCoroutine(TextToSpeech.Speak("Yo boss, " + weatherReply, GetComponent<AudioSource>()));
            });

            canBeTapped = true;
            yield break;
        }

        yield return GPTClient.GetAndreReply(userText);

        string andreReply = GPTClient.latestReply;
        Debug.Log("Andre replied: " + andreReply);

        yield return TextToSpeech.Speak(andreReply, GetComponent<AudioSource>());

        canBeTapped = true;
    }


}
