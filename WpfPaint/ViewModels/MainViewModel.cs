using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WpfPaint.Models;
using System.Collections.Generic;

namespace WpfPaint.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private ShapeType _currentTool = ShapeType.Pencil;
        private Color _currentColor = Colors.Black;
        private Color _backgroundColor = Colors.White;
        private double _strokeThickness = 2.0;
        private ObservableCollection<DrawingShape> _shapes = new ObservableCollection<DrawingShape>();
        private DrawingShape _currentShape;
        private Point _startPoint;
        private Stack<DrawingState> _undoStack = new Stack<DrawingState>();
        private Stack<DrawingState> _redoStack = new Stack<DrawingState>();

        public Action<string> SaveAction { get; set; }

        public class DrawingState
        {
            public List<DrawingShape> Shapes { get; set; }
            public Color BackgroundColor { get; set; }
        }

        public MainViewModel()
        {
            SelectToolCommand = new RelayCommand(param => CurrentTool = (ShapeType)param);
            SelectColorCommand = new RelayCommand(param => CurrentColor = (Color)ColorConverter.ConvertFromString(param.ToString()));
            ClearCommand = new RelayCommand(param => NewDrawing());
            UndoCommand = new RelayCommand(param => Undo(), param => _undoStack.Count > 0);
            RedoCommand = new RelayCommand(param => Redo(), param => _redoStack.Count > 0);
            SaveCommand = new RelayCommand(param => Save());
            OpenCommand = new RelayCommand(param => Open());

            // Mouse Commands will be executed by EventTrigger in View
            MouseDownCommand = new RelayCommand(OnMouseDown);
            MouseMoveCommand = new RelayCommand(OnMouseMove);
            MouseUpCommand = new RelayCommand(OnMouseUp);

            FillShapeCommand = new RelayCommand(param =>
            {
                if (param is DrawingShape shape)
                {
                    SaveState();
                    shape.Fill = new SolidColorBrush(CurrentColor);
                }
            });

            FillBackgroundCommand = new RelayCommand(param =>
            {
                SaveState();
                BackgroundColor = CurrentColor;
            });

            // Add initial empty state for undo
            SaveState();
        }

        public ShapeType CurrentTool
        {
            get => _currentTool;
            set { _currentTool = value; OnPropertyChanged(); }
        }

        public Color CurrentColor
        {
            get => _currentColor;
            set { _currentColor = value; OnPropertyChanged(); }
        }

        public Color BackgroundColor
        {
            get => _backgroundColor;
            set { _backgroundColor = value; OnPropertyChanged(); }
        }

        public double StrokeThickness
        {
            get => _strokeThickness;
            set { _strokeThickness = value; OnPropertyChanged(); }
        }

        public ObservableCollection<DrawingShape> Shapes
        {
            get => _shapes;
            set { _shapes = value; OnPropertyChanged(); }
        }

        public ICommand SelectToolCommand { get; }
        public ICommand SelectColorCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand OpenCommand { get; }
        public ICommand MouseDownCommand { get; }
        public ICommand MouseMoveCommand { get; }
        public ICommand MouseUpCommand { get; }
        public ICommand FillShapeCommand { get; }
        public ICommand FillBackgroundCommand { get; }

        private void OnMouseDown(object parameter)
        {
            if (parameter is not Point point) return;
            if (CurrentTool == ShapeType.Fill) return; // Handled by View calling FillShape/Background

            _startPoint = point;

            SaveState(); // Save state before starting new action (for Undo)

            Brush stroke = new SolidColorBrush(CurrentColor);
            Brush fill = Brushes.Transparent;

            // Note: In original Paint, shapes have Fill only if "Fill" checkbox is checked.
            // I'll assume for now shapes are unfilled or filled with secondary color?
            // Original app has "Fill" and "Outline" checkboxes.
            // I'll simplify: Primary Color is Stroke.
            // If I want to support Fill, I should add an IsFillEnabled property.
            // For this migration, I'll default to Stroke only, unless it's a "filled" shape logic.

            if (CurrentTool == ShapeType.Pencil)
            {
                var polyline = new PolylineShape
                {
                    Stroke = stroke,
                    StrokeThickness = StrokeThickness,
                    Points = new PointCollection { point }
                };
                _currentShape = polyline;
                Shapes.Add(_currentShape);
            }
            else if (CurrentTool == ShapeType.Airbrush)
            {
                 var airbrushStroke = new SolidColorBrush(CurrentColor) { Opacity = 0.1 }; // Low opacity for build-up effect?
                 // Note: WPF Polyline doesn't "build up" on self-overlap in a single shape easily like raster.
                 // But 0.5 is a reasonable approximation for "lighter/spray" look.
                 airbrushStroke.Opacity = 0.5;

                var polyline = new PolylineShape
                {
                    Stroke = airbrushStroke,
                    StrokeThickness = StrokeThickness * 3, // Spray is usually wider
                    Points = new PointCollection { point }
                };
                _currentShape = polyline;
                Shapes.Add(_currentShape);
            }
            else if (CurrentTool == ShapeType.Eraser)
            {
                var polyline = new PolylineShape
                {
                    Stroke = new SolidColorBrush(BackgroundColor),
                    StrokeThickness = StrokeThickness,
                    Points = new PointCollection { point }
                };
                _currentShape = polyline;
                Shapes.Add(_currentShape);
            }
            else if (CurrentTool == ShapeType.Text)
            {
                // For text, we'd usually show a TextBox.
                // Creating a TextShape at position.
                var textShape = new TextShape
                {
                    Left = point.X,
                    Top = point.Y,
                    Text = "Text",
                    FontSize = 12,
                    FontFamilyName = "Arial",
                    Stroke = stroke
                };
                Shapes.Add(textShape);
                _currentShape = null; // No dragging for text creation
            }
            else if (CurrentTool == ShapeType.Image)
            {
                // Trigger Open File Dialog for Image
                OpenImage(point);
            }
            else
            {
                // Geometric Shapes
                CreateGeometricShape(point, stroke, fill);
            }
        }

        private void CreateGeometricShape(Point point, Brush stroke, Brush fill)
        {
            switch (CurrentTool)
            {
                case ShapeType.Line:
                    _currentShape = new LineShape { X1 = point.X, Y1 = point.Y, X2 = point.X, Y2 = point.Y, Stroke = stroke, StrokeThickness = StrokeThickness };
                    break;
                case ShapeType.Rectangle:
                    _currentShape = new RectangleShape { Left = point.X, Top = point.Y, Width = 0, Height = 0, Stroke = stroke, StrokeThickness = StrokeThickness, Fill = fill };
                    break;
                case ShapeType.Ellipse:
                    _currentShape = new EllipseShape { Left = point.X, Top = point.Y, Width = 0, Height = 0, Stroke = stroke, StrokeThickness = StrokeThickness, Fill = fill };
                    break;
                case ShapeType.CloudCallout:
                    _currentShape = new CloudShape { Left = point.X, Top = point.Y, Width = 0, Height = 0, Stroke = stroke, StrokeThickness = StrokeThickness, Fill = fill };
                    break;
                case ShapeType.Heart:
                    _currentShape = new HeartShape { Left = point.X, Top = point.Y, Width = 0, Height = 0, Stroke = stroke, StrokeThickness = StrokeThickness, Fill = fill };
                    break;
                case ShapeType.Polygon:
                    // Generic Polygon logic is complex (click to add points).
                    // Original app does drag-to-create for Stars/Arrows but click-click for "Polygon" tool.
                    // For simplicity, I'll handle Stars/Arrows here as dragging shapes.
                    // For "Polygon" tool, I might skip or implement basic drag-rect logic if it behaves like that in my GeometryHelper.
                    // Actually, GeometryHelper handles Stars/Arrows.
                    _currentShape = new PolygonShape { Left = point.X, Top = point.Y, Width = 0, Height = 0, Stroke = stroke, StrokeThickness = StrokeThickness, Fill = fill, Points = new PointCollection() };
                    break;
                default:
                    // All other shapes (Stars, Arrows, etc.) are Polygons
                    if (IsComplexPolygon(CurrentTool))
                    {
                        _currentShape = new PolygonShape { Left = point.X, Top = point.Y, Width = 0, Height = 0, Stroke = stroke, StrokeThickness = StrokeThickness, Fill = fill, Points = new PointCollection() };
                    }
                    break;
            }

            if (_currentShape != null)
            {
                Shapes.Add(_currentShape);
            }
        }

        private bool IsComplexPolygon(ShapeType tool)
        {
            return (tool >= ShapeType.RightTriangle && tool <= ShapeType.SixPointStar) || tool == ShapeType.Lightning;
        }

        private void OnMouseMove(object parameter)
        {
            if (parameter is not Point point || _currentShape == null) return;

            if (_currentShape is PolylineShape polyline)
            {
                polyline.Points.Add(point);
            }
            else if (_currentShape is LineShape line)
            {
                line.X2 = point.X;
                line.Y2 = point.Y;
            }
            else
            {
                // Rectangular bounds logic
                var x = Math.Min(_startPoint.X, point.X);
                var y = Math.Min(_startPoint.Y, point.Y);
                var w = Math.Abs(_startPoint.X - point.X);
                var h = Math.Abs(_startPoint.Y - point.Y);

                _currentShape.Left = x;
                _currentShape.Top = y;
                _currentShape.Width = w;
                _currentShape.Height = h;

                if (_currentShape is PolygonShape polygon)
                {
                    // Update points based on new bounds
                    polygon.Points = GeometryHelper.GetPoints(CurrentTool, w, h);
                }
            }
        }

        private void OnMouseUp(object parameter)
        {
            _currentShape = null;
        }

        private void SaveState()
        {
            var state = new DrawingState
            {
                Shapes = Shapes.Select(s => s.Clone()).ToList(),
                BackgroundColor = BackgroundColor
            };
            _undoStack.Push(state);
            _redoStack.Clear();
        }

        private void Undo()
        {
            if (_undoStack.Count > 0)
            {
                var currentState = new DrawingState
                {
                    Shapes = Shapes.Select(s => s.Clone()).ToList(),
                    BackgroundColor = BackgroundColor
                };
                _redoStack.Push(currentState);

                var previousState = _undoStack.Pop();
                Shapes = new ObservableCollection<DrawingShape>(previousState.Shapes.Select(s => s.Clone()));
                BackgroundColor = previousState.BackgroundColor;
            }
        }

        private void Redo()
        {
            if (_redoStack.Count > 0)
            {
                var currentState = new DrawingState
                {
                    Shapes = Shapes.Select(s => s.Clone()).ToList(),
                    BackgroundColor = BackgroundColor
                };
                _undoStack.Push(currentState);

                var nextState = _redoStack.Pop();
                Shapes = new ObservableCollection<DrawingShape>(nextState.Shapes.Select(s => s.Clone()));
                BackgroundColor = nextState.BackgroundColor;
            }
        }

        private void NewDrawing()
        {
            SaveState();
            Shapes.Clear();
            BackgroundColor = Colors.White;
        }

        private void Save()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "PNG Image|*.png|Bitmap Image|*.bmp|JPEG Image|*.jpg"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                SaveAction?.Invoke(saveFileDialog.FileName);
            }
        }

        private void Open()
        {
             var openFileDialog = new OpenFileDialog();
             if (openFileDialog.ShowDialog() == true)
             {
                 SaveState();
                 var imageShape = new ImageShape
                 {
                     ImageSource = new BitmapImage(new Uri(openFileDialog.FileName)),
                     Left = 0,
                     Top = 0,
                     // We'd need to know image size. BitmapImage loads lazily.
                     // Assumed size:
                     Width = 500,
                     Height = 500
                 };
                 Shapes.Add(imageShape);
             }
        }

        private void OpenImage(Point p)
        {
             var openFileDialog = new OpenFileDialog();
             if (openFileDialog.ShowDialog() == true)
             {
                 var imageShape = new ImageShape
                 {
                     ImageSource = new BitmapImage(new Uri(openFileDialog.FileName)),
                     Left = p.X,
                     Top = p.Y,
                     Width = 200,
                     Height = 200
                 };
                 Shapes.Add(imageShape);
             }
        }
    }
}
