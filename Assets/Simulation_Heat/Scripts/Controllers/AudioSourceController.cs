using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSourceController : MonoBehaviour
{
    [HideInInspector] public AudioSource audioSource;
    [SerializeField] private TextMeshProUGUI currentTimeText;
    [SerializeField] private TextMeshProUGUI totalTimeText;
    [SerializeField] private Slider progressSlider;

    private bool isDraggingSlider = false;
    private bool wasPlayingBeforeDrag = false; // Track if audio was playing before dragging

    private void OnEnable()
    {
        if (AudioManager.instance != null)
        {
            audioSource = AudioManager.instance.activeAudioSource;
        }
        UpdateTotalTimeText();
    }

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            Debug.LogWarning("Start: No AudioSource from AudioManager, local: " + (audioSource != null ? audioSource.name : "null"));
        }

        if (progressSlider == null || currentTimeText == null || totalTimeText == null)
        {
            Debug.LogError("Start: Missing UI component!");
            return;
        }

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 100f;
        progressSlider.value = 0f;
        progressSlider.interactable = true;

        progressSlider.onValueChanged.RemoveAllListeners();
        progressSlider.onValueChanged.AddListener(OnSliderValueChanged);

        UpdateTotalTimeText();
    }

    void Update()
    {
        //if (AudioManager.instance.lastPlayedAudio == -99)
        //{
        //    progressSlider.interactable = false;
        //    currentTimeText.text = "00:00";
        //    totalTimeText.text = "00:00";
        //    progressSlider.value = 0f; // Reset slider to 0
        //                               //  isDraggingSlider = false;
        //}
        if (AudioManager.instance.IsStopAudio)
        {
            progressSlider.interactable = false;
            currentTimeText.text = "00:00";
            totalTimeText.text = "00:00";
            progressSlider.value = 0f; // Reset slider to 0
                                       //  isDraggingSlider = false;
        }
        else
        {
            progressSlider.interactable = true;
            if (audioSource == null || audioSource.clip == null)
            {
                if (AudioManager.instance != null && audioSource == null)
                {
                    audioSource = AudioManager.instance.activeAudioSource;
                    UpdateTotalTimeText();
                }
                return;
            }

            if (!isDraggingSlider)
            {
                UpdateProgressUI();
            }
        }
    }

    private void UpdateProgressUI()
    {
        float currentTime = audioSource.time;
        float totalTime = audioSource.clip.length;

        currentTimeText.text = FormatTime(currentTime);
        float progress = (currentTime / totalTime) * 100f;
        progressSlider.value = Mathf.Clamp(progress, 0f, 100f);
    }

    private void UpdateTotalTimeText()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            totalTimeText.text = "00:00";
            progressSlider.value = 0f;
        }
        else
        {
            totalTimeText.text = FormatTime(audioSource.clip.length);
        }
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    float newestTime = 0;
    public void OnSliderValueChanged(float value)
    {
        if (AudioManager.instance.IsStopAudio)
        {
            return; // Do nothing if no audio is selected
        }
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogWarning("Slider changed, but AudioSource or clip is null!");
            return;
        }

        float totalTime = audioSource.clip.length;
        float newTime = Mathf.Clamp((value / 100f) * totalTime, 0f, totalTime);
        newestTime = newTime;
        currentTimeText.text = FormatTime(newTime);

    }

    public void OnSliderDragStart()
    {
        if (AudioManager.instance.IsStopAudio)
        {
            return; // Do nothing if no audio is selected
        }
        if (audioSource == null || audioSource.clip == null) return;

        isDraggingSlider = true;
        wasPlayingBeforeDrag = audioSource.isPlaying; // Store the playing state
        if (wasPlayingBeforeDrag)
        {
            audioSource.Stop(); // Stop the audio immediately
            Debug.Log("Audio stopped due to slider drag start");
        }
    }

    public void OnSliderDragEnd()
    {
        if (AudioManager.instance.IsStopAudio)
        {
            return; // Do nothing if no audio is selected
        }
        if (audioSource == null || audioSource.clip == null) return;

        isDraggingSlider = false;
        audioSource.Play();

        audioSource.time = newestTime;
        UpdateProgressUI(); // Ensure UI syncs immediately
    }

    void OnDestroy()
    {
        if (progressSlider != null)
        {
            progressSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}