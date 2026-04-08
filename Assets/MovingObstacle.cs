using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MovingObstacle : MonoBehaviour
{
   
    public float speed;
    Vector3 targetPos;
    Vector3 moveDirection;

    public GameObject ways;
    public Transform[] wayPoints;
    int pointIndex;
    int pointCount;
    int direction = 1;

    public float waitDuration;

    private void Awake()
    {
        wayPoints = new Transform[ways.transform.childCount];
        for (int i = 0; i < ways.gameObject.transform.childCount; i++)
        {
            wayPoints[i] = ways.transform.GetChild(i).gameObject.transform;
        }
    }
    private void Start()
    {
        pointIndex = 1;
        pointCount = wayPoints.Length;
        targetPos = wayPoints[pointIndex].transform.position;
        StartCoroutine(waitNextPoint());
    }


    private void Update()
    {

        if (Vector2.Distance(transform.position, targetPos) < 0.05f)
        {
            NextPoint();
        }

    }
    
    void NextPoint()
    {
        
        if (pointIndex == pointCount - 1) // Arraived Last point
        {
            direction = -1;
        }
        if (pointIndex == 0) // Arraived First point
        {
            direction = 1;
        }

        pointIndex += direction;
        targetPos = wayPoints[pointIndex].transform.position;
       
    }
    IEnumerator waitNextPoint()
    {
        yield return new WaitForSeconds(waitDuration);
        DirectionCalculate();
    }
    private void DirectionCalculate()
    {
        moveDirection = (targetPos - transform.position).normalized;
    }


}
