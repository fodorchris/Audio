using UnityEngine;
using Unity.AI;

public class Player : MonoBehaviour
{
    public UnityEngine.AI.NavMeshAgent navigator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray target = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hit;
            if (Physics.Raycast(target, out hit))
            {
                navigator.SetDestination(hit.point);
            }
        }
    }
}
