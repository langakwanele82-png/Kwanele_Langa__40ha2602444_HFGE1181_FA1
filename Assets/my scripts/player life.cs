using UnityEngine;

public class playerlife : MonoBehaviour
{
    private Animator anim;
    private void Strat()
    {
        anim = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            Die();
        }
    }

    private void Die()
    {
       anim.SetTrigger("death");
    }
    
}
