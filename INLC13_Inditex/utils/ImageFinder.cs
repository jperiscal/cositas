using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using Microsoft.Maui.Media;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Microsoft.Maui.ApplicationModel;

namespace INLC13_Inditex.utils;
public class ImageFinder
{
    public static void FindImageOnScreen(string imagePath)
    {
        // Capturar la pantalla
        //System.Windows.SystemParameters.FullPrimaryScreenHeight;
        //Bitmap screenCapture = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
        //using (Graphics g = Graphics.FromImage(screenCapture))
        //{
        //    g.CopyFromScreen(0, 0, 0, 0, screenCapture.Size, CopyPixelOperation.SourceCopy);
        //}

        // Convertir la captura de pantalla y la imagen de búsqueda a Mat
        Mat templateMat = Cv2.ImRead(imagePath, ImreadModes.Color);
        byte[] desktopImage = INLC13_Inditex.utils.ImageFinder.TakeScreenshotAsync().GetAwaiter().GetResult();
        Mat screenMat = Cv2.ImDecode(desktopImage, ImreadModes.Unchanged);//OpenCvSharp.Extensions.BitmapConverter.ToMat(screenCapture);

        // Realizar la comparación de plantillas
        Mat result = new Mat();
        Cv2.MatchTemplate(screenMat, templateMat, result, TemplateMatchModes.CCoeffNormed);

        // Encontrar la ubicación de la mejor coincidencia
        Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);

        // Si la coincidencia es suficientemente buena, marcar la ubicación
        if (maxVal > 0.8) // Umbral de coincidencia
        {
            Cv2.Rectangle(screenMat, new Rect(maxLoc, templateMat.Size()), Scalar.Red, 2);
            Cv2.ImShow("Resultado", screenMat);
            Cv2.WaitKey();
        }
    }

    /// <summary>
    /// https://learn.microsoft.com/es-es/dotnet/maui/platform-integration/device-media/screenshot?view=net-maui-9.0
    /// </summary>
    /// <returns></returns>
    protected static async Task<byte[]> TakeScreenshotAsync()
    {
        try
        {
            if (Screenshot.Default.IsCaptureSupported)
            {
                IScreenshotResult screen = await Screenshot.Default.CaptureAsync();

                Stream stream = await screen.OpenReadAsync();

                // Convertir Stream en byte[]
                byte[] bytes;
                using (var binaryReader = new BinaryReader(stream))
                {
                    bytes = binaryReader.ReadBytes((int)stream.Length);
                }
                return bytes;
            }
        }
        catch (AggregateException e)
        {
            Console.WriteLine(e.Message);
        }
        return null;
    }

    //public static Bitmap Capture()
    //{
    //    // Obtener el tamaño de la pantalla
    //    Rectangle screenSize = Screen.PrimaryScreen.Bounds;

    //    // Crear un bitmap con el tamaño de la pantalla
    //    Bitmap bitmap = new Bitmap(screenSize.Width, screenSize.Height);

    //    // Crear un objeto Graphics a partir del bitmap
    //    using (Graphics g = Graphics.FromImage(bitmap))
    //    {
    //        // Capturar la pantalla completa
    //        g.CopyFromScreen(screenSize.Location, System.Drawing.Point.Empty, screenSize.Size);
    //    }

    //    return bitmap;
    //}
}


