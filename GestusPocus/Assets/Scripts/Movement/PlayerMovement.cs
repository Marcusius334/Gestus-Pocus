using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement speed")]
    public float speed = 5f;
    public float jumpSpeed = 5f;
    
    private Rigidbody2D rb;
    private float movement;
    private bool jumping;
    private bool moving;
    private bool isGrounded;
    private bool animating;
    private bool transformationHasForm;
    private MageAnimator mageAnimator;

    [Header("Managers")]
    public SceneLoader sceneLoader;
    public AudioManager audioManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mageAnimator = GetComponent<MageAnimator>();
        jumping = false;
        moving = false;
    }

    void Update()
    {
        if(animating) return;

        //Devuelve -1 -> A, 1 -> D, 0 -> Nada
        movement = Input.GetAxisRaw("Horizontal");

        if(moving && movement == 0){
            audioManager.StopLoop();
            moving = false;
        }else if(!moving && movement != 0 && isGrounded){
            audioManager.PlayLoop(audioManager.soundMove);
            moving = true;
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            audioManager.StopLoop();
            moving = false;
            audioManager.PlayOne(audioManager.soundJump);
            jumping = true;
        }

    }

    void FixedUpdate()
    {
        if(jumping){
            rb.linearVelocity = new Vector2(movement * speed, jumpSpeed);
            jumping = false;
        }else{
            rb.linearVelocity = new Vector2(movement * speed, rb.linearVelocity.y);
        } 
    }

    public void SetGrounded(bool groundCheck){
        isGrounded = groundCheck;
    }

    // Used by MageAnimator to choose between the ground and jump animations.
    public bool IsGrounded => isGrounded;

    // Used by MageAnimator to show the transformation while an animation plays.
    public bool IsAnimating => animating;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Win"))
        {
            if(GameManager.levelsUnlocked == GameManager.actualLevel){
                GameManager.UnlockLevel();
            }
            if(GameManager.actualLevel==4){
                sceneLoader.LoadScene("Complete");
            }else{
                sceneLoader.LoadScene("Win");
            }
            
        }
    }

    //-----------------------------------------
    //
    // ANIMATIONS
    //
    //-----------------------------------------

    public void Animate(int numberAnimaton, Vector3 endPosition){
        audioManager.StopLoop();
        animating = true;
        jumping = false;
        moving = false;
        movement = 0f;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Show the animal/vehicle art for this animation, if this level has it.
        transformationHasForm = mageAnimator != null &&
            mageAnimator.StartForm(numberAnimaton, endPosition.x < transform.position.x);

        switch(numberAnimaton){
            case 1:
                StartCoroutine(Animation1(endPosition));
                break;
            case 2:
                StartCoroutine(Animation2(endPosition));
                break;
            case 3:
                StartCoroutine(Animation3(endPosition));
                break;
            case 4:
                StartCoroutine(Animation4(endPosition));
                break;
            case 5:
                StartCoroutine(Animation5(endPosition));
                break;
            case 6:
                StartCoroutine(Animation6(endPosition));
                break;
            case 7:
                StartCoroutine(Animation7(endPosition));
                break;
            default:
                CompleteAnimation();
                Debug.Log("defaultAnimation");
                break;
        }
    }

    private void CompleteAnimation()
    {
        movement = 0f;
        jumping = false;
        moving = false;
        transformationHasForm = false;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        RefreshGroundedState();
        animating = false;
    }

    private void RefreshGroundedState()
    {
        int groundLayer = LayerMask.NameToLayer("Ground");
        CapsuleCollider2D capsule = GetComponent<CapsuleCollider2D>();
        if (groundLayer < 0 || capsule == null)
        {
            Debug.LogError($"[{nameof(PlayerMovement)}] Cannot refresh grounded state: Ground layer or player capsule collider is missing.", this);
            SetGrounded(false);
            return;
        }

        Physics2D.SyncTransforms();
        Bounds bounds = capsule.bounds;
        Vector2 rayOrigin = new Vector2(bounds.center.x, bounds.min.y + 0.05f);
        bool onGround = Physics2D.Raycast(rayOrigin, Vector2.down, 0.1f, 1 << groundLayer).collider != null;
        SetGrounded(onGround);
    }

    private IEnumerator Animation1(Vector3 endPosition)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color originalColor = sprite.color;
        Vector3 originalScale = transform.localScale;

        Vector3 startPosition = transform.position;
        Vector3 horizontalEndPosition = new Vector3(endPosition.x, startPosition.y, endPosition.z);

        sprite.color = Color.black;
        transform.localScale = originalScale * 0.5f;

        float duration = 1f;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;

            transform.position = Vector3.Lerp(startPosition, horizontalEndPosition, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = horizontalEndPosition;
        sprite.color = originalColor;
        transform.localScale = originalScale;
        CompleteAnimation();
    }

    private IEnumerator Animation2(Vector3 endPosition)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color originalColor = sprite.color;
        Vector3 originalScale = transform.localScale;

        Vector3 startPosition = transform.position;

        sprite.color = Color.green;
        if (!transformationHasForm)
            transform.localScale = originalScale * 2f;

        float duration = 1f;
        float elapsedTime = 0f;
        int groundMask = LayerMask.GetMask("Ground");
        CapsuleCollider2D capsule = GetComponent<CapsuleCollider2D>();
        bool followGround = transformationHasForm && groundMask != 0 && capsule != null;
        if (transformationHasForm && groundMask == 0)
            Debug.LogError($"[{nameof(PlayerMovement)}] The Ground layer is missing; the cow will use its configured endpoint.", this);
        if (transformationHasForm && capsule == null)
            Debug.LogError($"[{nameof(PlayerMovement)}] A CapsuleCollider2D is required to align the cow with the ground.", this);

        float feetOffset = capsule != null ? capsule.offset.y - capsule.size.y * 0.5f : 0f;
        float rayOriginY = Mathf.Max(startPosition.y, endPosition.y) + 10f;
        const float rayDistance = 100f;
        bool warnedMissingGround = false;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            Vector3 position = Vector3.Lerp(startPosition, endPosition, t);
            if (followGround)
            {
                if (TryGetGroundPosition(position.x, rayOriginY, rayDistance, groundMask, feetOffset, out float groundY))
                    position.y = groundY;
                else if (!warnedMissingGround)
                {
                    Debug.LogWarning($"[{nameof(PlayerMovement)}] No Ground collider found below the cow's route; using the configured endpoint where ground is missing.", this);
                    warnedMissingGround = true;
                }
            }
            transform.position = position;
            if (followGround && rb != null)
                rb.linearVelocity = Vector2.zero;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        Vector3 finalPosition = endPosition;
        if (followGround)
        {
            if (TryGetGroundPosition(endPosition.x, rayOriginY, rayDistance, groundMask, feetOffset, out float groundY))
                finalPosition.y = groundY;
            else if (!warnedMissingGround)
                Debug.LogWarning($"[{nameof(PlayerMovement)}] No Ground collider found at the cow's destination; using its configured endpoint.", this);
        }
        transform.position = finalPosition;
        sprite.color = originalColor;
        transform.localScale = originalScale;
        CompleteAnimation();
    }

    private static bool TryGetGroundPosition(float x, float rayOriginY, float rayDistance, int groundMask,
                                             float feetOffset, out float characterY)
    {
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(x, rayOriginY), Vector2.down, rayDistance, groundMask);
        if (hit.collider == null)
        {
            characterY = 0f;
            return false;
        }

        characterY = hit.point.y - feetOffset;
        return true;
    }

    private IEnumerator Animation3(Vector3 endPosition)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color originalColor = sprite.color;
        Vector3 originalScale = transform.localScale;

        Vector3 startPosition = transform.position;

        sprite.color = Color.lightBlue;
        transform.localScale = originalScale * 0.5f;

        float duration = 2.4f;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, endPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPosition;
        sprite.color = originalColor;
        transform.localScale = originalScale;
        CompleteAnimation();
    }

    private IEnumerator Animation4(Vector3 endPosition)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color originalColor = sprite.color;
        Vector3 originalScale = transform.localScale;

        Vector3 startPosition = transform.position;

        sprite.color = Color.white;
        transform.localScale = originalScale * 0.5f;

        float duration = 0.75f;
        float duration2 = 2f;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration2;

            transform.position = new Vector3(
                transform.position.x,
                Mathf.Lerp(startPosition.y, endPosition.y, t),
                transform.position.z
            );

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        elapsedTime = 0f;
        while (elapsedTime < duration2)
        {
            float t = elapsedTime / duration2;

            transform.position = new Vector3(
                Mathf.Lerp(startPosition.x, endPosition.x, t),
                endPosition.y,
                transform.position.z
            );


            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPosition;
        sprite.color = originalColor;
        transform.localScale = originalScale;
        CompleteAnimation();
    }

    private IEnumerator Animation5(Vector3 endPosition)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color originalColor = sprite.color;
        Vector3 originalScale = transform.localScale;

        Vector3 startPosition = transform.position;

        sprite.color = Color.red;
        transform.localScale = originalScale * 0.5f;
        transform.localScale = new Vector3(
                originalScale.x * 1.5f,
                originalScale.y * 0.75f,
                originalScale.z
            );

        float duration1 = 0.5f;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration1)
        {
            float t = elapsedTime / duration1;

            transform.position = Vector3.Lerp(startPosition, endPosition, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPosition;
        sprite.color = originalColor;
        transform.localScale = originalScale;
        CompleteAnimation();
    }

    private IEnumerator Animation6(Vector3 endPosition)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color originalColor = sprite.color;
        Vector3 originalScale = transform.localScale;

        Vector3 startPosition = transform.position;

        sprite.color = Color.yellow;
        transform.localScale = originalScale * 0.5f;
        transform.localScale = new Vector3(
                originalScale.x * 2f,
                originalScale.y * 1.25f,
                originalScale.z
            );

        float duration = 1f;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;

            transform.position = Vector3.Lerp(startPosition, endPosition, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPosition;
        sprite.color = originalColor;
        transform.localScale = originalScale;
        CompleteAnimation();
    }

    private IEnumerator Animation7(Vector3 endPosition)
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color originalColor = sprite.color;
        Vector3 originalScale = transform.localScale;

        Vector3 startPosition = transform.position;

        sprite.color = Color.magenta;
        transform.localScale = new Vector3(
                originalScale.x * 1.25f,
                originalScale.y * 0.5f,
                originalScale.z
            );

        float duration = 1f;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;

            transform.position = Vector3.Lerp(startPosition, endPosition, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPosition;
        sprite.color = originalColor;
        transform.localScale = originalScale;
        CompleteAnimation();
    }
}
