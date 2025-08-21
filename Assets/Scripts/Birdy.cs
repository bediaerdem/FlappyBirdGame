using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Birdy : MonoBehaviour
{

    public bool isDead; // Kuþun ölü olup olmadýðýný kontrol etmek için kullanýlacak deðiþken

    public float velocity = 1f; // Speed of the bird
    public Rigidbody2D rb2D; //obje içindeki rigidbodyi alacak deðiþken

    public GameManager managerGame;

    public GameObject DeathScreen;

    void Start()
    {
        //rb2D = GetComponent<Rigidbody2D>();
        Time.timeScale = 1; // Oyun baþlarken normal hýzda baþlasýn
        //DeathScreen.SetActive(false);
        
    }
     
    void Update()
    {
        //týklama inputu al. mobilde otomatik touch inputtur.
        if (Input.GetMouseButtonDown (0))
        {
            //tiklandiginda havada kusu sicrat.
            rb2D.velocity = Vector2.up * velocity; //rb2Dicindeki hiz degiskeni ile
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Eðer kuþ bir çarpýþma algýlarsa
        if (collision.gameObject.name == "ScoreArea")
        {
            managerGame.UpdateScore(); // GameManager'daki UpdateScore metodunu çaðýr
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Eðer kuþ bir çarpýþma algýlarsa
        if (collision.gameObject.tag == "DeathArea") 
        {
            isDead = true; // Kuþ öldü
            Time.timeScale = 0; // Oyun durur direkt

            DeathScreen.SetActive(true); // Ölüm ekranýný aktif et
        }
    }
}
