using MonoGameLibrary;
using PongPass.Scenes;

namespace PongPass;

public class Game1 : Core
{
    public Game1() : base("PongPass", 1280, 720, false)
    {
    }

    protected override void Initialize()
    {
        base.Initialize();
        ChangeScene(new TitleScene());
    }
}
