using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private const float ShieldKnockbackImpulse = 8f;

    [SerializeField] private float speed = 10f;
    [SerializeField] private int totalPickups = 12;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private TextMeshProUGUI winText;
    [SerializeField] private OrbitingMoon orbitingMoon;

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null || countText == null || winText == null || orbitingMoon == null)
        {
            Debug.LogError("PlayerController requires a Rigidbody, score text, win text, and orbiting moon reference.", this);
            enabled = false;
            return;
        }

        count = 0;
        winText.gameObject.SetActive(false);
        SetCountText();
    }

    private void OnMove(InputValue movementValue)
    {
        Vector2 movement = movementValue.Get<Vector2>();
        movementX = movement.x;
        movementY = movement.y;
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0f, movementY);
        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PickUp"))
        {
            return;
        }

        bool collectedMoonShard = other.GetComponent<MoonShardPickup>() != null;
        other.gameObject.SetActive(false);
        count++;

        if (collectedMoonShard)
        {
            orbitingMoon.Unlock();
        }

        SetCountText();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Enemy"))
        {
            return;
        }

        if (orbitingMoon.TryAbsorbEnemyHit())
        {
            Vector3 knockbackDirection = transform.position - collision.transform.position;
            knockbackDirection.y = 0f;
            if (knockbackDirection.sqrMagnitude < 0.001f)
            {
                knockbackDirection = Vector3.forward;
            }

            rb.AddForce(knockbackDirection.normalized * ShieldKnockbackImpulse, ForceMode.Impulse);
            SetCountText();
            return;
        }

        winText.text = "You lose!";
        winText.gameObject.SetActive(true);
        Destroy(gameObject);
    }

    private void SetCountText()
    {
        countText.text = "Stardust: " + count + " / " + totalPickups;
        if (orbitingMoon.IsUnlocked)
        {
            countText.text += "  |  Moon Shield: " + orbitingMoon.ShieldHitsRemaining + "/" + orbitingMoon.ShieldHitCapacity;
        }

        if (count < totalPickups)
        {
            return;
        }

        winText.text = "You win!";
        winText.gameObject.SetActive(true);

        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy != null)
        {
            Destroy(enemy.transform.root.gameObject);
        }
    }
}
