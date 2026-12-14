using UnityEngine;

namespace Hatakoo.Practice.ChildColliderReport
{
    public class WallReaction : MonoBehaviour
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
            if(collision.gameObject.CompareTag("Child"))
            {
                this.GetComponent<Renderer>().material.color = Color.blue;
            }
            else
            {
                this.GetComponent<Renderer>().material.color = Color.red;
            }
        }
    }
}
