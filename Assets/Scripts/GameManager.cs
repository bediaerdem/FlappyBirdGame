using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{

    public int score;

    public TextMeshProUGUI ScoreText;

    void Awake()
    {
        Screen.SetResolution(540, 960, false); // 9:16 mobil boyut, full screen deðil
    }

    // Start is called before the first frame update
    void Start()
    {
        score = 0; // oyun basladýgýnda skor sýfýr olsun
        ScoreText.text = score.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateScore()
    {
        score++;
        ScoreText.text = score.ToString();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0); // 0. sahneyi en bastaki sahneyi yeniden yükler
    }

    public void QuitGame()
    {
        Application.Quit(); // oyunu kapatýr
        
    }
}
