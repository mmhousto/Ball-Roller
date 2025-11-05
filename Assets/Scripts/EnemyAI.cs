using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{

    private Transform player;
    private NavMeshAgent ai;
    private bool squashed = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ai = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        //Vector2 direction = player.position - transform.position;
        if (player == null) return;

        ai.SetDestination(player.transform.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!squashed && collision.gameObject.CompareTag("Player"))
        {
            // GameOver
            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            squashed = true;
            other.GetComponent<Rigidbody>().AddForce(Vector3.up * 10, ForceMode.Impulse);
            Destroy(gameObject, 0.5f);
        }
    }
}
