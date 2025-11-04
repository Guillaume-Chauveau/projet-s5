using UnityEngine;

public class Player : Entity
{

    public Transform tr;
    public Rigidbody2D rb;
    public ParticleSystem ps;
    public Animator animator;
    public SpriteRenderer sprite;

    public float lastDash = 0;
    public float dashCoolDown = 0.25f;

    public void Start()
    {
        base.Start();
        tr = transform;
        rb = GetComponent<Rigidbody2D>();
        ps = GetComponent<ParticleSystem>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        stateMachine = new PlayerStateMachine(this);
    }

    public override void dealDammage(int dammage)
    {
        base.dealDammage(dammage);
        GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
    }


}