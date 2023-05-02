using LvivPK01GameEngine;

namespace CentipedeTimmy
{
    public class Bullet : TangibleGameObject
    {
        #region Contructors
        public Bullet(Point location)
        {
            Location = location;
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var location = Location.Move(DirectionEnum.Up);
            if (location.Violations.IsInViolation) ToDelete = true;
            else Location = location;

            foreach (var gameObject in CentipedeGame.Current!.GameObjects)
            {
                if (gameObject is Mushroom && !gameObject.ToDelete)
                {
                    var mushroom = (Mushroom)gameObject;
                    if (mushroom.Body.IsCollidingAtLocation(mushroom.Location, Location))
                    {
                        mushroom.ToDelete = true;

                        ToDelete = true;
                        return;
                    }
                }

                if (gameObject is Centipede && !gameObject.ToDelete)
                {
                    var centipede = (Centipede)gameObject;

                    for(var i = 0; i < centipede.Body.Count; i++)
                    {
                        var centipedeBodyPoint = centipede.Body[i];
                        
                        //if centipede is hit with the bullet
                        if (centipedeBodyPoint == Location)
                        {
                            //grow a mushroom at the location
                            var mushroom = Mushroom.GrowFromLocation(Location);
                            CentipedeGame.Current.GameObjects.Add(mushroom);

                            //create a new centipede for the tail
                            var newCentipede = new Centipede(centipede.Body.GetRange(0, i), centipede.CentipedeDirection);
                            if (newCentipede.Body.Count > 0)
                            {
                                CentipedeGame.Current.GameObjects.Add(newCentipede);
                                CentipedeGame.Current.CentipedeCount++;
                            }

                            //cut the tail off our centipede
                            for (var j = 0; j < i + 1; j++) centipede.Body.RemoveAt(0);
                            if (centipede.Body.Count <= 0)
                            {
                                centipede.ToDelete = true;
                                CentipedeGame.Current.CentipedeCount--;
                                if (CentipedeGame.Current.CentipedeCount <= 0) throw new GameOverException("You won!");
                            }

                            ToDelete = true;
                            return;
                        }
                    }
                }
            }
        }

        public override void Draw()
        {
            Location.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write('*');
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
        #endregion
    }
}
