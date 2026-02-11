using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    public void OnResume()
    {
        GameManager.Instance.player.Pause(); //Reutilizo la funcion que ya veiamos en Player para hacer el pause
    }

    public void OnExit()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0); //volvemos a la escena inicial
    }
    public void OnReset()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //volvemos a la escena inicial
    }
}