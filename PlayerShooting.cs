using System.Collections;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{

    public Transform firepos;
    public GameObject bullet;

    public float timeBetweenshots;
    private bool canshot = true;
    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
       }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canshot)
        {
            Shoot();
            
        }

    }


    public void Shoot()
    {
        anim.SetTrigger("Shoot");
        Audiomanager.instance.PlaySfx(3);
        Instantiate(bullet, firepos.position, firepos.rotation);
        StartCoroutine(Shootdelay());
    }

    IEnumerator Shootdelay()
    {
        canshot = false;
        yield return new WaitForSeconds(timeBetweenshots);
        canshot = true;
    }
}
