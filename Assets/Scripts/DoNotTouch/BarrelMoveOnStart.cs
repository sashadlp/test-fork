using UnityEngine;

namespace DoNotTouch
{
    public class BarrelMoveOnStart : MonoBehaviour
    {
        const float BARREL_MOVE_SPEED = 2;

        public bool inverted = false;

        private void Start()
        {
            Rigidbody2D rigidBody = gameObject.GetComponent<Rigidbody2D>();
            if (inverted) {
                rigidBody.linearVelocityX = -BARREL_MOVE_SPEED;
            } else {
                rigidBody.linearVelocityX = BARREL_MOVE_SPEED;
            }
        }
    }
}