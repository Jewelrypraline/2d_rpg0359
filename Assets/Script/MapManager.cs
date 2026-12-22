using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapManeger : MonoBehaviour
{
    [SerializeField]
    private Player player;
    public Player Player { get { return player; } }

    [SerializeField]
    private Tilemap theMap;

    [SerializeField]
    private GameObject playerPrefab;

    [SerializeField]
    private AreaExit[] areExits;
    public AreaExit[] AreExits { get { return areExits; } }

    [SerializeField]
    private Hero[] heroes;
    public Hero[] Heroes { get { return heroes; } set { heroes = value; } }

    public Tilemap TheMap { get {  return theMap; }  }

    public static MapManeger instance;

    private void Awake()
    {
        instance = this;
        if (Setting.IsNewGame)
            GeneratePlayer();
        else
            player = FindPlayer();
        if (Setting.isWarping)
            MovePlayerToSpawnPoint();
    }

    public Player FindPlayer()
    {
        return FindAnyObjectByType<Player>();
    }

    private void GeneratePlayer()
    {
        GameObject playerObj = Instantiate(playerPrefab);
        player = playerObj.GetComponent<Player>();

        Setting.IsNewGame = false;
    }

    private void MovePlayerToSpawnPoint()
    {
        int id = Setting.enterPointId;
        player.transform.position = areExits[id].SpawnPoint.transform.position;
        Setting.isWarping = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
