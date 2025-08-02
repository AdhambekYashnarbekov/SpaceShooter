
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField]
    private float _speed = 8.0f;


    void Update()
    {
        MoveUp();
        Destroy();
    }

    void MoveUp()
    {
        transform.Translate(Vector3.up * _speed * Time.deltaTime);
    }

    void Destroy()
    {
        if (transform.position.y >= 8.1f)
        {
            Destroy(this.gameObject);
        }
    }

    
}

