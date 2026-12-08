using UnityEngine;
//电子邮件puhalskijsemen@gmail.com
//源码网站 开vpn全局模式打开 http://web3incubators.com/
//电报https://t.me/gamecode999
//网页客服 http://web3incubators.com/kefu.html
public class Plane : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private float highlightScale = 1.1f;
    private Vector3 originalScale;
    public Vector2Int gridIndex;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
        originalScale = transform.localScale;
    }

    public void ShowHighlight()
    {
        //Debug.Log("Highlight: " + gameObject.name);
        if (spriteRenderer != null)
            spriteRenderer.color = highlightColor;
        transform.localScale = originalScale * highlightScale;
    }

    public void HideHighlight()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
        transform.localScale = originalScale;
    }

    public void SetColor(Color color)
    {
        if (spriteRenderer != null)
            spriteRenderer.color = color;
    }

    public Color GetColor()
    {
        return spriteRenderer != null ? spriteRenderer.color : Color.white;
    }
} 