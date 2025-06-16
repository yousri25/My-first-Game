using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class coincollector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int coin = 0;
    public TextMeshProUGUI cointext;
    public AudioClip clip;
    public AudioClip clip2;
    public AudioSource source;
    public GameObject wintext;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "coin")
        {
            coin++;
            cointext.text="Coin:"+coin.ToString();
            Debug.Log(coin);
            Destroy(other.gameObject);
            pickup();
        }
        if (coin == 5)
        {
            Debug.Log("You WIN");
            wintext.SetActive(true);
            winsound();
        }
    }
    void pickup()
    {
        source.PlayOneShot(clip);
    }
    void winsound()
    {
        source.PlayOneShot(clip2);
    }
}
