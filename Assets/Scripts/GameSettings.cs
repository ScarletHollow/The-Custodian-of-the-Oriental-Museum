using UnityEngine;


public enum ColorMode 
{ 
    Normal,         
    HighContrast,   
    Protanopia,     
    Tritanopia     
}

public enum AgeMode { Normal, Child, Elderly }

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance { get; private set; }

    [Header("SETTINGS")]
    public float masterVolume = 1.0f;
    public AgeMode currentAgeMode = AgeMode.Normal;
    public ColorMode currentColorMode = ColorMode.Normal;

    [Header("MATERIALS TO CHANGE COLORS")]
    public Material matChina;    
    public Material matJapan;    
    public Material matEgypt;    
    public Material matEntrance; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            
            ApplyColorSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

   
    public void SetColorMode(int index)
    {
        currentColorMode = (ColorMode)index;
        ApplyColorSettings();
    }

    void ApplyColorSettings()
    {
        
        if (matChina == null || matJapan == null || matEgypt == null || matEntrance == null) return;

        switch (currentColorMode)
        {
            
            case ColorMode.Normal:
                matChina.color = new Color(1f, 0.92f, 0.016f); 
                matJapan.color = new Color(0.0f, 1.0f, 0.0f);  
                matEgypt.color = new Color(1f, 0.0f, 0.0f);    
                matEntrance.color = new Color(0.9f, 0.85f, 0.7f); 
                break;

            case ColorMode.HighContrast:
                matChina.color = Color.red;           
                matEgypt.color = Color.black;        
                matEntrance.color = Color.cyan;       
                matJapan.color = new Color(1.0f, 0.7f, 0.8f); 
                break;


            case ColorMode.Protanopia:
                matChina.color = new Color(0.0f, 0.3f, 1.0f); 
                matJapan.color = new Color(1.0f, 0.8f, 0.0f); 
                matEgypt.color = Color.white;                 
                matEntrance.color = new Color(0.2f, 0.2f, 0.2f); 
                break;


            case ColorMode.Tritanopia:
                matChina.color = new Color(0.8f, 0.1f, 0.1f); 
                matJapan.color = new Color(0.0f, 0.8f, 0.8f); 
                matEgypt.color = new Color(1.0f, 0.5f, 0.8f); 
                matEntrance.color = Color.gray;               
                break;
        }
    }


    public void SetVolume(float value)
    {
        masterVolume = value;
        AudioListener.volume = masterVolume;
    }

    public void SetAgeMode(int modeIndex)
        {
            currentAgeMode = (AgeMode)modeIndex;
            
            // 1. Update Player
            #if UNITY_6000_0_OR_NEWER
                var player = FindFirstObjectByType<SimplePlayerController>();
            #else
                var player = FindObjectOfType<SimplePlayerController>();
            #endif

            if (player != null) player.ApplyAgeMode(currentAgeMode);

            // 2. Update All Agents
            #if UNITY_6000_0_OR_NEWER
                var agents = FindObjectsByType<SimpleSteering>(FindObjectsSortMode.None);
            #else
                var agents = FindObjectsOfType<SimpleSteering>();
            #endif

            foreach (var agent in agents)
            {
                agent.ApplyAgeMode(currentAgeMode);
            }
        }
}