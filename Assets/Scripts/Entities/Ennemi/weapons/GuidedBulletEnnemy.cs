using UnityEngine;
using UnityEngine.Tilemaps;

public class GuidedBulletEnnemy : BulletEnnemy
{
    public Entity target;
    public float rotationSpeed = 90f;

     private void Start()
    {
        base.Start();

        Vector2 direction = (Vector2)(target.transform.position - transform.position);
        direction.Normalize();

        // Calcul de l'angle désiré (en degrés)
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        // Calcul de la rotation actuelle
        float currentAngle = transform.eulerAngles.z;

        // Rotation progressive vers la cible
        float angle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, 360);

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        
        if (target == null) return;

        Vector2 direction = (Vector2)(target.transform.position - transform.position);
        direction.Normalize();

        // Calcul de l'angle désiré (en degrés)
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        // Calcul de la rotation actuelle
        float currentAngle = transform.eulerAngles.z;

        // Rotation progressive vers la cible
        float angle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);

        // Application de la rotation
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Avance dans la direction actuelle
        rb.linearVelocity = transform.up.normalized * speed;

    }

}
