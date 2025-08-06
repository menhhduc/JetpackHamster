using UnityEngine;

public class Gun : MonoBehaviour
{
    public Transform gunPoint;
    public BulletBehavior bulletPrefab;

    public float fireRate = 0.1f;
    public float[] bulletAngles = new float[] { -30f, 0f, 30f };

    private float nextFireTime = 0f;
    public void Shoot()
    {
        if (Time.time >= nextFireTime)
        {
            FireBullet();
            nextFireTime = Time.time + fireRate;
        }
    }
    void FireBullet()
    {
        if (gunPoint != null)
        {
            float selectedAngle = bulletAngles[Random.Range(0, bulletAngles.Length)];
            Quaternion bulletRotation = Quaternion.Euler(0, 0, selectedAngle);
            Quaternion finalRotation = gunPoint.localRotation * bulletRotation;

            GameObject bulletObj = Instantiate(bulletPrefab.gameObject, gunPoint.localPosition, finalRotation);
            //bulletObj.transform.localPosition = Vector3.zero;
            BulletBehavior bullet = bulletObj.GetComponent<BulletBehavior>();

            bullet.direction = finalRotation * Vector2.right;
            bullet.speed = 5f;
        }
    }
}
