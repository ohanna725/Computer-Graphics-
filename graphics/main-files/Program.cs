using OpenTK.Windowing.Desktop;

var settings = new NativeWindowSettings
{
    ClientSize = new(1000, 700),
    Title = "Asteroid Watch"
};

using var window = new MainWindow(GameWindowSettings.Default, settings);
window.Run();
