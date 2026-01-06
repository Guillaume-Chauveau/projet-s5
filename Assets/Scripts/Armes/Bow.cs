using UnityEngine;

public class Bow : DistanceWeapon
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootPoint = transform.Find("shootPoint");
        if (shootPoint == null)
        {
            Debug.LogError("ShootPoint not found! Please create an empty GameObject named 'ShootPoint' as a child of the weapon.");
        }
        mainCamera = Camera.main;
        nextFireTime = 0;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        updateOrientation();
        
        if (Time.time >= nextFireTime)
        {
            gameObject.GetComponentInChildren<Renderer>().enabled = true;
            nextFireTime = Time.time + cooldown;
            animator.SetTrigger("shoot");
            
        }
    }
}
