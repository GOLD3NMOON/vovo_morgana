using OpenTK.Core;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using vovo_morgana.Utils;

#pragma warning disable IDE0130
namespace vovo_morgana
{
    public class Program
    {
        private static void Main(string[] args)
        {
            GameWindowSettings gws = GameWindowSettings.Default;
            NativeWindowSettings nws = NativeWindowSettings.Default;

            nws.MinimumClientSize = new(800, 600);
            nws.ClientSize = new(1024, 768);
            nws.Title = "Game";
            nws.NumberOfSamples = 4;
            nws.StartVisible = false;

            using (Window window = new(gws, nws))
            {
                window.IsVisible = true;

                try
                {
                    window.Run();
                }
                catch (Exception err)
                {
                    Utils.Debug.Error(err);
                }
            }

        }
    }
}
