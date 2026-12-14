using UnityEngine;

namespace Hatakoo.Practice.ChildColliderReport
{
    public class CaseA : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            this.GetComponent<Rigidbody>().AddForce(new Vector3(500f, 0f, 0f) * Time.deltaTime, ForceMode.Impulse);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
