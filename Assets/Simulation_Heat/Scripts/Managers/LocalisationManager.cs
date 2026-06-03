using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using System;

public class LocalisationManager : MonoBehaviour
{
    [SerializeField] public TMP_FontAsset HindiFont;
    [SerializeField] public TMP_FontAsset GujratiFont;
    [SerializeField] public TMP_FontAsset EnglishFont;
    [SerializeField] public TMP_FontAsset OdiaFont;
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Button[] LangButtons;
    public string ActiveLanguage;
    public event Action OnLanguageChanged;
    public static LocalisationManager instance;


    public GameObject[] instructionText;

    private void Awake()
    {
        instance = this;
    }

    public void UpdateLanguagetexts()
    {
        OnLanguageChanged?.Invoke();
    }

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string url = Application.absoluteURL;
        Dictionary<string, string> parameters = GetQueryParameters(url);
        string displayText = "";

        if (parameters.ContainsKey("lang"))
        {
            string langValue = parameters["lang"].ToLower(); // Case-insensitive comparison
            if (langValue == "english")
            {
                displayText = "Language: english";
                SetLang("english"); // Call the method with "english"
            }
            else if (langValue == "gujrati")
            {
                displayText = "Language: gujrati";
                SetLang("gujrati"); // Call the method with "gujrati"
            }
            else
            {
                displayText = "Invalid language. Use 'english' or 'gujrati'.";
            }
        }
        else
        {
            displayText = "No 'lang' parameter found.";
        }

#else

#endif

        //AddTranslationsManually();
        List<TMP_Text> AllTexts = GetAllTMPTextsInScene();
        foreach (var t in AllTexts)
        {
            if (t.gameObject.name != "LanguageName" && t.gameObject.name != "TotalTimeText" &&
                t.gameObject.name != "CurrentTimeText" && t.gameObject.name != "Value" && t.gameObject.name != "remove")
            {
                t.gameObject.AddComponent<GetTranslation>();
            }
        }
    }
    

    void SetLang(string language)
    {
        if(language == "gujrati")
        {
            Invoke(nameof(SetGujratiAsLang), 1);
        }
        else
        {
            Invoke(nameof(SetEnglishAsLang), 1);
        }
    }

    void SetGujratiAsLang()
    {
        SetLanguage(1);
        foreach(var obj in instructionText)
        {
            obj.SetActive(true);
        }
    }
    void SetEnglishAsLang()
    {
        SetLanguage(0);
        foreach (var obj in instructionText)
        {
            obj.SetActive(false);
        }
    }
    Dictionary<string, string> GetQueryParameters(string url)
    {
        Dictionary<string, string> parameters = new Dictionary<string, string>();
        int queryStart = url.IndexOf('?');
        if (queryStart != -1)
        {
            string query = url.Substring(queryStart + 1);
            string[] pairs = query.Split('&');
            foreach (string pair in pairs)
            {
                string[] keyValue = pair.Split('=');
                if (keyValue.Length == 2)
                {
                    parameters[keyValue[0]] = keyValue[1];
                }
            }
        }
        return parameters;
    }

    [Serializable]
    public class TranslationSet
    {
        public string English;
        public string Gujarati;
        public string Hindi;
        public char[] charsForNextLine; // Array of characters that trigger a newline before them
        public bool isNextLine;
        public bool includeFirstOccurrence; // New field to control newline before first occurrence

        public TranslationSet(string english, string gujarati, string hindi, char[] nextLineChars = null,
            bool useNextLine = false, bool includeFirstOccurrence = false)
        {
            English = english;
            Gujarati = gujarati;
            Hindi = hindi;
            charsForNextLine = nextLineChars ?? new char[0]; // Default to empty array if null
            isNextLine = useNextLine;
            this.includeFirstOccurrence = includeFirstOccurrence;
        }

        public TranslationSet()
        {
        }

        // Check if the set contains the input string with at least 90% similarity
        public bool Contains(string input, float similarityThreshold = 0.9f)
        {
            return GetSimilarity(English, input) >= similarityThreshold ||
                   GetSimilarity(Gujarati, input) >= similarityThreshold ||
                   GetSimilarity(Hindi, input) >= similarityThreshold;
        }

        // Get the translation for the specified language with next-line formatting
        public string GetTranslation(string targetLanguage)
        {
            string rawTranslation;
            switch (targetLanguage.ToLower())
            {
                case "english": rawTranslation = English; break;
                case "gujarati": rawTranslation = Gujarati; break;
                case "hindi": rawTranslation = Hindi; break;
                default: return null;
            }

            if (isNextLine && charsForNextLine.Length > 0)
            {
                return FormatWithNextLine(rawTranslation, charsForNextLine);
            }
            return rawTranslation;
        }

        // Format the text by adding newlines before any of the specified characters
        private string FormatWithNextLine(string text, char[] nextLineChars)
        {
            if (string.IsNullOrEmpty(text) || nextLineChars.Length == 0) return text;

            List<char> textChars = text.ToCharArray().ToList();
            System.Text.StringBuilder formattedText = new System.Text.StringBuilder();

            bool addNewlineBefore = includeFirstOccurrence; // Start with includeFirstOccurrence value
            for (int i = 0; i < textChars.Count; i++)
            {
                char currentChar = textChars[i];

                if (nextLineChars.Contains(currentChar))
                {
                    if (addNewlineBefore)
                    {
                        formattedText.Append("\n"); // Add newline before the character
                    }
                    else
                    {
                        addNewlineBefore = true; // For subsequent occurrences, add newline
                    }
                }

                formattedText.Append(currentChar);
            }

            return formattedText.ToString().Trim(); // Trim to remove excess whitespace
        }

        // Calculate similarity between two strings using a simple percentage match
        private float GetSimilarity(string source, string target)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target)) return 0f;
            int distance = ComputeLevenshteinDistance(source, target);
            float maxLength = Mathf.Max(source.Length, target.Length);
            return 1f - (distance / maxLength); // Similarity as a percentage (1 = identical, 0 = completely different)
        }

        // Levenshtein Distance calculation
        private int ComputeLevenshteinDistance(string s, string t)
        {
            int[,] d = new int[s.Length + 1, t.Length + 1];
            for (int i = 0; i <= s.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= t.Length; j++) d[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = (s[i - 1] == t[j - 1]) ? 0 : 1;
                    d[i, j] = Mathf.Min(
                        d[i - 1, j] + 1, // Deletion
                        d[i, j - 1] + 1, // Insertion
                        d[i - 1, j - 1] + cost // Substitution
                    );
                }
            }
            return d[s.Length, t.Length];
        }
    }

    public TMP_Text HeadingLangText;
    public GameObject arrowImage;
    public GameObject OnCustomDropDown1;
    int i = 0;
    public void  OnCustomDropDown()
    {
        if( i == 0) {
            OnCustomDropDown1.SetActive(true);
            arrowImage.transform.localScale = new Vector3(1, -1, 1);
            i = 1;
        }

        else
        {
            OnCustomDropDown1.SetActive(false);
            arrowImage.transform.localScale = new Vector3(1, 1, 1);
            i = 0;
        }
    }
    public void SetLanguage(int index)
    {
        arrowImage.transform.localScale = new Vector3(1, 1, 1);

        if (index == 0)
        {
            ActiveLanguage = "English";
            HeadingLangText.font = EnglishFont;
            HeadingLangText.fontSize = 18;
            HeadingLangText.text = "English";
            HeadingLangText.fontStyle = FontStyles.Normal;
            AudioManager.instance.SetAudiosToEnglish();
            LangButtons[0].GetComponent<Image>().sprite = ButtonSprites[1];
            LangButtons[1].GetComponent<Image>().sprite = ButtonSprites[0];
        }
        else if (index == 1)
        {
            ActiveLanguage = "Gujarati";
            HeadingLangText.font = GujratiFont;
            HeadingLangText.fontStyle = FontStyles.Bold;
            HeadingLangText.text = "U]HZFTL";
            HeadingLangText.fontSize = 18;
            AudioManager.instance.SetAudiosToGujarati();
            LangButtons[0].GetComponent<Image>().sprite = ButtonSprites[0];
            LangButtons[1].GetComponent<Image>().sprite = ButtonSprites[1];
        }
        else if (index == 2)
        {
            // Add Hindi logic here if needed
        }
        OnLanguageChanged?.Invoke();
    }

    public List<TranslationSet> translationSets;


    public List<TMP_Text> GetAllTMPTextsInScene()
    {
        List<TMP_Text> tmpTexts = new List<TMP_Text>();
        GameObject[] allObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject obj in allObjects)
        {
            TMP_Text[] textsInObject = obj.GetComponentsInChildren<TMP_Text>(true);
            tmpTexts.AddRange(textsInObject);
        }
        return tmpTexts;
    }
    [SerializeField] private GameObject feedbackObject; // Assign in Inspector
    public string[] observationTexts = new string[]
   {
        "Thermocol is an insulator.\nIt does not allow current to pass through it, so the bulb does not glow.", // Thermocol Plate
        "Jute is a poor conductor of electricity.\nHence, it does not allow current to pass through it and the bulb does not glow.", // Jute string
        "A butter knife, being metal, is a good conductor.\nIt allows current to pass through, so the bulb glows.", // Butter knife
        "Copper wire is an excellent conductor.\nIt allows current to flow easily, causing the bulb to glow.", // Copper Wire
        "Wooden cork is an insulator.\nIt prevents current from flowing, so the bulb remains off.", // Wooden cork
        "Gold is a highly conductive metal.\nIt allows current to pass through, lighting the bulb.", // Gold Coin
        "Rubber is a strong insulator.\nIt blocks current flow, so the bulb does not glow.", // Rubber ball
        "Graphite is a conductor.\nIt allows current to pass through, making the bulb glow.", // Graphite pencil
        "Paper straw is an insulator.\nIt does not conduct electricity, so the bulb stays off." // Paper straw
   };

    // Method to get translation from any input language to target language with similarity
    public string GetTranslation(string input, string targetLanguage, float similarityThreshold = 0.9f)
    {
        GameObject feedbackObject = GameObject.Find("feedback");
        // Find the translation set that contains the input string with at least 90% similarity
        float passedSimilarity = similarityThreshold;
        if (input.Contains("Correct") || input.Contains("Incorrect") || observationTexts.Contains(input)   || input.Contains(";FR]\\") || input.Contains("BM8]\\"))
        {
            passedSimilarity = 1;
        }
        else if (feedbackObject != null && IsInputRelatedToFeedback(input, feedbackObject))
        {
            passedSimilarity = 1f;
        }
        TranslationSet matchingSet = translationSets.FirstOrDefault(set => set.Contains(input, passedSimilarity));
        if (matchingSet != null)
        {
            string result = matchingSet.GetTranslation(targetLanguage);
            if (result != null)
            {
                return result;
            }
            else
            {
                Debug.LogWarning($"Target language '{targetLanguage}' not supported.");
                return input; // Return input if target language is invalid
            }
        }

        //Debug.LogWarning($"No translation found for input: '{input}' with {similarityThreshold * 100}% similarity.");
        return input; // Return input if no match found
    }
    private bool IsInputRelatedToFeedback(string input, GameObject feedbackObject)
    {
        var textComponent = feedbackObject.GetComponentInChildren<TMPro.TMP_Text>();
        return textComponent != null && input == textComponent.text;
    }
}
