using System.Windows;
using System.Windows.Media;

namespace WpfPaint.Models
{
    public class LineShape : DrawingShape
    {
        private double _x1;
        private double _y1;
        private double _x2;
        private double _y2;

        public double X1
        {
            get => _x1;
            set { _x1 = value; OnPropertyChanged(); }
        }

        public double Y1
        {
            get => _y1;
            set { _y1 = value; OnPropertyChanged(); }
        }

        public double X2
        {
            get => _x2;
            set { _x2 = value; OnPropertyChanged(); }
        }

        public double Y2
        {
            get => _y2;
            set { _y2 = value; OnPropertyChanged(); }
        }

        public override DrawingShape Clone()
        {
            var clone = new LineShape
            {
                X1 = this.X1,
                Y1 = this.Y1,
                X2 = this.X2,
                Y2 = this.Y2
            };
            CloneProperties(clone);
            return clone;
        }
    }

    public class RectangleShape : DrawingShape
    {
        public override DrawingShape Clone()
        {
            var clone = new RectangleShape();
            CloneProperties(clone);
            return clone;
        }
    }

    public class EllipseShape : DrawingShape
    {
        public override DrawingShape Clone()
        {
            var clone = new EllipseShape();
            CloneProperties(clone);
            return clone;
        }
    }

    public class PolygonShape : DrawingShape
    {
        private PointCollection _points;
        public PointCollection Points
        {
            get => _points;
            set { _points = value; OnPropertyChanged(); }
        }

        public override DrawingShape Clone()
        {
            var clone = new PolygonShape();
            CloneProperties(clone);
            if (this.Points != null)
            {
                clone.Points = new PointCollection(this.Points);
            }
            return clone;
        }
    }

    public class PolylineShape : DrawingShape
    {
        private PointCollection _points;
        public PointCollection Points
        {
            get => _points;
            set { _points = value; OnPropertyChanged(); }
        }

        public override DrawingShape Clone()
        {
            var clone = new PolylineShape();
            CloneProperties(clone);
            if (this.Points != null)
            {
                clone.Points = new PointCollection(this.Points);
            }
            return clone;
        }
    }

    public class TextShape : DrawingShape
    {
        private string _text;
        private string _fontFamilyName;
        private double _fontSize;
        private bool _isBold;
        private bool _isItalic;
        private bool _isUnderline;

        public string Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(); }
        }

        public string FontFamilyName
        {
            get => _fontFamilyName;
            set { _fontFamilyName = value; OnPropertyChanged(); }
        }

        public double FontSize
        {
            get => _fontSize;
            set { _fontSize = value; OnPropertyChanged(); }
        }

        public bool IsBold
        {
            get => _isBold;
            set { _isBold = value; OnPropertyChanged(); }
        }

        public bool IsItalic
        {
            get => _isItalic;
            set { _isItalic = value; OnPropertyChanged(); }
        }

        public bool IsUnderline
        {
            get => _isUnderline;
            set { _isUnderline = value; OnPropertyChanged(); }
        }

        public override DrawingShape Clone()
        {
            var clone = new TextShape
            {
                Text = this.Text,
                FontFamilyName = this.FontFamilyName,
                FontSize = this.FontSize,
                IsBold = this.IsBold,
                IsItalic = this.IsItalic,
                IsUnderline = this.IsUnderline
            };
            CloneProperties(clone);
            return clone;
        }
    }

    public class ImageShape : DrawingShape
    {
        private ImageSource _imageSource;
        public ImageSource ImageSource
        {
            get => _imageSource;
            set { _imageSource = value; OnPropertyChanged(); }
        }

        public override DrawingShape Clone()
        {
            var clone = new ImageShape
            {
                ImageSource = this.ImageSource
            };
            CloneProperties(clone);
            return clone;
        }
    }

    public class CloudShape : DrawingShape
    {
        public override DrawingShape Clone()
        {
            var clone = new CloudShape();
            CloneProperties(clone);
            return clone;
        }
    }

    public class HeartShape : DrawingShape
    {
        public override DrawingShape Clone()
        {
            var clone = new HeartShape();
            CloneProperties(clone);
            return clone;
        }
    }
}
