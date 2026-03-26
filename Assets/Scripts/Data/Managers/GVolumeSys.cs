using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

[RequireComponent(typeof(Volume))]
public class GVolumeSys : MonoBehaviour
{
    public static GVolumeSys Ins { get; private set; }

    private Volume gVolume;

    private Vignette vignette;
    private FilmGrain filmGrain;

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        gVolume = GetComponent<Volume>();

        // Extract effects from the Volume profile
        gVolume.profile.TryGet(out filmGrain);
        gVolume.profile.TryGet(out vignette);
    }

    #endregion
    #region METHODS ████████████████████████████████████████████████████████████████████████████████████████████

    /// <param name="targetIntensity">From 0 - 1</param>
    public void SetVignette(float targetIntensity, float duration)
    {
        if (vignette == null)
        {
            Debug.LogWarning("Vignette in Global Volume is null");
            return;
        }

        vignette.active = true;

        DOTween.To(
            getter: () => vignette.intensity.value,
            setter: x => vignette.intensity.value = x,
            endValue: targetIntensity,
            duration: duration)
            .SetUpdate(true);
    }

    /// <param name="targetIntensity">From 0 - 1</param>
    public void SetFilmGrain(float targetIntensity, float duration)
    {
        if (filmGrain == null)
        {
            Debug.LogWarning("FilmGrain in Global Volume is null");
            return;
        }

        filmGrain.active = true;

        DOTween.To(
            getter: () => filmGrain.intensity.value,
            setter: x => filmGrain.intensity.value = x,
            endValue: targetIntensity,
            duration: duration)
            .SetUpdate(true);
    }

    #endregion
}