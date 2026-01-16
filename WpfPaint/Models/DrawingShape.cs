using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace WpfPaint.Models
{
    public abstract class DrawingShape : INotifyPropertyChanged
    {
        private double _left;
        private double _top;
        private double _width;
        private double _height;
        private Brush _stroke;
        private Brush _fill;
        private double _strokeThickness;

        public double Left
        {
            get => _left;
            set { _left = value; OnPropertyChanged(); }
        }

        public double Top
        {
            get => _top;
            set { _top = value; OnPropertyChanged(); }
        }

        public double Width
        {
            get => _width;
            set { _width = value; OnPropertyChanged(); }
        }

        public double Height
        {
            get => _height;
            set { _height = value; OnPropertyChanged(); }
        }

        public Brush Stroke
        {
            get => _stroke;
            set { _stroke = value; OnPropertyChanged(); }
        }

        public Brush Fill
        {
            get => _fill;
            set { _fill = value; OnPropertyChanged(); }
        }

        public double StrokeThickness
        {
            get => _strokeThickness;
            set { _strokeThickness = value; OnPropertyChanged(); }
        }

        public abstract DrawingShape Clone();

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected void CloneProperties(DrawingShape target)
        {
            target.Left = this.Left;
            target.Top = this.Top;
            target.Width = this.Width;
            target.Height = this.Height;
            target.Stroke = this.Stroke; // Brush is immutable-ish (SolidColorBrush), usually safe to share reference or clone if needed.
            // Actually Brushes are Freezable. If we change properties of Brush, it affects all.
            // But we assign NEW brushes on color change. So sharing reference is fine for snapshot.
            target.Fill = this.Fill;
            target.StrokeThickness = this.StrokeThickness;
        }
    }
}
