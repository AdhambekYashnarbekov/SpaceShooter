using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _speed = 4.0f;
    [SerializeField]
    private GameObject _laserPrefab;

    // [SerializeField]
    // private float _fireRate = 0.25f;
    // private float _canFire = 0.0f;

    [SerializeField]
    private GameObject[] _hearts = new GameObject[3];

    [SerializeField]
    private int _lives = 3;

    private SpawnManager _spawnManager;
    void Start()
    {
        transform.position = new Vector3(0.34f, -3.68f, 0);
        _spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();

        if (_spawnManager == null)
        {
            Debug.Log("SpawnManager is NULL");
        }

    }

    void Update()
    {

        CalculateMovement();

        if (Input.GetKeyDown(KeyCode.Return))
        // && Time.time > _canFire
        {
            FireLaser();
        }
    }

    void CalculateMovement()
    {
        float inputVertical = Input.GetAxis("Vertical");
        float inputHorizontal = Input.GetAxis("Horizontal");

        Vector3 direction = new Vector3(inputHorizontal, inputVertical, 0);

        transform.Translate(direction * _speed * Time.deltaTime);

        if (transform.position.x >= 9.43f)
        {
            transform.position = new Vector3(9.43f, transform.position.y, 0);
        }
        else if (transform.position.x <= -9.43f)
        {
            transform.position = new Vector3(-9.43f, transform.position.y, 0);
        }

        if (transform.position.y >= -1.20f)
        {
            transform.position = new Vector3(transform.position.x, -1.20f, 0);
        }
        else if (transform.position.y <= -3.68f)
        {
            transform.position = new Vector3(transform.position.x, -3.68f, 0);
        }
    }

    void FireLaser()
    {
        // _canFire = Time.time + _fireRate;
        Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.05f, 0), Quaternion.identity);

    }

    public void Damage()
    {
        Destroy(_hearts[_lives-1].gameObject);
        _lives--;


        if (_lives < 1)
        {
            _spawnManager.OnPlayerDeath();
            Destroy(this.gameObject);

            
        }
        
        
       
    }
    

}
