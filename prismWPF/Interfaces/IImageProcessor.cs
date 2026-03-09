using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace prismWPF.Interfaces
{
    public interface IImageProcessor
    {
        Action<bool> ImageProcessedEvent { get; set; } 
        bool IsImageProcess { get; }

        BitmapSource OriginalImage { get; }
        BitmapSource RedImage { get; }
        BitmapSource BlueImage { get; }
        BitmapSource GreenImage { get; }

        void ProcessImage(BitmapSource source);
    }
}
