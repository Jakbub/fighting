int PlayerHP = 100;
int EnemyHP = 100;

string playerName = "Player";
string enemyname = "Enemy";

Console.WriteLine("Let the fight begin");
Console.ReadLine();
Thread.Sleep(1000);
Console.Clear();

while (PlayerHP > 0 && EnemyHP > 0)
{
    Console.WriteLine("New round");
    Thread.Sleep(1000);
    
    int Playerdamage = Random.Shared.Next(15);
    EnemyHP -= Playerdamage;
    EnemyHP = Math.Max(0, EnemyHP);
    Console.WriteLine($"{playerName} does {Playerdamage} to {enemyname}");

    int enemydamage = Random.Shared.Next(15);
    PlayerHP -= enemydamage;
    PlayerHP = Math.Max(0, PlayerHP);
    Console.WriteLine($"{enemyname} does {enemydamage} to {playerName}");

    Console.WriteLine($"{playerName}: {PlayerHP} {enemyname}: {EnemyHP}");

    Console.WriteLine("Tap enter to continue");
    Console.ReadLine();
}
Console.Clear();

Console.WriteLine("The fight is over");
Thread.Sleep(1000);
Console.Clear();
Thread.Sleep(1000);

if (PlayerHP == 0 & EnemyHP == 0)
{
    Console.WriteLine("Tie");
}
else if (EnemyHP == 0)
{
    Console.WriteLine("Congrats, You won");
}
else
{
    Console.WriteLine("You lose :C");
}

Thread.Sleep(1000);
Console.WriteLine("Tap enter to end");
Console.ReadLine();