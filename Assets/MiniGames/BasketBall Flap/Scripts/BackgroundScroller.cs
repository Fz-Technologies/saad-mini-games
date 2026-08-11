using UnityEngine;
using UnityEngine.UI;

namespace BasketBallFlap
{
    public class BackgroundScroller : MonoBehaviour
{
    [Header("Scroll Settings")]
    [SerializeField] private float scrollSpeed = 2f;
    [SerializeField] private bool scrollOnStart = true;
    
    private RawImage rawImage;
    private float offset = 0f;
    private bool isScrolling = false;
    
    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        if (scrollOnStart)
        {
            StartScrolling();
        }
    }
    
    private void Update()
    {
        if (isScrolling && rawImage != null)
        {
            offset += scrollSpeed * Time.deltaTime;
            rawImage.uvRect = new Rect(offset, 0, 1, 1);
        }
    }
    
    public void StartScrolling()
    {
        isScrolling = true;
    }
    
    public void StopScrolling()
    {
        isScrolling = false;
    }
    }
}
