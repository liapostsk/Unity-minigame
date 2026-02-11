using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class HurtEnemy : MonoBehaviour
{
    private Animator animator;
    public Player player;

    private void Start()
    {
        player = GameManager.Instance.player;
        animator = GetComponentInParent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("player"))
        {
            animator.SetTrigger("KillJump");
            player._points += 5;
            Invoke("DestroyEnemy", 0.2f);
        }
    }

    private void DestroyEnemy()
    {
        Destroy(transform.parent.gameObject);
    }
}
