using System.Collections;
using UnityEngine;

/// <summary>
/// A door (or any blocking object) that opens when its spell is cast.
///
/// Opening animation: the door shakes for a moment as the spell hits it, then the closed door
/// fades out (growing slightly) and is removed. Its collider is turned off right away, so the
/// player can walk through while it fades.
///
/// In the levels the open door is placed as a separate sprite right behind the closed one, so
/// fading the closed door out reveals the open door. If a door has no open version behind it,
/// assign <see cref="openSprite"/>: the door then swaps to that sprite instead of disappearing.
/// </summary>
public class Door : MonoBehaviour, LinkedObject
{
    [Header("Managers")]
    public AudioManager audioManager;

    [Header("Opening animation")]
    [Tooltip("Optional. If set, the door changes to this sprite and stays, instead of fading out " +
             "to show the open door placed behind it.")]
    [SerializeField] private Sprite openSprite;
    [Tooltip("How long the door shakes before opening, in seconds.")]
    [SerializeField, Min(0f)] private float shakeTime = 0.25f;
    [Tooltip("How far the door moves while shaking, in world units.")]
    [SerializeField, Min(0f)] private float shakeStrength = 0.06f;
    [Tooltip("How long the closed door takes to fade out (or change to the open sprite), in seconds.")]
    [SerializeField, Min(0.01f)] private float openTime = 0.45f;
    [Tooltip("How much bigger the door gets while fading out (0.1 = 10% bigger).")]
    [SerializeField, Min(0f)] private float growWhileOpening = 0.08f;

    private bool opened;

    public void ActivateSpell()
    {
        if (opened) return; // the spell can only open it once
        opened = true;

        if (audioManager != null) audioManager.PlayOne(audioManager.soundDoor);
        Debug.Log("Activated");

        // The way is free as soon as the spell works.
        foreach (Collider2D doorCollider in GetComponents<Collider2D>())
            doorCollider.enabled = false;

        StartCoroutine(Open());
    }

    private IEnumerator Open()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Vector3 startPosition = transform.localPosition;
        Vector3 startScale = transform.localScale;

        // 1. Shake (stronger at the start, calming down at the end).
        for (float t = 0f; t < shakeTime; t += Time.deltaTime)
        {
            float strength = shakeStrength * (1f - t / shakeTime);
            transform.localPosition = startPosition + (Vector3)(Random.insideUnitCircle * strength);
            yield return null;
        }
        transform.localPosition = startPosition;

        if (spriteRenderer == null)
        {
            Destroy(gameObject);
            yield break;
        }

        Color startColor = spriteRenderer.color;

        // 2a. Swap to the open sprite with a small "pop".
        if (openSprite != null)
        {
            spriteRenderer.sprite = openSprite;
            for (float t = 0f; t < openTime; t += Time.deltaTime)
            {
                float pop = Mathf.Sin(t / openTime * Mathf.PI) * growWhileOpening;
                transform.localScale = startScale * (1f + pop);
                yield return null;
            }
            transform.localScale = startScale;
            yield break;
        }

        // 2b. Fade the closed door out, revealing the open door behind it.
        for (float t = 0f; t < openTime; t += Time.deltaTime)
        {
            float progress = t / openTime;
            float eased = 1f - (1f - progress) * (1f - progress); // fast at first, gentle at the end
            Color color = startColor;
            color.a = startColor.a * (1f - eased);
            spriteRenderer.color = color;
            transform.localScale = startScale * (1f + growWhileOpening * eased);
            yield return null;
        }

        Destroy(gameObject);
    }
}
