using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public sealed class AudioSettingsController : MonoBehaviour
{
    public Slider musicSlider, sfxSlider, sensitivitySlider;
    public Text musicValue, sfxValue, sensitivityValue;
    public bool mainMenu;
    public static float LookSensitivity { get; private set; } = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadLook() => LookSensitivity = PlayerPrefs.GetFloat("LookSensitivity", 1f);

    private static AudioSource music, ambience;

    public static void PlayEffect(AudioClip clip)
    {
        ambience.PlayOneShot(clip);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartBackground()
    {
        if (music && ambience) 
            return;

        var root = new GameObject("Background Audio");
        DontDestroyOnLoad(root);
        music = CreateLoop(root, "Glade/StoneCircle", PlayerPrefs.GetFloat("musicVolume", 1f));
        ambience = CreateLoop(root, "Glade/WoodlandBrook", PlayerPrefs.GetFloat("sfxVolume", 1f));
    }

    private static AudioSource CreateLoop(GameObject root, string path, float volume)
    {
        var clip = Resources.Load<AudioClip>(path);
        if (!clip)
        {
            Debug.LogError($"Missing background audio: {path}");
            return null;
        }
        var source = root.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.loop = true;
        source.clip = clip;
        source.volume = Mathf.Clamp01(volume);
        source.Play();
        return source;
    }

    void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("musicVolume", 1f));
        sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("sfxVolume", 1f));
        sensitivitySlider.SetValueWithoutNotify(LookSensitivity);
        musicSlider.onValueChanged.AddListener(Change);
        sfxSlider.onValueChanged.AddListener(Change);
        sensitivitySlider.onValueChanged.AddListener(Change);
        Refresh();
    }

    void Change(float value)
    {
        LookSensitivity = sensitivitySlider.value;
        PlayerPrefs.SetFloat("LookSensitivity", LookSensitivity);
        PlayerPrefs.SetFloat("musicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("sfxVolume", sfxSlider.value);
        Refresh();
    }

    void Refresh()
    {
        if (music) 
            music.volume = musicSlider.value;
        if (ambience) 
            ambience.volume = sfxSlider.value;
        musicValue.text = Mathf.RoundToInt(musicSlider.value * 100) + "%";
        sfxValue.text = Mathf.RoundToInt(sfxSlider.value * 100) + "%";
        sensitivityValue.text = Mathf.RoundToInt(sensitivitySlider.value * 100) + "%";
    }

    void Update()
    {
        if (mainMenu && InputSystem.actions["Player/Pause"].WasPressedThisFrame())
            gameObject.SetActive(false);
    }

    void OnDisable()
    {
        musicSlider.onValueChanged.RemoveListener(Change);
        sfxSlider.onValueChanged.RemoveListener(Change);
        sensitivitySlider.onValueChanged.RemoveListener(Change);
        PlayerPrefs.Save();
    }
}
