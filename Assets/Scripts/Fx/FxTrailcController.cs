using System.Collections;
using UnityEngine;

public class FxTrailcController : MonoBehaviour
{

    [SerializeField] float speed;

    [SerializeField] float verticalAmplitude = 0.1f;
    [SerializeField] float verticalFrequency = 2f;
    [SerializeField] int countContackt = 2;
    Vector2 dirction;


    private float baseY;
    private void Start()
    {
        dirction = Vector2.right;
        baseY = transform.position.y;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Left"))
        {
            dirction = Vector2.right;
            countContackt--;

        } else if(collision.CompareTag("Right"))
        {
            dirction = Vector2.left;
            countContackt--;
        } 
            
         if(countContackt <= 0)
          {
                Destroy(gameObject, 0.3f);
          }
          
    }


    private void Update()
    {
        Move();

        
    }
  

    void Move()
    {
        transform.position += (Vector3)dirction * speed * Time.deltaTime;
        float yOffset = baseY + Mathf.Sin(Time.time * verticalFrequency) * verticalAmplitude;
        transform.position = new Vector3(transform.position.x, yOffset, transform.position.z);
    }
   
}
