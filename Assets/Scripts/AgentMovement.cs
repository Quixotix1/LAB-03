using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AgentMovement : MonoBehaviour
{
    [SerializeField] private float rotationTime;
    [SerializeField] private GameObject target;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;

    private bool isWalking = true;

    private void Start()
    {
        if (agent != null) 
            agent = GetComponent<NavMeshAgent>();
        
        if (animator != null)
            animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isWalking)
        {
            agent.destination = target.transform.position;
        }
        else
        {
            agent.destination = transform.position;
        }
    }

    private IEnumerator RotateTo(Transform target, float rotationTime)
    {
        float elapsed = 0f;

        while (elapsed < rotationTime)
        {
            elapsed += Time.deltaTime;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(target.transform.position, Vector3.up), elapsed / rotationTime);
            yield return null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            isWalking = false;
            animator.SetTrigger("Attack");

            StartCoroutine(RotateTo(other.gameObject.transform, rotationTime));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            isWalking = true;
            animator.SetTrigger("Walk");
        }
    }
}
