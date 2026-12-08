using UnityEngine;
using UnityEngine.UI;

public class TimerUI : MonoBehaviour
{
    [SerializeField] Sprite[] numberSprites;
    [SerializeField] Image minTenImage;
    [SerializeField] Image minOneImage;
    [SerializeField] Image secTenImage;
    [SerializeField] Image secOneImage;
    [SerializeField] Timer time;

    private void Update()
    {
        UpdateTimer(time.time);
    }

    public void UpdateTimer(float time)
    {
        var (minTen, minOne, secTen, secOne) = GetTimeComponents(time);
        minTenImage.sprite = numberSprites[minTen];
        minOneImage.sprite = numberSprites[minOne];
        secTenImage.sprite = numberSprites[secTen];
        secOneImage.sprite = numberSprites[secOne];
    }

    (int minTen, int minOne, int secTen, int secOne) GetTimeComponents(float time)
    {
        int totalSeconds = Mathf.FloorToInt(time);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        int minTen = minutes / 10;
        int minOne = minutes % 10;
        int secTen = seconds / 10;
        int secOne = seconds % 10;
        return (minTen, minOne, secTen, secOne);
    }
}
