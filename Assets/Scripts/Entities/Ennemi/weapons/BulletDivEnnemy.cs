using UnityEngine;
using UnityEngine.Tilemaps;

public class BulletDivEnnemy : BulletEnnemy
{
    

    public int nbCopie = 2;
    public GameObject bulletPrefab; 

    public void Start()
    {
        c1 = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        int angleStep  = 180 / (nbCopie+1);

        for (int i = 0; i < nbCopie; i++)
        {
            float angle = Quaternion.FromToRotation(Vector2.up, direction).eulerAngles.z + -90 + angleStep * (i + 1);
            Quaternion rotation = Quaternion.Euler(0, 0, angle);

            GameObject obj = Instantiate(
                bulletPrefab,
                transform.position,
                rotation
            );

            BulletEnnemy bullet = obj.GetComponent<BulletEnnemy>();

            bullet.speed = speed;
            bullet.direction = rotation * Vector2.up;
        }

        Destroy(gameObject);

    }

}
