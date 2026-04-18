using LvivPK01GameEngine;
using Raylib_cs;
using System.Numerics;

namespace SpaceInvaders3;

public class EnemyShip : TangibleGameObject
{
    #region Constructors
    public EnemyShip(Point location)
    {
        Location = location;

        Body = new GraphicSprite(Raylib.LoadTexture("Resources/enemy.png"), 0.12f);
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        MissileCooldown--;
        if (MissileCooldown < 0) MissileCooldown = 0;

        if (MissileCooldown == 0 && Random.Shared.Next(10000) <= 4)
        {
            var missile = new Missile(Point.Zero, Go.Down);
            missile.Location = Location.Move(Go.Right, Body.Size.X / 2 - missile.Body.Size.X / 2);
            SpaceInvadersGame.Current.GameObjects.Add(missile);

            MissileCooldown = 1000;

            SpaceInvadersGame.Current.MissileLaunch ??= Raylib.LoadSound("Resources/missile-launch.mp3");
            SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.MissileLaunch.Value);
        }

        var random = Random.Shared.Next(250) + 1;

        //Point location = Location;
        //if (random > 0 && random <= 5) location = location.Move(Go.Up);
        //if (random > 5 && random <= 25) location = location.Move(Go.Down);
        //if (random > 25 && random <= 50) location = location.Move(Go.Left);
        //if (random > 50 && random <= 75) location = location.Move(Go.Right);
        //#pragma warning disable CS1717 // Assignment made to same variable
        //if (random > 75 && random <= 250) location = location; //stay in place
        //#pragma warning restore CS1717 // Assignment made to same variable

        ActionCooldown--;
        if (ActionCooldown <= 0)
        {
            var directionAngle = Random.Shared.NextSingle() * MathF.PI + 1.5f * MathF.PI;
            Velocity = new Vector2(MathF.Sin(directionAngle), MathF.Cos(directionAngle)) * (Random.Shared.NextSingle()*1);

            ActionCooldown = Random.Shared.Next(100) + 100;
        }

        var locationVector = Location.ToVector2();
        locationVector += Velocity;
        var location = new Point(locationVector);

        if (location.Move(Go.Down, Body.Size.Y).Violations.YPlusViolation)
        {
            SpaceInvadersGame.Current.Explosion ??= Raylib.LoadSound("Resources/explosion.mp3");
            SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.Explosion.Value);

            var explosion = new Explosion(SpaceInvadersGame.Current.Player.Location);
            SpaceInvadersGame.Current.GameObjects.Add(explosion);

            if (SpaceInvadersGame.Current.Player.ToDelete != true)
            {
                SpaceInvadersGame.Current.Player.ToDelete = true;
                throw new GameOverException($"An enemy got through! Score {ScoreKeeper.DeadEnemiesCount}", (explosion.IterationsPerFrame + 1) * explosion.Body.Frames.Length);
            }
        }

        if (Body.IsFullyValidAtLocation(location)) Location = location;

        for (var i = 0; i < SpaceInvadersGame.Current.GameObjects.Count; i++)
        {
            var gameObject = SpaceInvadersGame.Current.GameObjects[i];
            if (gameObject.ToDelete) continue;

            if (gameObject is EnemyShip && !ReferenceEquals(this, gameObject))
            {
                var otherEnemy = (EnemyShip)gameObject;
                if (otherEnemy.Body.IsCollidingAtLocation(otherEnemy.Location, Body, Location))
                {
                    SpaceInvadersGame.Current.Explosion ??= Raylib.LoadSound("Resources/explosion.mp3");
                    SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.Explosion.Value);

                    ToDelete = true;
                    otherEnemy.ToDelete = true;
                    EnemySpawner.EnemiesCount -= 2;
                    ScoreKeeper.DeadEnemiesCount += 2;

                    var explosion = new Explosion(otherEnemy.Location);
                    SpaceInvadersGame.Current.GameObjects.Add(explosion);
                }
            }

            if (gameObject is PlayerShip)
            {
                var player = (PlayerShip)gameObject;
                if (player.Body.IsCollidingAtLocation(player.Location, Body, Location))
                {
                    SpaceInvadersGame.Current.Explosion ??= Raylib.LoadSound("Resources/explosion.mp3");
                    SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.Explosion.Value);

                    var explosion = new Explosion(player.Location);
                    SpaceInvadersGame.Current.GameObjects.Add(explosion);

                    ScoreKeeper.DeadEnemiesCount++;

                    SpaceInvadersGame.Current.Player.ToDelete = true;
                    throw new GameOverException($"You collided with an enemy! Score {ScoreKeeper.DeadEnemiesCount}", (explosion.IterationsPerFrame + 1) * explosion.Body.Frames.Length);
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
    public GraphicSprite Body { get; }

    public Vector2 Velocity { get; set; }
    public int ActionCooldown { get; set; }

    protected int MissileCooldown { get; set; }
    #endregion
}