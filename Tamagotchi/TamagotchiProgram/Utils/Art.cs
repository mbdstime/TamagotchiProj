namespace Tamagotchi.TamagotchiProgram.Utils;

public static class Art
{
    public static string Get(string type)
    {
        return type switch
        {
            "Cat" => Cat,
            "Dog" => Dog,
            "Pig" => Pig,
            "Slime" => Slime,
            _ => "???"
        };
    }

    private const string Cat = @"
 /\_/\ 
( o.o )
 > ^ <
";

    private const string Dog = @"
  /^ ^\
 / 0 0 \
 V\ Y /V
  / - \
 |    \
 || (__V
";

    private const string Pig = @"
   (\_----_/)
  (  '   '   )
 (   (0 0)    )
  (__________)
";

    private const string Slime = @"
    .----.
  .'      '.
 /  O    O  \
|            |
 \   ----   /
  '.______.' 
";
}