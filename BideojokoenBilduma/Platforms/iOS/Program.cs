using ObjCRuntime;
using UIKit;

namespace BideojokoenBilduma
{
    /// <summary>
    /// Apple plataformetako programaren sarrera-puntua.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Aplikazioaren sarrera-puntu nagusia: sistemari aplikazioa abiarazteko eskatzen dio,
        /// AppDelegate klasea ordezkari gisa erabiliz.
        /// </summary>
        /// <param name="argumentuak">Komando-lerroko argumentuak.</param>
        static void Main(string[] argumentuak)
        {
            UIApplication.Main(argumentuak, null, typeof(AppDelegate));
        }
    }
}
