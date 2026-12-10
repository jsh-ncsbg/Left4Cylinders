using UnityEngine;

[RequireComponent(typeof(Light))]
[DisallowMultipleComponent]
public class LightFlicker : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Random brightness multiplier applied to the light's starting intensity. Use 0 for complete darkness.")]
    private Vector2 intensityMultiplierRange = new Vector2(0.4f, 1.1f);

    [SerializeField]
    [Tooltip("Minimum and maximum time in seconds between brightness changes.")]
    private Vector2 flickerIntervalRange = new Vector2(0.05f, 0.2f);

    private Light source;
    private float originalIntensity;
    private float timeUntilFlicker;

    private void Awake()
    {
        source = GetComponent<Light>();
        originalIntensity = source.intensity;
    }

    private void OnEnable()
    {
        timeUntilFlicker = 0f;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f)
        {
            return;
        }

        timeUntilFlicker -= Time.deltaTime;

        if (timeUntilFlicker <= 0f)
        {
            source.intensity = originalIntensity * Random.Range(
                intensityMultiplierRange.x, intensityMultiplierRange.y);
            timeUntilFlicker = Random.Range(
                flickerIntervalRange.x, flickerIntervalRange.y);
        }
    }

    private void OnDisable()
    {
        if (source != null)
        {
            source.intensity = originalIntensity;
        }
    }

    private void OnValidate()
    {
        intensityMultiplierRange.x = Mathf.Max(0f, intensityMultiplierRange.x);
        intensityMultiplierRange.y = Mathf.Max(intensityMultiplierRange.x, intensityMultiplierRange.y);
        flickerIntervalRange.x = Mathf.Max(0.01f, flickerIntervalRange.x);
        flickerIntervalRange.y = Mathf.Max(flickerIntervalRange.x, flickerIntervalRange.y);
    }
}
