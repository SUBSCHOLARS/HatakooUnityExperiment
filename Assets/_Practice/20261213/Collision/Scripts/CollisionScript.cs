using UnityEngine;

namespace Hatakoo.Practice.Collision
{
    public class CollisionScript : MonoBehaviour
    {
        // Rigidbody rigidbody;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        void OnCollisionEnter(UnityEngine.Collision collision)
        {
            if(collision.gameObject.CompareTag("Parent"))
            {
                Destroy(this.gameObject);
            }
            // Rigidbodyが片方ない構成ならcollision.collider.CompareTag("Child")と書ける？
            if(collision.gameObject.CompareTag("Child"))
            {
                Debug.Log("Collided with child");
            }
        }
    }
}
