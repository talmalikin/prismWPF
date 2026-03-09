using Microsoft.Win32;
using Prism.Commands;
using Prism.Mvvm;
using prismWPF.Interfaces;
using prismWPF.Services;
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace prismWPF.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IImageLoader _loader;
        private readonly IImageProcessor _processor;

        private bool _isImageProcessed;
        public bool IsImageProcessed
        {
            get => _isImageProcessed;
            set => SetProperty(ref _isImageProcessed, value);
        }

        public BitmapSource Original => _processor.OriginalImage;
        public BitmapSource Red => _processor.RedImage;
        public BitmapSource Green => _processor.GreenImage;
        public BitmapSource Blue => _processor.BlueImage;

        public DelegateCommand LoadImageCommand { get; }

        public MainWindowViewModel(IImageLoader loader, IImageProcessor processor)
        {
            _loader = loader;
            _processor = processor;

            _processor.ImageProcessedEvent = (success) => {
                IsImageProcessed = success;
                RaisePropertyChanged(nameof(Original));
                RaisePropertyChanged(nameof(Red));
                RaisePropertyChanged(nameof(Green));
                RaisePropertyChanged(nameof(Blue));
            };

            LoadImageCommand = new DelegateCommand(OnLoadImage);
        }

        private void OnLoadImage()
        {
            var img = _loader.LoadImage();
            if (img != null)
            {
                _processor.ProcessImage(img);
            }
        }
    }
}
