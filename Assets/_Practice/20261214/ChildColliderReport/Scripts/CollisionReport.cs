using UnityEngine;

namespace Hatakoo.Practice.ChildColliderReport
{
    public class CollisionReport : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        void OnCollisionEnter(Collision collision)
        {
            Debug.Log("------------------------------------------------");
            Debug.Log($"{this.name} entered {collision.gameObject}");
            Debug.Log($"{collision.collider}");
            Debug.Log(collision.rigidbody != null ? $"{collision.rigidbody}" : "none");
            Debug.Log("------------------------------------------------");
        }
    }
}
