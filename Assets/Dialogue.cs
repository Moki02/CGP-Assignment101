using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string fileName = "dialogue"; // no extension
    private string[] lines;

    public float textSpeed = 0.05f;

    [Header("Dialogue Review UI")]
    public Transform reviewContent;
    public TextMeshProUGUI reviewTextPrefab;
    public ScrollRect reviewScrollRect;


    private int index;

    [Header("Character Images")]
    public Image rimuruImage;
    public Image shionImage;
    public Image benimaruImage;
    public Image shunaImage;

    public Color normalColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public Color speakingColor = Color.white;

    void Start()
    {
        textComponent.text = string.Empty;
        StartDialogue();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    void StartDialogue()
    {
    TextAsset textFile = Resources.Load<TextAsset>(fileName);
    lines = textFile.text.Split(new[] { '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

    index = 0;
    textComponent.text = string.Empty;
    HighlightSpeaker(lines[index]);
    StartCoroutine(TypeLine());
    }


    IEnumerator TypeLine()
    {
        HighlightSpeaker(lines[index]);
        textComponent.text = string.Empty;

        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }


        AddToReview(lines[index]);
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    void AddToReview(string newLine)
    {
        TextMeshProUGUI entry = Instantiate(reviewTextPrefab, reviewContent);
        entry.text = newLine;

        // Force Unity to update the layout before scrolling
        Canvas.ForceUpdateCanvases();

        // Scroll to bottom
        reviewScrollRect.verticalNormalizedPosition = 0f;

        // Optional small delay to smooth it out
        StartCoroutine(ScrollToBottomNextFrame());
    }
    IEnumerator ScrollToBottomNextFrame()
    {
    yield return null; // wait one frame for layout to update
    reviewScrollRect.verticalNormalizedPosition = 0f;
    }



    void HighlightSpeaker(string line)
    {

        rimuruImage.color = normalColor;
        shionImage.color = normalColor;
        benimaruImage.color = normalColor;
        shunaImage.color = normalColor;

        
        if (line.StartsWith("Rimuru:")) rimuruImage.color = speakingColor;
        else if (line.StartsWith("Shion:")) shionImage.color = speakingColor;
        else if (line.StartsWith("Benimaru:")) benimaruImage.color = speakingColor;
        else if (line.StartsWith("Shuna:")) shunaImage.color = speakingColor;
    }
}
