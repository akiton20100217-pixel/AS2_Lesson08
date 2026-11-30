using UnityEngine;

public class GameManager : MonoBehaviour
{
    public player _player;
    
    
    void Awake()
    {
        _player = new player("Player");
    }

    void Start()
    {
       _player = new player("Player1");
    }

    void Update()
    {
        _player.Update();
        
        _player.position += new Vector3(5 * Time.deltaTime, 0, 0);
    }
}
