using UnityEngine;

public class Flower : Pickups, ICollectible
{
    public void Collect()
    {
        
        GameManager.instance.GameOver();
    }
}
