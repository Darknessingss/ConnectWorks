using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GoldNotification : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private Text label;
    private int total;

    public void Show(int amount)
    {
        total += amount;
        label.text = $"+{total}   золота";
        StopAllCoroutines();
        StartCoroutine(Slide());
    }

    private IEnumerator Slide()
    {
        panel.gameObject.SetActive(true);
        for (float time = 0; time < 2.4f; time += Time.unscaledDeltaTime)
        {
            float visible = Mathf.Min(time / 0.2f, (2.4f - time) / 0.3f);
            float x = Mathf.SmoothStep(170, -180, visible);
            panel.anchoredPosition = new Vector2(x, 100);
            yield return null;
        }
        total = 0;
        panel.gameObject.SetActive(false);
    }
}
