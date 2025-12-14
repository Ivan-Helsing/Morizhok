using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class InteractionsAI : MonoBehaviour
{

    [SerializeField] Transform target;
    [SerializeField] float chaseRange = 5f;

    public float enemyDPS;

    NavMeshAgent navMeshAgent;
    float distanceToTarget = Mathf.Infinity;

    // Start is called before the first frame update
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        Chasing();
    }

    private void Chasing()
    {
        distanceToTarget = Vector3.Distance(target.position, transform.position);

        if(distanceToTarget <= chaseRange)
        {
            navMeshAgent.SetDestination(target.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {

            EnvironmentInteractions environmentInteractions = FindObjectOfType<EnvironmentInteractions>();
            if (environmentInteractions.GetEnemyTouch()) { return; }
            environmentInteractions.SetEnemyTouch(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {

            EnvironmentInteractions environmentInteractions = FindObjectOfType<EnvironmentInteractions>();
            environmentInteractions.SetEnemyTouch(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }

}
