using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using prismWPF.Interfaces;


namespace prismWPF.Services
{
    public class ImageLoaderService :IImageLoader
    {
        public BitmapSource LoadImage()
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "Images|*.png;*.jpg;*.jpeg";
            return openFileDialog.ShowDialog() == true ? new BitmapImage(new Uri(openFileDialog.FileName)) : null;
        }
    }
}
