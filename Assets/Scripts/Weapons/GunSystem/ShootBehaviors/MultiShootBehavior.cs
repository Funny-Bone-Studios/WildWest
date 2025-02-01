using UnityEngine;

public class MultiShootBehavior : MonoBehaviour, IShootBehavior
{
    [SerializeField] private GameObject[] shootPos;
    [SerializeField] private float spreadRate;
    

    public void FireBullets(BaseGunManager gun)
    {
        foreach (GameObject gunShootPos in shootPos)
        {
            Quaternion randomRotation = Quaternion.Euler(Random.Range(spreadRate, -spreadRate),
                Random.Range(spreadRate, -spreadRate), 0);
            Vector3 spawnPos = gunShootPos.transform.position;
            Quaternion spawnRot = gunShootPos.transform.rotation * randomRotation;
            GameObject projectile = Instantiate(gun.Bullet, spawnPos, spawnRot);
            gun.bulletRef = projectile.GetComponent<BaseBullet>();

            gun.bulletRef.SetGun(gun);
        }
    }
}
