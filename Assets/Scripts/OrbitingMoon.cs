using UnityEngine;

public class OrbitingMoon : MonoBehaviour
{
    private const int ShieldCapacity = 3;

    [SerializeField] private Transform moon;
    [SerializeField] private float orbitRadius = 1.4f;
    [SerializeField] private float orbitHeight = 0.25f;
    [SerializeField] private float orbitSpeed = 100f;

    private float angle;
    private bool isUnlocked;

    public bool IsUnlocked => isUnlocked;
    public int ShieldHitsRemaining { get; private set; }
    public int ShieldHitCapacity => ShieldCapacity;

    private void Awake()
    {
        if (moon == null)
        {
            Debug.LogError("OrbitingMoon requires a moon transform reference.", this);
            enabled = false;
            return;
        }

        ShieldHitsRemaining = 0;
        isUnlocked = false;
        moon.gameObject.SetActive(false);
    }

    public void Unlock()
    {
        if (moon != null && !isUnlocked)
        {
            isUnlocked = true;
            ShieldHitsRemaining = ShieldCapacity;
            moon.gameObject.SetActive(true);
        }
    }

    public bool TryAbsorbEnemyHit()
    {
        if (!isUnlocked || ShieldHitsRemaining <= 0)
        {
            return false;
        }

        ShieldHitsRemaining--;
        if (ShieldHitsRemaining == 0)
        {
            moon.gameObject.SetActive(false);
        }

        return true;
    }

    private void Update()
    {
        if (moon == null || !moon.gameObject.activeSelf)
        {
            return;
        }

        angle += orbitSpeed * Time.deltaTime;
        float radians = angle * Mathf.Deg2Rad;
        moon.localPosition = new Vector3(
            Mathf.Cos(radians) * orbitRadius,
            orbitHeight,
            Mathf.Sin(radians) * orbitRadius);
        moon.Rotate(Vector3.up, orbitSpeed * Time.deltaTime);
    }
}
