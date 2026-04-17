using LvivPK01GameEngine;
using Raylib_cs;

namespace SpaceInvaders3;

public class Missile : TangibleGameObject
{
    #region Constructors
    public Missile(Point location, Go direction)
    {
        Location = location;
        Direction = direction;
        Body = new GraphicSprite(Raylib.LoadTexture("Resources/missile.png"), 0.015f);
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        var location = Location.Move(Direction);

        if (!Body.IsFullyValidAtLocation(location)) ToDelete = true;
        else Location = location;

        if (IterationCount++ > 120) //missile is armed after 100 iterations
        {
            foreach (var gameObject in SpaceInvadersGame.Current.GameObjects)
            {
                if (gameObject.ToDelete) continue;

                if (gameObject is Missile && !ReferenceEquals(this, gameObject))
                {
                    var otherMissile = (Missile)gameObject;
                    if (Body.IsCollidingAtLocation(Location, otherMissile.Body, otherMissile.Location))
                    {
                        SpaceInvadersGame.Current.Explosion ??= Raylib.LoadSound("Resources/explosion.mp3");
                        SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.Explosion.Value);

                        ToDelete = true;
                        otherMissile.ToDelete = true;
                    }
                }

                if (gameObject is EnemyShip)
                {
                    var enemy = (EnemyShip)gameObject;
                    if (Body.IsCollidingAtLocation(Location, enemy.Body, enemy.Location))
                    {
                        SpaceInvadersGame.Current.Explosion ??= Raylib.LoadSound("Resources/explosion.mp3");
                        SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.Explosion.Value);

                        ToDelete = true;
                        enemy.ToDelete = true;
                        EnemySpawner.EnemiesCount--;
                        ScoreKeeper.DeadEnemiesCount++;
                    }
                }

                if (gameObject is PlayerShip)
                {
                    var player = (PlayerShip)gameObject;
                    if (Body.IsCollidingAtLocation(Location, player.Body, player.Location))
                    {
                        SpaceInvadersGame.Current.Explosion ??= Raylib.LoadSound("Resources/explosion.mp3");
                        SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.Explosion.Value);

                        throw new GameOverException($"You got shot by an enemy missile! Score {ScoreKeeper.DeadEnemiesCount}");
                    }
                }
            }
        }
    }
    public override void Draw()
    {
        Body.Draw(Location);
    }
    public override void Erase()
    {
        Body.Erase(Location, Color.Black);
    }
    #endregion

    #region Properties
    public Point Location { get; set; }
    public GraphicSprite Body { get; set; }
    public Go Direction { get; set; }

    protected int IterationCount { get; set; }
    #endregion
}