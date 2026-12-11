using UnityEngine;

namespace ChemistryVRLab
{
    public sealed class SimpleSpin : MonoBehaviour
    {
        public float DegreesPerSecond = 20f;

        void Update()
        {
            transform.Rotate(Vector3.up, DegreesPerSecond * Time.deltaTime, Space.World);
        }
    }
}
