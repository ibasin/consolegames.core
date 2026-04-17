//using LvivPK01GameEngine;

//namespace SpaceInvaders3;

//public class EnemyShip : TangibleGameObject
//{
//    #region Constructors
//    public EnemyShip(Point location)
//    {
//        Location = location;

//        Body = new ConsoleSprite();

//        //Line 0
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '<', ConsoleColor.Red));
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), ' ', ConsoleColor.Red, ConsoleColor.Red));
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), ' ', ConsoleColor.Red, ConsoleColor.Red));
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 0), ' ', ConsoleColor.Red, ConsoleColor.Red));
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 0), '>', ConsoleColor.Red));

//        //Line 1
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '\\', ConsoleColor.Red));
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), ' ', ConsoleColor.Red, ConsoleColor.Red));
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 1), '/', ConsoleColor.Red));

//        //Line 2
//        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), 'V', ConsoleColor.Red));
//    }
//    #endregion

//    #region Overrides
//    public override void Update()
//    {
//        MissileCooldown--;
//        if (MissileCooldown < 0) MissileCooldown = 0;

//        if (MissileCooldown == 0 && Random.Shared.Next(100) <= 4)
//        {
//            var missile = new Missile(Location.Move(Go.Down, 4).Move(Go.Right, 2), Go.Down);
//            SpaceInvadersGame.Current!.GameObjects.Add(missile);

//            MissileCooldown = 4;
//        }

//        var random = Random.Shared.Next(150) + 1;

//        Point location = Location;
//        if (random > 0 && random <= 5) location = location.Move(Go.Up);
//        if (random > 5 && random <= 25) location = location.Move(Go.Down);
//        if (random > 25 && random <= 50) location = location.Move(Go.Left);
//        if (random > 50 && random <= 75) location = location.Move(Go.Right);
//        //if (random > 75 && random <= 150) location = location; //stay in place

//        if (location.Move(Go.Down, 2).Violations.YPlusViolation) throw new GameOverException($"An enemy got through! Score {ScoreKeeper.DeadEnemiesCount}");

//        if (Body.IsFullyValidAtLocation(location)) Location = location;

//        foreach (var gameObject in SpaceInvadersGame.Current!.GameObjects)
//        {
//            if (gameObject is EnemyShip && !ReferenceEquals(this, gameObject))
//            {
//                var otherEnemy = (EnemyShip)gameObject;
//                if (otherEnemy.Body.IsCollidingAtLocation(otherEnemy.Location, Body, Location))
//                {
//                    ToDelete = true;
//                    otherEnemy.ToDelete = true;
//                    EnemySpawner.EnemiesCount -= 2;
//                    ScoreKeeper.DeadEnemiesCount += 2;
//                }
//            }

//            if (gameObject is PlayerShip)
//            {
//                var player = (PlayerShip)gameObject;
//                if (player.Body.IsCollidingAtLocation(player.Location, Body, Location))
//                {
//                    ScoreKeeper.DeadEnemiesCount++;
//                    throw new GameOverException($"You collided with an enemy! Score {ScoreKeeper.DeadEnemiesCount}");
//                }
//            }
//        }

//    }
//    public override void Draw()
//    {
//        Body.Draw(Location);
//    }
//    public override void Erase()
//    {
//        Body.Erase(Location, ConsoleColor.Black);
//    }
//    #endregion

//    #region Properties
//    public Point Location { get; set; }
//    public ConsoleSprite Body { get; }

//    protected int MissileCooldown { get; set; }
//    #endregion
//}