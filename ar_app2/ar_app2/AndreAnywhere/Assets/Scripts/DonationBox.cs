using UnityEngine;
using System.Collections;


public class DonationBox : MonoBehaviour
{
    private Renderer rend;
    public ParticleSystem sparkleEffect;
    public Color highlightColor = Color.yellow;
    private Color originalColor;
    private bool canBeTapped = true;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    void Update()
    {
        if (Input.touchCount > 0 && canBeTapped)
        {
            Touch touch = Input.GetTouch(0);
            Ray ray = Camera.main.ScreenPointToRay(touch.position);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("Donation box tapped!");
                    StartCoroutine(HandleDonation());
                }
            }
        }
    }

    private IEnumerator HandleDonation()
    {
        canBeTapped = false;

        string[] thankYouLines = {
            "Yo boss, thanks for supporting a good cause!",
            "Much appreciated, boss!",
            "You're a real one, boss!",
            "That donation's gonna do wonders, boss!"
        };
        string randomLine = thankYouLines[Random.Range(0, thankYouLines.Length)];
        yield return TextToSpeech.Speak(randomLine, Object.FindFirstObjectByType<AndreController>().GetComponent<AudioSource>());

        HighlightDonation();

        if (sparkleEffect != null)
        {
            sparkleEffect.Play();
        }

        yield return new WaitForSeconds(1.0f);

        canBeTapped = true;
    }

    private void HighlightDonation()
    {
        rend.material.color = highlightColor;
        Invoke(nameof(ResetColor), 1.0f); 
    }

    private void ResetColor()
    {
        rend.material.color = originalColor;
    }
}
