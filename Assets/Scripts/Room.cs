using UnityEngine;

public class Room : MonoBehaviour
{
    //Declaración de variables
    [SerializeField] private GameObject[] wallDoor; // 0 - top; 1 - down; 2 - left; 3 - right
    
    [SerializeField] private GameObject[] door; // 0 - top; 1 - down; 2 - left; 3 - right
    [SerializeField] private GameObject[] torches; // 0 - top; 1 - down; 2 - left; 3 - right
    [SerializeField] private GameObject[] decos;
    bool connected;

    public void UpdateRoom(bool[] status)
    {
        int R = Random.Range(0,4);
        decos[R].SetActive(true);
        decos[R].transform.rotation = Quaternion.Euler(0, Random.Range(0,4) * 90, 0);

        connected = false;
        for(int i = 0; i< status.Length; i++)
        {
            wallDoor[i].SetActive(!status[i]);
            torches[i].SetActive(status[i]);
            // door[i].SetActive(status[i]);
            if (status[i])
                connected = true;
        }

        if(!connected)
            Destroy(gameObject);
    }
}
