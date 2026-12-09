
using Unity.FPS.Game;
using UnityEngine;

namespace Unity.FPS.Gameplay
{
    public class DoubleDamagePickup : Pickup
    {
        [Header("Parameters")]
        [Tooltip("Duration of the double damage effect")]
        public float BoostDuration = 10f;

        protected override void OnPicked(
            PlayerCharacterController player)
        {
            PlayerDamageBoost boost =
                player.GetComponent<PlayerDamageBoost>();

            if (boost != null)
            {
                boost.ActivateBoost(BoostDuration);

                PlayPickupFeedback();
                Destroy(gameObject);
            }
        }
    }
}
