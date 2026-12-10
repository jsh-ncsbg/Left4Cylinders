using UnityEngine;

[RequireComponent(typeof(Light))]
public class MuzzleFlash : MonoBehaviour
{
    [SerializeField]
    private float duration = 0.05f;

    private Light source;
    private float endTime;

    private void Awake()
    {
        source = GetComponent<Light>();
        source.enabled = false;
    }

    public void Flash()
    {
        source.enabled = true;
        endTime = Time.time + duration;
    }

    private void Update()
    {
        if (source.enabled && Time.time >= endTime)
            source.enabled = false;
    }
}