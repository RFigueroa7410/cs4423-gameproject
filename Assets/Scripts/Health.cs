using UnityEngine;

public class Health : MonoBehaviour
{
    public Creature creature;
    public int hp;
    public void receiveDamage()
    {
        hp--;
        if (hp <= 0){creature.Die();}
    }
}
