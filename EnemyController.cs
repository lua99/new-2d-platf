using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform pointA, pointB;
    public int speed;
    private Vector3 currentTarget;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position == pointA.position)
        {
            currentTarget = pointB.position;
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (transform.position == pointB.position)
        {
            currentTarget = pointA.position;
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }

        transform.position = Vector3.MoveTowards(transform.position, currentTarget, speed * Time.deltaTime);
            



    }
}
