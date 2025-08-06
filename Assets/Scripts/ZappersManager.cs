using UnityEngine;

public class ZappersManager : MonoBehaviour
{
    public float rotateSpeed;
    void Start()
    {
        
    }
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        this.transform.Rotate(0, 0, rotateSpeed * Time.fixedDeltaTime);
    }
}
