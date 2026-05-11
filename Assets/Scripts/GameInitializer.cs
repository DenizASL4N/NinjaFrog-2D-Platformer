using UnityEngine;

public class GameInitializer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnGameStart()
    {
        
        PlayerPrefs.DeleteAll();

        
        Debug.Log("Oyun Başlatıldı: Hafıza Temizlendi. 🗑️");
    }
}