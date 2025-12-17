using UnityEngine;
using UnityEngine.Rendering;

public class BASEENEMY : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rigidbody2D;
    public float speed = 20f;
    public bool isSpriteTurnedRight;

    LEVELMANAGER LevelManager;
    int targetPathIndex = 0;

    private void Awake()
    {
       LevelManager = FindFirstObjectByType<LEVELMANAGER>(); 
    }

    public void Update()
    {
        Vector3 targetPosition = LevelManager.pathPoint[targetPathIndex].position;
        if (Vector3.Distance(transform.position, targetPosition)< 0.05f)
        {
            if (targetPathIndex < LevelManager.pathPoint.Count -1)
            {
                targetPathIndex++;
            }
        }
    }
    public void FixedUpdate()
    {
        Vector3 direction = (LevelManager.pathPoint[targetPathIndex].position - transform.position).normalized;

        rigidbody2D.linearVelocity = direction * speed;
        animator.SetFloat("X  SPEED", direction.x);
        animator.SetFloat("Y  SPEED", direction.y);

        if (isSpriteTurnedRight)
        {
            spriteRenderer.flipX = (direction.x < 0);
        }
        else
        {
            spriteRenderer.flipX = (direction.x > 0);
        }
        
    }




}
