using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using prismWPF.Interfaces;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace prismWPF.Interfaces
{
    public interface IImageLoader
    {
        BitmapSource LoadImage();
    }
}
