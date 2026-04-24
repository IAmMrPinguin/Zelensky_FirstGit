using System.Windows.Media.Imaging;

namespace DailyExchangeGit.Infrastructures;

public static class Utils
{
    // загрузка файла в Image
    public static BitmapImage GetImageFromFile(string fileName) {
        var bi = new BitmapImage();
        bi.BeginInit();
        bi.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
        bi.CacheOption = BitmapCacheOption.OnLoad;
        bi.UriSource = new Uri(fileName, UriKind.RelativeOrAbsolute);
        bi.EndInit();

        return bi;
    } // GetImageFromFile
} // class Utils
