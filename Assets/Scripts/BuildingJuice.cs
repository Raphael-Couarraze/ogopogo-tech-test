using UnityEngine;
using DG.Tweening;

public class BuildingJuice : MonoBehaviour
{

    //---- DoTween animation ----//

    [Header("Animation")]
    public float scaleMultiplier = 1.2f;   // Max bounce size
    public float duration = 0.3f;          // Animation duration
    public Ease easeType = Ease.OutElastic;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    /// <summary>
    /// Bouncing animation for juice.
    /// </summary>
    public void Bounce()
    {
        // We cancel current existing Tweens
        transform.DOKill();

        // Bounce animatino
        transform.DOScale(originalScale * scaleMultiplier, duration)
                 .SetEase(easeType)
                 .OnComplete(() =>
                 {
                     // Back to original scale
                     transform.DOScale(originalScale, duration * 0.5f)
                              .SetEase(Ease.OutBack);
                 });
    }
}
