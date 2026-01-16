using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WpfPaint.ViewModels;

namespace WpfPaint
{
    public partial class MainWindow : Window
    {
        private Canvas _canvas;

        public MainWindow()
        {
            InitializeComponent();
            if (DataContext is MainViewModel vm)
            {
                vm.SaveAction = SaveImage;
            }
        }

        private void Canvas_Loaded(object sender, RoutedEventArgs e)
        {
            _canvas = sender as Canvas;
        }

        private void SaveImage(string path)
        {
            if (_canvas == null) return;

            var rtb = new RenderTargetBitmap((int)_canvas.ActualWidth, (int)_canvas.ActualHeight, 96d, 96d, PixelFormats.Pbgra32);
            rtb.Render(_canvas);

            BitmapEncoder encoder;
            if (path.EndsWith(".png")) encoder = new PngBitmapEncoder();
            else if (path.EndsWith(".bmp")) encoder = new BmpBitmapEncoder();
            else encoder = new JpegBitmapEncoder();

            encoder.Frames.Add(BitmapFrame.Create(rtb));

            using (var fs = System.IO.File.Create(path))
            {
                encoder.Save(fs);
            }
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                if (vm.CurrentTool == Models.ShapeType.Fill)
                {
                    if (e.OriginalSource is FrameworkElement fe && fe.DataContext is Models.DrawingShape shape)
                    {
                        vm.FillShapeCommand.Execute(shape);
                    }
                    else
                    {
                        vm.FillBackgroundCommand.Execute(null);
                    }
                }
                else
                {
                    var point = e.GetPosition((IInputElement)sender);
                    if (vm.MouseDownCommand.CanExecute(point))
                    {
                        vm.MouseDownCommand.Execute(point);
                        // Capture mouse to ensure we get Up event even if outside
                        ((IInputElement)sender).CaptureMouse();
                    }
                }
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                var point = e.GetPosition((IInputElement)sender);
                if (e.LeftButton == MouseButtonState.Pressed && vm.MouseMoveCommand.CanExecute(point))
                {
                    vm.MouseMoveCommand.Execute(point);
                }
            }
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                var point = e.GetPosition((IInputElement)sender);
                if (vm.MouseUpCommand.CanExecute(point))
                {
                    vm.MouseUpCommand.Execute(point);
                    ((IInputElement)sender).ReleaseMouseCapture();
                }
            }
        }
    }
}
