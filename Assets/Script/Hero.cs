using System;
using UnityEngine;

public class Hero : MonoBehaviour
{
    [SerializeField]
    private string heroName;
    public string HeroName
    {
        get { return heroName; }
        set { heroName = value; }
    }

    [SerializeField]
    private int level = 1;
    public int Level
    {
        get { return level; }
        set { level = value; }
    }

    [SerializeField]
    private int curExp = 1;
    public int CurExp
    {
        get { return curExp; }
        set { curExp = value; }
    }

    [SerializeField]
    private int curHp = 10;
    public int CurHp
    {
        get { return curHp; }
        set { curHp = value; }
    }

    [SerializeField]
    private int maxHp = 100;
    public int MaxHp
    {
        get { return maxHp; }
        set { maxHp = value; }
    }

    [SerializeField]
    private int curMp = 10;
    public int CurMp
    {
        get { return curMp; }
        set { curMp = value; }
    }

    [SerializeField]
    private int maxMp = 0;
    public int MaxMp
    {
        get { return maxMp; }
        set { maxMp = value; }
    }

    [SerializeField]
    private int strength = 1;
    public int Strength
    {
        get { return strength; }
        set { strength = value; }
    }

    [SerializeField]
    private int defence = 1;
    public int Defence
    {
        get { return defence; }
        set { defence = value; }
    }

    [SerializeField]
    private int wpnPwr;
    public int WpnPwr
    {
        get { return wpnPwr; }
        set { wpnPwr = value; }
    }

    [SerializeField]
    private int armrPwr;
    public int ArmrPwr
    {
        get { return armrPwr; }
        set { armrPwr = value; }
    }

    [SerializeField]
    private int epWpnId;
    public int EpWpnId
    {
        get { return epWpnId; }
        set { epWpnId = value; }
    }

    [SerializeField]
    private int eqArmrId;
    public int EqArmrId
    {
        get { return eqArmrId; }
        set { eqArmrId = value; }
    }
    
    [SerializeField]
    private Sprite charImage;
    public Sprite CharImage
    {
        get { return charImage; }
        set { charImage = value; }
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
