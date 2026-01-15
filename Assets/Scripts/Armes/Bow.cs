using UnityEngine;

// Code de Damien JEGOU
public class Bow : DistanceWeapon
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootPoint = transform.Find("shootPoint"); // Assure que le point de tir est bien assigné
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
        updateOrientation(); // Met à jour l'orientation de l'arme vers la souris, updateOrientation est dans DistanceWeapon
        
        if (Time.time >= nextFireTime) // Vérifie si le cooldown est écoulé
        {
            
            nextFireTime = Time.time + cooldown; // Met à jour le temps du prochain tir
            animator.SetTrigger("shoot"); // Déclenche l'animation de tir, l'attaque réelle est appelée via un Event dans l'animation
            
        }
    }
}
