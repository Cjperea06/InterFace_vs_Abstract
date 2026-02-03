using System;
using System.Numerics;

public interface IAttack
{
    void Attack();
}
public abstract class Character
{
    public abstract void CharactersName();
    public void Name()
    {
        Console.WriteLine("The Characters name is Bob");
    }
}

public class Player : IAttack
{
    public void Attack()
    {
        Console.WriteLine("Player attacks the monster for 35");
    }

}

public class Characters : Character
{
    public override void CharactersName()
    {
        Console.WriteLine("The characters name is Bob");
    }

}


class program
{
    static void Main(string[] args)
    {
      Player player = new Player();
        player.Attack();

        Characters character = new Characters();
        character.CharactersName();
        
    }
}