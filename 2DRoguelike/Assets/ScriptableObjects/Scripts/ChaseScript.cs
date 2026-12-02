using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseScript : MonoBehaviour
{

    private Transform playerTransform;
    [Header("Stats")]
    public float maxHealth;
    public float moveSpeed;
    public float Edamage;
    private Rigidbody2D rb;
    public GameObject Player;
    [Header("dashing enemies")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.5f;
    public float dashCooldown = 1.5f;
    private bool isDashing = false;
    private bool canDash = true;
    public float stoppingDistance = 5;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        

    }
    
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        if (Player != null)
        {
            playerTransform = Player.transform;
        }
        stoppingDistance = 3.3f;
   
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        if (isDashing || Player == null) return;
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        Vector2 direction = (Player.transform.position - transform.position).normalized;
        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
        if (stoppingDistance > distanceToPlayer && canDash)
        {
            StartCoroutine(DashAttack(direction));
        }
        
    }

    private IEnumerator DashAttack(Vector2 dashDirection)
    {
        canDash = false;
        isDashing = true;

        rb.velocity = dashDirection.normalized * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.velocity = Vector2.zero;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
