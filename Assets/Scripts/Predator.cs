using UnityEngine;


public class Predator : MonoBehaviour
{
    public float chaseDistance = 5f;
    public float moveSpeed = 4f;

    public float stunDuration = 3f;
    private Transform player;
    private bool stunned = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null || stunned)
        {
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if(distance <= chaseDistance)
        {
            Vector2 direction = player.position - transform.position;
            direction.Normalize();
            transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
        }
    }

    public void Stun()
    {
        if (!stunned)
        {
            StartCoroutine (StunTimer());
        }
    }
   

    System.Collections.IEnumerator StunTimer()
    {
        stunned = true;
        yield return new WaitForSeconds(stunDuration);
        stunned = false;

    }
}
