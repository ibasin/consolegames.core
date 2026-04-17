using Raylib_cs;
using System.Numerics;

namespace LvivPK01GameEngine;

public abstract class GraphicGame : Game
{
    #region Constrcutors
    protected GraphicGame(string name) : base(name) { }
    #endregion

    #region Properties
    public static GraphicKeyboardManager KeyboardManager { get; } = new();
    #endregion

}

public abstract class GraphicGame<TGame> : GraphicGame where TGame : GraphicGame<TGame>
{
    #region Constructors
    protected GraphicGame(string name, int width, int height, Color backgroundColor) : base(name)
    {
        WindowWidth = width;
        WindowHeight = height;
        BackgroundColor = backgroundColor;

        Raylib.InitWindow(width, height, name);
        Raylib.InitAudioDevice();
        Raylib.SetExitKey(KeyboardKey.Null);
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
                KeyboardManager.Update();

                Raylib.BeginDrawing();
                Raylib.ClearBackground(BackgroundColor);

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
            //Delete kills
            foreach (var gameObject in GameObjects.Where(x => x.ToDelete).ToArray())
            {
                if (gameObject is TangibleGameObject tangibleGameObject) tangibleGameObject.Erase();
                GameObjects.Remove(gameObject);
            }

            for (var i = 0; i < ex.DelayIterations; i++)
            {
                Raylib.BeginDrawing();
                Raylib.ClearBackground(BackgroundColor);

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

            if (ex.Message != "")
            {
                ShowMessage(ex.Message);

                while (!Raylib.WindowShouldClose())
                {
                    Raylib.PollInputEvents();
                }
            }
        }
        return this;
    }
    public virtual void ShowMessage(string text)
    {
        Raylib.BeginDrawing();

        Raylib.ClearBackground(Color.Black);

        const int fontSize = 40;
        int textWidth = Raylib.MeasureText(text, fontSize);
        var textLocation = Point.WindowCenter.Move(Go.Left, textWidth / 2).Move(Go.Up, fontSize / 2);
        Raylib.DrawText(text, textLocation.X, textLocation.Y, fontSize, Color.White);

        Raylib.EndDrawing();
    }

    public virtual void ShowSplashScreen(string imagePath, int milliseconds)
    {
        //draw background
        Raylib.BeginDrawing();
        var texture = Raylib.LoadTexture(imagePath);
        var hScale = (float)Current.WindowWidth / texture.Width;
        var vScale = (float)Current.WindowHeight / texture.Height;

        if (hScale <= vScale)
        {
            var vOffset = (Current.WindowHeight - texture.Height * hScale) / 2;
            Raylib.DrawTextureEx(texture, new Vector2(0, vOffset), 0, hScale, Color.White);
        }
        else
        {
            var hOffset = (Current.WindowWidth - texture.Width * vScale) / 2;
            Raylib.DrawTextureEx(texture, new Vector2(hOffset, 0), 0, vScale, Color.White);
        }

        Raylib.EndDrawing();

        Thread.Sleep(milliseconds);
    }

    public virtual void PlaySound(Sound sound)
    {
        Raylib.PlaySound(sound);
    }
    public virtual void PlaySound(string soundPath)
    {
        var sound = Raylib.LoadSound(soundPath);
        PlaySound(sound);        
    }
    #endregion

    #region Properties
    public static TGame Current => (TGame)CurrentInternal;
    public Color BackgroundColor { get; set; }
    #endregion
}