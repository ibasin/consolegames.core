using LvivPK01GameEngine;

namespace DungeonFighter;

public class Arrow : TangibleGameObject
{
    #region Constructors
    public Arrow(Point location, Go direction)
    {
        Location = location;
        Direction = direction;
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        var location = Location.Move(Direction);

        if (location.Violations.IsInViolation) ToDelete = true;
        else Location = location;

        var enemies = DungeonFighterGame.Current!.Enemies;
        for (var i = 0; i < enemies.Count; i++)
        {
            var enemy = enemies[i];
            if (enemy.Body.IsCollidingAtLocation(enemy.Location, Location))
            {
                enemy.ToDelete = true;
                DungeonFighterGame.Current.Enemies.Remove(enemy);
                i--;
                DungeonFighterGame.Current.EnemiesKilled += 1;
                ToDelete = true;
            }
        }
    }
    public override void Draw()
    {
        Location.SetCursorPosition();
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Black;
        if (Direction == Go.Right || Direction == Go.Left) Console.Write('_');
        else Console.Write("|");
    }
    public override void Erase()
    {
        Location.SetCursorPosition();
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Write(' ');
    }
    #endregion

    #region Properties
    public Point Location { get; set; }
    public Go Direction { get; set; }
    #endregion
}