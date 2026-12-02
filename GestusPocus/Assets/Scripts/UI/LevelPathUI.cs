
using UnityEngine;
using UnityEngine.UI;

public class LevelPathUI : MonoBehaviour
{
    public RectTransform[] levelButtons;
    public Sprite dotSprite;

    public float dotSize = 10f;
    public float spacing = 25f;

    public Color dotColor =
        new Color32(229, 189, 229, 255);

    void Start()
    {
        Canvas.ForceUpdateCanvases();
        GeneratePath();
    }

    [ContextMenu("Generate Path")]
    public void GeneratePath()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying)
                Destroy(transform.GetChild(i).gameObject);
            else
                DestroyImmediate(transform.GetChild(i).gameObject);
        }

        for (int i = 0; i < levelButtons.Length - 1; i++)
        {
            Vector3 start = transform.InverseTransformPoint(
                levelButtons[i].TransformPoint(
                    levelButtons[i].rect.center));

            Vector3 end = transform.InverseTransformPoint(
                levelButtons[i + 1].TransformPoint(
                    levelButtons[i + 1].rect.center));

            float distance = Vector3.Distance(start, end);

            int count = Mathf.Max(1,
                Mathf.RoundToInt(distance / spacing));

            for (int j = 1; j < count; j++)
            {
                Vector3 position = Vector3.Lerp(
                    start, end, (float)j / count);

                GameObject dot = new GameObject(
                    "Dot", typeof(RectTransform), typeof(Image));

                dot.transform.SetParent(transform, false);

                RectTransform rect =
                    dot.GetComponent<RectTransform>();

                rect.sizeDelta = Vector2.one * dotSize;
                rect.localPosition = position;

                Image image = dot.GetComponent<Image>();
                image.sprite = dotSprite;
                image.color = dotColor;
                image.raycastTarget = false;
            }
        }
    }
}
