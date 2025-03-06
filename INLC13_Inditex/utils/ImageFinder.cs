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
using Microsoft.Maui.ApplicationModel;

namespace INLC13_Inditex.utils;
public class ImageFinder
{
    public static System.Windows.Rect FindImageOnScreen(string imagePath)
    {
        // Convertir la captura de pantalla y la imagen de búsqueda a Mat
        Mat templateMat = Cv2.ImRead(imagePath, ImreadModes.Color);

        var screenBitmap = Capture();
        var screenMat = OpenCvSharp.Extensions.BitmapConverter.ToMat(screenBitmap);
        //byte[] desktopImage = Capture();// INLC13_Inditex.utils.ImageFinder.TakeScreenshotAsync().GetAwaiter().GetResult();
        // Convertir a 3 canales si es necesario
        if (screenMat.Channels() == 4)
        {
            Cv2.CvtColor(screenMat, screenMat, ColorConversionCodes.BGRA2BGR);
        }

        Mat screenshot = screenMat.Clone();

        // Asegurar mismo tipo
        if (screenshot.Type() != templateMat.Type())
        {
            screenshot.ConvertTo(screenshot, templateMat.Type());
        }

        //screenMat.AssignTo(screenshot, templateMat.Type());

        //Mat screenMat = Cv2.ImDecode(desktopImage, ImreadModes.Unchanged);//OpenCvSharp.Extensions.BitmapConverter.ToMat(screenCapture);

        // Realizar la comparación de plantillas
        Mat result = new Mat();
        result = screenshot.MatchTemplate(templateMat, TemplateMatchModes.CCoeffNormed);

        // Encontrar la ubicación de la mejor coincidencia
        Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);

        // Si la coincidencia es suficientemente buena, marcar la ubicación
        OpenCvSharp.Rect rect = new OpenCvSharp.Rect(maxLoc, templateMat.Size());
        if (maxVal > 0.8) // Umbral de coincidencia
        {
            Cv2.Rectangle(screenMat, rect, Scalar.Red, 2);
            //Cv2.ImShow("Resultado", screenMat);
            
            //Cv2.WaitKey();
        }
        return new System.Windows.Rect(rect.X, rect.Y, rect.Width, rect.Height);
    }

    /// <summary>
    /// https://learn.microsoft.com/es-es/dotnet/maui/platform-integration/device-media/screenshot?view=net-maui-9.0
    /// </summary>
    /// <returns></returns>
    protected static async Task<byte[]> TakeScreenshotAsync()
    {
        try
        {
            if (Microsoft.Maui.Media.Screenshot.IsCaptureSupported)
            {
                IScreenshotResult screen = await Microsoft.Maui.Media.Screenshot.Default.CaptureAsync();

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

    public static Bitmap Capture()
    {
        // Obtener el tamaño de la pantalla
        Rectangle screenSize = System.Windows.Forms.Screen.PrimaryScreen.Bounds;

        // Crear un bitmap con el tamaño de la pantalla
        Bitmap bitmap = new Bitmap(screenSize.Width, screenSize.Height);

        // Crear un objeto Graphics a partir del bitmap
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            // Capturar la pantalla completa
            g.CopyFromScreen(screenSize.Location, System.Drawing.Point.Empty, screenSize.Size);
        }
        return bitmap;
        //using (MemoryStream ms = new MemoryStream())
        //{
        //    bitmap.Save(ms, ImageFormat.Png);
        //    return ms.ToArray();
        //}
    }
}


