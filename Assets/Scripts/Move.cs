using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    public float speed ; 

    private void Start()
    {
        Destroy(gameObject, 9);
    }
    
    void FixedUpdate()
    {
        transform.position+= Vector3.left *speed * Time.deltaTime; //her frame'de sola hareket etsin.
    }

    public IEnumerator spwnObject()
    {
        yield return new WaitForSeconds(1f);
    }
}
