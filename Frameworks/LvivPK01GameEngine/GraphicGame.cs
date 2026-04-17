using Raylib_cs;

namespace LvivPK01GameEngine;

public abstract class GraphicGame<TGame> : Game where TGame : GraphicGame<TGame>
{
    #region Constructors
    protected GraphicGame(string name, int width, int height, Color initialBackgroundColor) : base(name)
    {
        WindowWidth = width;
        WindowHeight = height;

        Raylib.InitWindow(width, height, name);

        Raylib.BeginDrawing();
        Raylib.ClearBackground(initialBackgroundColor);
        Raylib.EndDrawing();
    }
    #endregion

    #region Overrides
    public override void Dispose()
    {
        Raylib.CloseWindow();
    }
    public override int WindowWidth { get; }
    public override int WindowHeight { get; }
    #endregion

    #region Methods
    public virtual IDisposable Run()
    {
        //Initial show all objects
        foreach (var gameObject in GameObjects)
        {
            if (gameObject is TangibleGameObject tangibleGameObject) tangibleGameObject.Draw();
        }

        try
        {
            while (!Raylib.WindowShouldClose())
            {
                //Run keyboard manager
                //KeyboardManager.Update();

                Raylib.BeginDrawing();

                //Round-robin pre-update all game objects
                foreach (var gameObject in GameObjects.ToArray()) gameObject.PreUpdate();

                //Round-robin update all game objects
                foreach (var gameObject in GameObjects.ToArray())
                {
                    var tangibleGameObject = gameObject as TangibleGameObject;

                    tangibleGameObject?.Erase();
                    gameObject.Update();
                    tangibleGameObject?.Draw();
                }

                //Round-robin post-update all game objects
                foreach (var gameObject in GameObjects.ToArray()) gameObject.PostUpdate();

                //Delete kills
                foreach (var gameObject in GameObjects.Where(x => x.ToDelete).ToArray())
                {
                    if (gameObject is TangibleGameObject tangibleGameObject) tangibleGameObject.Erase();
                    GameObjects.Remove(gameObject);
                }

                Raylib.EndDrawing();

                Thread.Sleep(IterationSleep);
            }
        }
        catch (GameOverException ex)
        {
            //Console.BackgroundColor = ConsoleColor.Black;
            //Console.ForegroundColor = ConsoleColor.Green;
            //Console.Clear();
            //Console.SetCursorPosition((Current.WindowWidth - ex.Message.Length) / 2, Current.WindowHeight / 2);
            //Console.WriteLine(ex.Message);
            //Console.ReadLine();
        }
        return this;
    }
    #endregion

    #region Properties
    public static TGame Current => (TGame)CurrentInternal;
    #endregion
}