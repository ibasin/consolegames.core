namespace LvivPK01GameEngine;

public abstract class ConsoleGame : Game
{
    #region Constrcutors
    protected ConsoleGame(string name) : base(name) { }
    #endregion

    #region Properties
    public static ConsoleKeyboardManager KeyboardManager { get; } = new();
    #endregion
}

public abstract class ConsoleGame<TGame> : ConsoleGame where TGame : ConsoleGame<TGame>
{
    #region Constructors
    protected ConsoleGame(string name) : base(name)
    {
        //Set name
        Console.Title = Name;

        //Set console to Unicode
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        //Hide Cursor make bg black
        Console.BackgroundColor = ConsoleColor.Black;
        Console.CursorVisible = false;

        IterationSleep = 50;
    }
    #endregion

    #region Overrides
    public override int WindowWidth => Console.WindowWidth;
    public override int WindowHeight => Console.WindowHeight;
    #endregion

    #region Methods
    public virtual void Run()
    {
        //Initial show all objects
        foreach (var gameObject in GameObjects)
        {
            if (gameObject is TangibleGameObject tangibleGameObject) tangibleGameObject.Draw();
        }

        try
        {
            while (true)
            {
                KeyboardManager.Update();
                RunSingleIterationWithoutKeyboard();
            }
        }
        catch (GameOverException ex)
        {
            //Delete kills
            foreach (var gameObject in GameObjects.Where(x => x.ToDelete).ToArray())
            {
                if (gameObject is TangibleGameObject tangibleGameObject) tangibleGameObject.Erase();
                GameObjects.Remove(gameObject);
            }

            for (var i = 0; i < ex.DelayIterations; i++)
            {
                try
                {
                    RunSingleIterationWithoutKeyboard();
                }
                catch (Exception)
                {
                    //Ignore
                }
            }

            if (ex.Message != "")
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Clear();
                Console.SetCursorPosition((Current.WindowWidth - ex.Message.Length) / 2, Current.WindowHeight / 2);
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }
        }
    }
    protected virtual void RunSingleIterationWithoutKeyboard()
    {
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

        Thread.Sleep(IterationSleep);
    }
    #endregion

    #region Properties
    public static TGame Current => (TGame)CurrentInternal;
    #endregion
}