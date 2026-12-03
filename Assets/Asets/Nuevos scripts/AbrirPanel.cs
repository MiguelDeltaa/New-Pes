using UnityEngine;

public class AbrirPanel : MonoBehaviour
{
    public GameObject panel;        // El panel que se abre (ajustes)
    public GameObject[] ocultar;    // Lo que se oculta mientras esta abierto (el panel de abajo)

    public void Abrir()
    {
        panel.SetActive(true);
        foreach (var o in ocultar) o.SetActive(false);
    }

    public void Cerrar()
    {
        panel.SetActive(false);
        foreach (var o in ocultar) o.SetActive(true);
    }

    public void Alternar()
    {
        if (panel.activeSelf) Cerrar(); else Abrir();
    }
}