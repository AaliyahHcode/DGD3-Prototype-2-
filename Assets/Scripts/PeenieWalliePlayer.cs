using Unity.VisualScripting;
using UnityEngine;

public class PeenieWalliePlayer : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Camera m_camera;
    private Rigidbody2D rb;

    //public Tunnel tunnel;

    //Health
    public int maxhealth = 5;
    public int currenthealth = 5;
    public LightPlayer lightPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_camera = Camera.main; //finf the main camera in the scene
        rb = GetComponent<Rigidbody2D>(); //RB  attached to peeniewallie
        currenthealth = maxhealth;
    }

    // Update is called once per frame
    void Update()
    {
        MoveTowardsMouse();

        if (Input.GetKeyDown(KeyCode.Space)) //Press space to burrow in ground
        {
            FindTheNearestTunnel();
        }

        if (Input.GetKeyDown(KeyCode.A)) // use resources to protect yourself from predators
        {
            TryToStunPredator();
            Debug.Log("A pressed, try to use a resource.");
        }

        if (Input.GetMouseButtonDown(0)) //collect resources by using left mouse button to click
        {
            TrytoCollect();
        }

    }

    void MoveTowardsMouse()
    {
        Vector3 mousePosition = m_camera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z; //prevents the player from moving on the z-axis
        Vector2 direction = mousePosition - transform.position; //direction from player to mouse
        direction.Normalize(); //prevents player from moving faster when the mouse is far away
        rb.MovePosition(rb.position + direction * moveSpeed * Time.deltaTime); // move rb to mouse as well
         
    }

    public void TakeDamage(int damage)
    {
        currenthealth -= damage;
        Debug.Log("Firefly damaged!");
        if(currenthealth <= 0)
        {
            //Die();
        }
    }

    void Die()
    {
        Debug.Log("Light GONE!");
        lightPlayer.TurnOfftheLight();
        currenthealth = maxhealth; //reset health
        transform.position = Vector3.zero; //respawn to start position

    }

    void FindTheNearestTunnel()
    {
        //Add tunnel system later
        Debug.Log("Looking for nearest tunnel...");
        // tunnel.position = GameObject.FindGameObjectsWithTag("Tunnel");
    }

    void TrytoCollect()
    {
        GameObject[] foodcollectibles = GameObject.FindGameObjectsWithTag("Food");

        foreach (GameObject foodcollectible in foodcollectibles)
        {
            float distance = Vector2.Distance(transform.position,foodcollectible.transform.position);

            if (distance <= 1.5f)
            {
                FoodPeenieWallie food = foodcollectible.GetComponent<FoodPeenieWallie>();
                PlayerInventory inventory = GetComponent<PlayerInventory>();

                if(food != null && inventory != null)
                {
                    inventory.CollecttheFood(food);
                    return;
                }
            }
        }

        GameObject[] stickcollectibles = GameObject.FindGameObjectsWithTag("Stick");

        foreach ( GameObject stickcollectible in stickcollectibles)
        {
            float distance = Vector2.Distance(transform.position, stickcollectible.transform.position);

            if (distance <= 1.5f)
            {
                Stick stick = stickcollectible.GetComponent<Stick>();
                PlayerInventory inventory = GetComponent<PlayerInventory>();

                if (stick != null && inventory != null)
                {
                    inventory.CollecttheStick(stick);
                    return;
                }
            }
        }
    }

    void TryToStunPredator()
    {
        PlayerInventory inventory = GetComponent<PlayerInventory>();

        if (inventory.sticks <= 0) //does player have stick
        {
            Debug.Log("Nah nuh more stick yute");
            return;
        }

        GameObject[] predators = GameObject.FindGameObjectsWithTag("Predator");
        foreach ( GameObject predatorObj in predators)
        {
            float distance = Vector2.Distance(transform.position, predatorObj.transform.position);

            if (distance <= 3f)
            {
                Predator predator = predatorObj.GetComponent<Predator>();
                if (predator != null)
                {
                    inventory.sticks--;
                    predator.Stun();
                    Debug.Log("Predator Stunned");
                    return;
                }
            }
        }
    }
    
}
