using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weaponmanager : MonoBehaviour
{
    public Animator anim;

    public Playermovement player;
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        if (x == 0 && y == 0)
        {

            anim.SetBool("idle", true);
            anim.SetBool("run", false);
            anim.SetBool("walk", false);
        }
        else
        {
            if (player.isWalking == false)
            {
                anim.SetBool("idle", false);
                anim.SetBool("run", true);
                anim.SetBool("walk", false);
            }
            if (player.isWalking == true)
            {
                anim.SetBool("idle", false);
                anim.SetBool("run", false);
                anim.SetBool("walk", true);
            }
            
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            anim.SetTrigger("inspect");
        }
   
    }
}
