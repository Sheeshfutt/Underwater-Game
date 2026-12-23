using Unity.VisualScripting;
using UnityEngine;

public class MyScript : MonoBehaviour
{
    public int Speed = 0;
    public float Sprint;
    public bool On;
    public string TheEvilBaboonThatCameFromTheSea = "The Evil Baboon That Came From The Sea: Act 1";
    public GameObject Gargamel;
    public Rigidbody2D Rabbi;

    private void Start()
    {
        Shlomo67();
        if (Gargamel.GetComponent<Rigidbody2D>() == true)
        {
            Debug.Log("Rigigigigigihihihi");
            //Rabbi = Gargamel.GetComponent<Rigidbody2D>();
        }
        else
        {
            Debug.Log("NO");
        }
    }

    private void Update()
    {
        if (On == true)
        {
            Shlomo67();
        }
        
    }

    public void Shlomo67()
    {
        Speed = Speed + 1;
    }
}
