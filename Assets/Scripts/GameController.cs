using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    Vector2 checkPointPos;
    Rigidbody2D PlayerRb;
    TrailRenderer TrailRenderer;



    public void Awake()
    {
        PlayerRb = GetComponent<Rigidbody2D>(); 
        TrailRenderer = GetComponent<TrailRenderer>();
    }
    private void Start() 
    {
       checkPointPos = transform.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    public void UpdateCheckPoint(Vector2 pos)
    {
        checkPointPos = pos;
    }

    public void Die()
    {
        StartCoroutine(Respawn(0.5f));
    }

    IEnumerator Respawn(float duration)
    {
        //deactivate all these things
        PlayerRb.simulated = false;
        PlayerRb.linearVelocity = new Vector2(0,0);
        TrailRenderer.enabled = false;    
        transform.localScale = new Vector3(0, 0, 0);
        yield return new WaitForSeconds(duration);

        //Respawn the  player to the checkpoint
        transform.position = checkPointPos;

        //Activate all these things
        transform.localScale = new Vector3(1,1,1);
        PlayerRb.simulated = true;  
        TrailRenderer.enabled = true;
        
    }


    

    
}
