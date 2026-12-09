
using UnityEngine;
using System.Collections;

namespace Unity.FPS.Gameplay
{
    public class PlayerDamageBoost : MonoBehaviour
    {
        public float DamageMultiplier = 2f;

        private bool isBoosted = false;

        public void ActivateBoost(float duration)
        {
            if (!isBoosted)
            {
                StartCoroutine(BoostTimer(duration));
            }
        }

        IEnumerator BoostTimer(float duration)
        {
            isBoosted = true;

            Debug.Log("DOUBLE DAMAGE ACTIVATED!");

            yield return new WaitForSeconds(duration);

            isBoosted = false;

            Debug.Log("DOUBLE DAMAGE EXPIRED!");
        }

        public float GetDamage(float originalDamage)
        {
            return isBoosted
                ? originalDamage * DamageMultiplier
                : originalDamage;
        }
    }
}
