using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeatLocalisation : MonoBehaviour
{
    [SerializeField] public TMP_FontAsset HindiFont;
    [SerializeField] public TMP_FontAsset GujratiFont;
    [SerializeField] public TMP_FontAsset EnglishFont;
    [SerializeField] public TMP_FontAsset OdiaFont;
    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Button[] LangButtons;
    public event Action OnLanguageChanged;
    public static HeatLocalisation instance;

    private void Awake()
    {
        instance = this;
    }

    public void UpdateLanguagetexts()
    {
        OnLanguageChanged?.Invoke();
    }

    // Class to hold translations for a single concept in English, Gujarati, and Hindi
    [Serializable]
    public class TranslationSet
    {
        public string English;
        public string Gujarati;
        public string Hindi;
        public char charForNextLine;
        public bool isNextLine;

        public TranslationSet(string english, string gujarati, string hindi, char nextLineChar = '\0', bool useNextLine = false)
        {
            English = english;
            Gujarati = gujarati;
            Hindi = hindi;
            charForNextLine = nextLineChar;
            isNextLine = useNextLine;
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

            if (isNextLine && charForNextLine != '\0')
            {
                return FormatWithNextLine(rawTranslation, charForNextLine);
            }
            return rawTranslation;
        }

        // Format the text by adding newlines after the specified character (except the first occurrence)
        private string FormatWithNextLine(string text, char nextLineChar)
        {
            if (string.IsNullOrEmpty(text)) return text;

            string[] segments = text.Split(nextLineChar);
            if (segments.Length <= 1) return text; // No splitting needed if char isn't found or only once

            System.Text.StringBuilder formattedText = new System.Text.StringBuilder();
            formattedText.Append(nextLineChar); // Keep the first character as is
            formattedText.Append(segments[1].Trim()); // Append first segment without leading/trailing spaces

            for (int i = 2; i < segments.Length; i++)
            {
                if (!string.IsNullOrEmpty(segments[i]))
                {
                    formattedText.Append("\n");
                    formattedText.Append(nextLineChar);
                    formattedText.Append(segments[i].Trim());
                }
            }

            return formattedText.ToString();
        }

        // Calculate similarity between two strings using Levenshtein Distance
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
    public List<TranslationSet> translationSets; // Serialized for Inspector
    public TMP_Text HeadingLangText;

    public void SetLanguage(int index)
    {
        if (index == 0)
        {
            activeLanguage = "English";
            HeadingLangText.font = EnglishFont;
            HeadingLangText.text = "English";
            AudioManager.instance.SetAudiosToEnglish();
            LangButtons[0].GetComponent<Image>().sprite = ButtonSprites[1];
            LangButtons[1].GetComponent<Image>().sprite = ButtonSprites[0];
        }
        else if (index == 1)
        {
            activeLanguage = "Gujarati";
            HeadingLangText.font = GujratiFont;
            HeadingLangText.text = "U]HZFTL";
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

    // Active language for translation (set in Inspector)
    public string activeLanguage = "English";

    void Start()
    {
        // No manual initialization since translationSets is set in Inspector
        List<TMP_Text> AllTexts = GetAllTMPTextsInScene();
        foreach (var t in AllTexts)
        {
            if (t.gameObject.name != "LanguageName" && t.gameObject.name != "TotalTimeText" && t.gameObject.name != "CurrentTimeText")
            {
                t.gameObject.AddComponent<GetTranslationsHeat>();
            }
        }
    }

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

    // Method to get translation from any input language to target language with similarity
    public string GetTranslation(string input, string targetLanguage, float similarityThreshold = 0.9f)
    {
        TranslationSet matchingSet = translationSets.FirstOrDefault(set => set.Contains(input, similarityThreshold));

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
                return input;
            }
        }

        Debug.LogWarning($"No translation found for input: '{input}' with {similarityThreshold * 100}% similarity.");
        return input;
    }
}