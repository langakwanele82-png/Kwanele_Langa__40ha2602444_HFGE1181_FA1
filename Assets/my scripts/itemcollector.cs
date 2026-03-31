using UnityEngine;

public class itemcollector : MonoBehaviour
{
    private int cherries = 0;
    private void OnTriggerEnter2D(Collider2D collision)
   {
        if (collision.gameObject.CompareTag("cherry"))
        {
            Destroy(collision.gameObject);
        }
   }
}
