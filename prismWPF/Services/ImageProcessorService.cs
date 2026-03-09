    using prismWPF.Interfaces;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace prismWPF.Services
{
    public class ImageProcessorService : IImageProcessor
    {
    
            public Action<bool> ImageProcessedEvent { get; set; }
            public bool IsImageProcess { get; private set; }

            public BitmapSource OriginalImage { get; private set; }
            public BitmapSource RedImage { get; private set; }
            public BitmapSource BlueImage { get; private set; }
            public BitmapSource GreenImage { get; private set; }

            public void ProcessImage(BitmapSource source)
            {
                try
                {
                    IsImageProcess = false;
                    OriginalImage = source;

                    RedImage = ApplyColorFilter(source, Colors.Red);
                    GreenImage = ApplyColorFilter(source, Colors.Green);
                    BlueImage = ApplyColorFilter(source, Colors.Blue);

                    IsImageProcess = true;
                    ImageProcessedEvent?.Invoke(true); 
                }
                catch
                {
                    ImageProcessedEvent?.Invoke(false);
                }
            }

             public BitmapSource ApplyColorFilter(BitmapSource source, Color color)
        {
            var converted = new FormatConvertedBitmap(source, PixelFormats.Bgr32, null, 0);
            int width = converted.PixelWidth;
            int height = converted.PixelHeight;
            int stride = width * 4;
            byte[] pixels = new byte[stride * height];
            converted.CopyPixels(pixels, stride, 0);

            for (int i = 0; i < pixels.Length; i += 4)
            {
                double brightness = (pixels[i + 2] * 0.3) + (pixels[i + 1] * 0.59) + (pixels[i] * 0.11);
                double factor = brightness / 255.0;

                pixels[i] = (byte)(color.B * factor);
                pixels[i + 1] = (byte)(color.G * factor);
                pixels[i + 2] = (byte)(color.R * factor);
            }

            var result = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgr32, null, pixels, stride);
            result.Freeze();
            return result;
        }

           
        }
       
       
    
}
