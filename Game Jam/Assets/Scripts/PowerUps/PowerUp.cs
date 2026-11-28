using UnityEngine;


public enum Rarity
{
    Common,
    Rare,
    Epic, 
    Legendary
}
public enum PowerUpEffect
{
    IncreaseDamage,
    IncreaseHealth,
    IncreaseMoveSpeed
}










[CreateAssetMenu(fileName = "PowerUpScript", menuName = "Scriptable Objects/PowerUpScript")]
public class PowerUp : ScriptableObject
{
    public string displayName;
    [TextArea] public string description;
    public Rarity rarity;
    public Sprite icon;
    public PowerUpEffect effect;
    public float amount;
}
