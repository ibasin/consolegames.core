using LvivPK01GameEngine;

namespace SpaceInvaders2;

public class Missile : TangibleGameObject
{
    #region Constructors
    public Missile(Point location, Go direction)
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

        if (IterationCount++ > 100) //missile is armed after 100 iterations
        {
            foreach (var gameObject in SpaceInvadersGame.Current.GameObjects)
            {
                if (gameObject is Missile && !ReferenceEquals(this, gameObject))
                {
                    var otherMissile = (Missile)gameObject;
                    if (Location == otherMissile.Location)
                    {
                        ToDelete = true;
                        otherMissile.ToDelete = true;
                    }
                }

                if (gameObject is EnemyShip)
                {
                    var enemy = (EnemyShip)gameObject;
                    if (enemy.Body.IsCollidingAtLocation(enemy.Location, Location))
                    {
                        ToDelete = true;
                        enemy.ToDelete = true;
                        EnemySpawner.EnemiesCount--;
                        ScoreKeeper.DeadEnemiesCount++;
                    }
                }

                if (gameObject is PlayerShip)
                {
                    var player = (PlayerShip)gameObject;
                    if (player.Body.IsCollidingAtLocation(player.Location, Location))
                    {
                        throw new GameOverException($"You got shot by an enemy missile! Score {ScoreKeeper.DeadEnemiesCount}");
                    }
                }
            }
        }
    }
    public override void Draw()
    {
        Location.CorrectViolations().SetCursorPosition();
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Write("|");
    }
    public override void Erase()
    {
        Location.CorrectViolations().SetCursorPosition();
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Write(" ");
    }
    #endregion

    #region Properties
    public Point Location { get; set; }
    public Go Direction { get; set; }
    
    protected int IterationCount { get; set; }
    #endregion
}