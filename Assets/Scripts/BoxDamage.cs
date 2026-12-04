using UnityEngine;
using Gamekit3D;

public class BoxDamage : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Damageable ellen = other.GetComponent<Damageable>();

            if (ellen != null)
            {
                Damageable.DamageMessage damage =
                    new Damageable.DamageMessage();

                // Deal enough damage to kill Ellen
                damage.amount = ellen.maxHitPoints;

                // Set the source of the damage
                damage.damageSource = transform.position;

                // Bypass temporary invulnerability
                ellen.isInvulnerable = false;

                // Apply fatal damage
                ellen.ApplyDamage(damage);
            }
        }
    }
}