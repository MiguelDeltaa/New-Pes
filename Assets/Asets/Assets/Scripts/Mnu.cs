using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Mnu : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
public void cambio()
{
    SceneManager.LoadScene(0);

}
public void cambio2()
{
    SceneManager.LoadScene(1);

}
    public void nivel2()
    {
        SceneManager.LoadScene(2);

    }
    public void nivel3()
    {
        SceneManager.LoadScene(3);

    }
}

