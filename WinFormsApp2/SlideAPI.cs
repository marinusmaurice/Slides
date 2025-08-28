using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp2
{
    #region Enums and Data Structures

    public enum SlideElementType
    {
        Control,
        Shape,
        Drawing,
        Animation
    }

    public enum ShapeType
    {
        Rectangle,
        Circle,
        Ellipse,
        Line,
        Arrow,
        Triangle,
        Pentagon,
        Hexagon,
        Star,
        Custom
    }

    public enum AnimationType
    {
        None,
        FadeIn,
        SlideIn,
        ZoomIn,
        RotateIn,
        Bounce,
        Flip
    }

    public struct SlideSize
    {
        public static readonly SlideSize Standard = new(1024, 768);
        public static readonly SlideSize Widescreen = new(1920, 1080);
        public static readonly SlideSize A4 = new(794, 1123);

        public int Width { get; }
        public int Height { get; }

        public SlideSize(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }

    #endregion

    #region Slide Elements

    public abstract class SlideElement
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public Point Location { get; set; }
        public Size Size { get; set; }
        public int ZIndex { get; set; } = 0;
        public bool Visible { get; set; } = true;
        public float Opacity { get; set; } = 1.0f;
        public float Rotation { get; set; } = 0f;
        public AnimationType Animation { get; set; } = AnimationType.None;
        public int AnimationDelay { get; set; } = 0; // in milliseconds
        public Dictionary<string, object> CustomProperties { get; set; } = new();

        public abstract SlideElementType ElementType { get; }
        public abstract Control? ToControl();
        public abstract void Draw(Graphics graphics, Rectangle bounds);
        public abstract SlideElement Clone();

        public virtual void ApplyTransformation(Graphics graphics, Rectangle bounds)
        {
            if (Rotation != 0)
            {
                var centerX = bounds.X + bounds.Width / 2f;
                var centerY = bounds.Y + bounds.Height / 2f;
                graphics.TranslateTransform(centerX, centerY);
                graphics.RotateTransform(Rotation);
                graphics.TranslateTransform(-centerX, -centerY);
            }
        }
    }

    public class ControlElement : SlideElement
    {
        public Control Control { get; set; }
        public override SlideElementType ElementType => SlideElementType.Control;

        public ControlElement(Control control)
        {
            Control = control ?? throw new ArgumentNullException(nameof(control));
            Location = control.Location;
            Size = control.Size;
            Name = control.Name ?? control.GetType().Name;
        }

        public override Control? ToControl()
        {
            Control.Location = Location;
            Control.Size = Size;
            Control.Visible = Visible;
            return Control;
        }

        public override void Draw(Graphics graphics, Rectangle bounds)
        {
            // For controls, we typically let the control handle its own drawing
            if (Control is ICustomDrawable drawable)
            {
                drawable.CustomDraw(graphics, bounds);
            }
        }

        public override SlideElement Clone()
        {
            var clonedControl = CloneControl(Control);
            return new ControlElement(clonedControl)
            {
                Location = new Point(Location.X + 10, Location.Y + 10),
                Size = Size,
                ZIndex = ZIndex,
                Visible = Visible,
                Opacity = Opacity,
                Rotation = Rotation,
                Animation = Animation,
                AnimationDelay = AnimationDelay,
                Name = Name + " (Copy)"
            };
        }

        private Control CloneControl(Control original)
        {
            switch (original)
            {
                case TextBox textBox:
                    return new TextBox
                    {
                        Text = textBox.Text,
                        Font = textBox.Font,
                        ForeColor = textBox.ForeColor,
                        BackColor = textBox.BackColor,
                        BorderStyle = textBox.BorderStyle,
                        Multiline = textBox.Multiline,
                        WordWrap = textBox.WordWrap,
                        TextAlign = textBox.TextAlign,
                        ReadOnly = textBox.ReadOnly
                    };

                case Label label:
                    return new Label
                    {
                        Text = label.Text,
                        Font = label.Font,
                        ForeColor = label.ForeColor,
                        BackColor = label.BackColor,
                        TextAlign = label.TextAlign,
                        AutoSize = label.AutoSize
                    };

                case PictureBox pictureBox:
                    return new PictureBox
                    {
                        Image = pictureBox.Image?.Clone() as Image,
                        SizeMode = pictureBox.SizeMode,
                        BorderStyle = pictureBox.BorderStyle
                    };

                case Button button:
                    return new Button
                    {
                        Text = button.Text,
                        Font = button.Font,
                        ForeColor = button.ForeColor,
                        BackColor = button.BackColor,
                        FlatStyle = button.FlatStyle
                    };

                default:
                    // Generic cloning using reflection
                    var clone = Activator.CreateInstance(original.GetType()) as Control;
                    if (clone != null)
                    {
                        clone.Text = original.Text;
                        clone.Font = original.Font;
                        clone.ForeColor = original.ForeColor;
                        clone.BackColor = original.BackColor;
                    }
                    return clone ?? new Label { Text = "Cloned Control" };
            }
        }
    }

    public class ShapeElement : SlideElement
    {
        public ShapeType ShapeType { get; set; }
        public Color FillColor { get; set; } = Color.Blue;
        public Color BorderColor { get; set; } = Color.Black;
        public int BorderWidth { get; set; } = 1;
        public DashStyle BorderStyle { get; set; } = DashStyle.Solid;
        public GraphicsPath? CustomPath { get; set; }
        public override SlideElementType ElementType => SlideElementType.Shape;

        public ShapeElement(ShapeType shapeType)
        {
            ShapeType = shapeType;
            Name = shapeType.ToString();
        }

        public override Control? ToControl()
        {
            return new ShapeControl(this);
        }

        public override void Draw(Graphics graphics, Rectangle bounds)
        {
            if (!Visible) return;

            var state = graphics.Save();
            try
            {
                ApplyTransformation(graphics, bounds);

                using var fillBrush = new SolidBrush(Color.FromArgb((int)(Opacity * 255), FillColor));
                using var borderPen = new Pen(BorderColor, BorderWidth) { DashStyle = BorderStyle };

                var path = GetShapePath(bounds);
                if (path != null)
                {
                    graphics.FillPath(fillBrush, path);
                    graphics.DrawPath(borderPen, path);
                    path.Dispose();
                }
            }
            catch (Exception)
            {
                // Fallback simple rectangle if path creation fails
                using var fallbackBrush = new SolidBrush(Color.FromArgb((int)(Opacity * 255), FillColor));
                using var fallbackPen = new Pen(BorderColor, BorderWidth);
                graphics.FillRectangle(fallbackBrush, bounds);
                graphics.DrawRectangle(fallbackPen, bounds);
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        private GraphicsPath GetShapePath(Rectangle bounds)
        {
            var path = new GraphicsPath();

            switch (ShapeType)
            {
                case ShapeType.Rectangle:
                    path.AddRectangle(bounds);
                    break;

                case ShapeType.Circle:
                    var size = Math.Min(bounds.Width, bounds.Height);
                    var circleRect = new Rectangle(bounds.X, bounds.Y, size, size);
                    path.AddEllipse(circleRect);
                    break;

                case ShapeType.Ellipse:
                    path.AddEllipse(bounds);
                    break;

                case ShapeType.Line:
                    path.AddLine(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
                    break;

                case ShapeType.Arrow:
                    CreateArrowPath(path, bounds);
                    break;

                case ShapeType.Triangle:
                    CreateTrianglePath(path, bounds);
                    break;

                case ShapeType.Pentagon:
                    CreatePolygonPath(path, bounds, 5);
                    break;

                case ShapeType.Hexagon:
                    CreatePolygonPath(path, bounds, 6);
                    break;

                case ShapeType.Star:
                    CreateStarPath(path, bounds);
                    break;

                case ShapeType.Custom:
                    if (CustomPath != null)
                        path.AddPath(CustomPath, false);
                    break;
            }

            return path;
        }

        private void CreateArrowPath(GraphicsPath path, Rectangle bounds)
        {
            var points = new PointF[]
            {
                new(bounds.Left, bounds.Top + bounds.Height * 0.3f),
                new(bounds.Right - bounds.Width * 0.3f, bounds.Top + bounds.Height * 0.3f),
                new(bounds.Right - bounds.Width * 0.3f, bounds.Top),
                new(bounds.Right, bounds.Top + bounds.Height * 0.5f),
                new(bounds.Right - bounds.Width * 0.3f, bounds.Bottom),
                new(bounds.Right - bounds.Width * 0.3f, bounds.Bottom - bounds.Height * 0.3f),
                new(bounds.Left, bounds.Bottom - bounds.Height * 0.3f)
            };
            path.AddPolygon(points);
        }

        private void CreateTrianglePath(GraphicsPath path, Rectangle bounds)
        {
            var points = new PointF[]
            {
                new(bounds.Left + bounds.Width / 2f, bounds.Top),
                new(bounds.Left, bounds.Bottom),
                new(bounds.Right, bounds.Bottom)
            };
            path.AddPolygon(points);
        }

        private void CreatePolygonPath(GraphicsPath path, Rectangle bounds, int sides)
        {
            var points = new PointF[sides];
            var centerX = bounds.X + bounds.Width / 2f;
            var centerY = bounds.Y + bounds.Height / 2f;
            var radius = Math.Min(bounds.Width, bounds.Height) / 2f;

            for (int i = 0; i < sides; i++)
            {
                var angle = 2 * Math.PI * i / sides - Math.PI / 2;
                points[i] = new PointF(
                    centerX + (float)(radius * Math.Cos(angle)),
                    centerY + (float)(radius * Math.Sin(angle))
                );
            }
            path.AddPolygon(points);
        }

        private void CreateStarPath(GraphicsPath path, Rectangle bounds)
        {
            var points = new PointF[10];
            var centerX = bounds.X + bounds.Width / 2f;
            var centerY = bounds.Y + bounds.Height / 2f;
            var outerRadius = Math.Min(bounds.Width, bounds.Height) / 2f;
            var innerRadius = outerRadius * 0.4f;

            for (int i = 0; i < 10; i++)
            {
                var angle = 2 * Math.PI * i / 10 - Math.PI / 2;
                var radius = i % 2 == 0 ? outerRadius : innerRadius;
                points[i] = new PointF(
                    centerX + (float)(radius * Math.Cos(angle)),
                    centerY + (float)(radius * Math.Sin(angle))
                );
            }
            path.AddPolygon(points);
        }

        public override SlideElement Clone()
        {
            return new ShapeElement(ShapeType)
            {
                Location = new Point(Location.X + 10, Location.Y + 10),
                Size = Size,
                FillColor = FillColor,
                BorderColor = BorderColor,
                BorderWidth = BorderWidth,
                BorderStyle = BorderStyle,
                CustomPath = CustomPath?.Clone() as GraphicsPath,
                ZIndex = ZIndex,
                Visible = Visible,
                Opacity = Opacity,
                Rotation = Rotation,
                Animation = Animation,
                AnimationDelay = AnimationDelay,
                Name = Name + " (Copy)"
            };
        }
    }

    public class DrawingElement : SlideElement
    {
        public List<DrawingOperation> Operations { get; set; } = new();
        public override SlideElementType ElementType => SlideElementType.Drawing;

        public override Control? ToControl()
        {
            return new DrawingControl(this);
        }

        public override void Draw(Graphics graphics, Rectangle bounds)
        {
            var state = graphics.Save();
            ApplyTransformation(graphics, bounds);

            foreach (var operation in Operations)
            {
                operation.Execute(graphics, bounds);
            }

            graphics.Restore(state);
        }

        public override SlideElement Clone()
        {
            var clone = new DrawingElement
            {
                Location = new Point(Location.X + 10, Location.Y + 10),
                Size = Size,
                ZIndex = ZIndex,
                Visible = Visible,
                Opacity = Opacity,
                Rotation = Rotation,
                Animation = Animation,
                AnimationDelay = AnimationDelay,
                Name = Name + " (Copy)"
            };

            foreach (var operation in Operations)
            {
                clone.Operations.Add(operation.Clone());
            }

            return clone;
        }
    }

    #endregion

    #region Drawing Operations

    public abstract class DrawingOperation
    {
        public abstract void Execute(Graphics graphics, Rectangle bounds);
        public abstract DrawingOperation Clone();
    }

    public class DrawLineOperation : DrawingOperation
    {
        public Point StartPoint { get; set; }
        public Point EndPoint { get; set; }
        public Pen Pen { get; set; }

        public DrawLineOperation(Point start, Point end, Pen pen)
        {
            StartPoint = start;
            EndPoint = end;
            Pen = pen;
        }

        public override void Execute(Graphics graphics, Rectangle bounds)
        {
            graphics.DrawLine(Pen, StartPoint, EndPoint);
        }

        public override DrawingOperation Clone()
        {
            return new DrawLineOperation(StartPoint, EndPoint, Pen.Clone() as Pen ?? new Pen(Color.Black));
        }
    }

    public class DrawTextOperation : DrawingOperation
    {
        public string Text { get; set; }
        public Font Font { get; set; }
        public Brush Brush { get; set; }
        public PointF Location { get; set; }

        public DrawTextOperation(string text, Font font, Brush brush, PointF location)
        {
            Text = text;
            Font = font;
            Brush = brush;
            Location = location;
        }

        public override void Execute(Graphics graphics, Rectangle bounds)
        {
            graphics.DrawString(Text, Font, Brush, Location);
        }

        public override DrawingOperation Clone()
        {
            return new DrawTextOperation(Text, Font.Clone() as Font ?? new Font("Arial", 12), 
                Brush.Clone() as Brush ?? new SolidBrush(Color.Black), Location);
        }
    }

    #endregion

    #region Custom Controls

    public interface ICustomDrawable
    {
        void CustomDraw(Graphics graphics, Rectangle bounds);
    }

    public class ShapeControl : Control, ICustomDrawable
    {
        private ShapeElement _shapeElement;

        public ShapeControl(ShapeElement shapeElement)
        {
            _shapeElement = shapeElement;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | 
                     ControlStyles.DoubleBuffer | ControlStyles.ResizeRedraw | 
                     ControlStyles.SupportsTransparentBackColor, true);
            
            // Set the bounds from the shape element
            this.Location = _shapeElement.Location;
            this.Size = _shapeElement.Size;
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Enable high quality rendering
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            
            // Draw the shape using the full client rectangle
            CustomDraw(e.Graphics, ClientRectangle);
            base.OnPaint(e);
        }

        public void CustomDraw(Graphics graphics, Rectangle bounds)
        {
            try
            {
                _shapeElement.Draw(graphics, bounds);
            }
            catch (Exception ex)
            {
                // Fallback drawing in case of error
                using var brush = new SolidBrush(Color.Red);
                using var pen = new Pen(Color.Black, 2);
                graphics.FillRectangle(brush, bounds);
                graphics.DrawRectangle(pen, bounds);
                
                using var font = new Font("Arial", 8);
                graphics.DrawString("Shape Error", font, Brushes.White, bounds.Location);
            }
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            // Update the shape element's location
            _shapeElement.Location = this.Location;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            // Update the shape element's size
            _shapeElement.Size = this.Size;
            this.Invalidate(); // Force repaint when size changes
        }
    }

    public class DrawingControl : Control, ICustomDrawable
    {
        private DrawingElement _drawingElement;

        public DrawingControl(DrawingElement drawingElement)
        {
            _drawingElement = drawingElement;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | 
                     ControlStyles.DoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            CustomDraw(e.Graphics, ClientRectangle);
        }

        public void CustomDraw(Graphics graphics, Rectangle bounds)
        {
            _drawingElement.Draw(graphics, bounds);
        }
    }

    #endregion

    #region Slide API

    public class SlideAPI
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = "";
        public string Notes { get; set; } = "";
        public SlideSize Size { get; set; } = SlideSize.Standard;
        public Color BackgroundColor { get; set; } = Color.White;
        public Image? BackgroundImage { get; set; }
        public List<SlideElement> Elements { get; private set; } = new();
        public Dictionary<string, object> Metadata { get; set; } = new();

        // Events
        public event EventHandler<SlideElementEventArgs>? ElementAdded;
        public event EventHandler<SlideElementEventArgs>? ElementRemoved;
        public event EventHandler<SlideElementEventArgs>? ElementModified;

        #region Control Management

        public ControlElement AddControl<T>(T control) where T : Control
        {
            var element = new ControlElement(control);
            AddElement(element);
            return element;
        }

        public ControlElement AddTextBox(string text = "Text", Point? location = null, Size? size = null)
        {
            var textBox = new TextBox
            {
                Text = text,
                Location = location ?? new Point(50, 50),
                Size = size ?? new Size(200, 25),
                BorderStyle = BorderStyle.FixedSingle
            };
            return AddControl(textBox);
        }

        public ControlElement AddLabel(string text = "Label", Point? location = null, Size? size = null)
        {
            var label = new Label
            {
                Text = text,
                Location = location ?? new Point(50, 50),
                Size = size ?? new Size(100, 25),
                AutoSize = false
            };
            return AddControl(label);
        }

        public ControlElement AddButton(string text = "Button", Point? location = null, Size? size = null)
        {
            var button = new Button
            {
                Text = text,
                Location = location ?? new Point(50, 50),
                Size = size ?? new Size(100, 30)
            };
            return AddControl(button);
        }

        public ControlElement AddPictureBox(Image? image = null, Point? location = null, Size? size = null)
        {
            var pictureBox = new PictureBox
            {
                Image = image,
                Location = location ?? new Point(50, 50),
                Size = size ?? new Size(200, 150),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BorderStyle = BorderStyle.FixedSingle
            };
            return AddControl(pictureBox);
        }

        public ControlElement AddCustomControl(Control control, Point? location = null, Size? size = null)
        {
            if (location.HasValue) control.Location = location.Value;
            if (size.HasValue) control.Size = size.Value;
            return AddControl(control);
        }

        #endregion

        #region Shape Management

        public ShapeElement AddShape(ShapeType shapeType, Point? location = null, Size? size = null)
        {
            var shape = new ShapeElement(shapeType)
            {
                Location = location ?? new Point(100, 100),
                Size = size ?? new Size(100, 100)
            };
            AddElement(shape);
            return shape;
        }

        public ShapeElement AddRectangle(Point? location = null, Size? size = null, Color? fillColor = null, Color? borderColor = null)
        {
            var shape = AddShape(ShapeType.Rectangle, location, size);
            if (fillColor.HasValue) shape.FillColor = fillColor.Value;
            if (borderColor.HasValue) shape.BorderColor = borderColor.Value;
            return shape;
        }

        public ShapeElement AddCircle(Point? location = null, int radius = 50, Color? fillColor = null, Color? borderColor = null)
        {
            var shape = AddShape(ShapeType.Circle, location, new Size(radius * 2, radius * 2));
            if (fillColor.HasValue) shape.FillColor = fillColor.Value;
            if (borderColor.HasValue) shape.BorderColor = borderColor.Value;
            return shape;
        }

        public ShapeElement AddEllipse(Point? location = null, Size? size = null, Color? fillColor = null, Color? borderColor = null)
        {
            var shape = AddShape(ShapeType.Ellipse, location, size);
            if (fillColor.HasValue) shape.FillColor = fillColor.Value;
            if (borderColor.HasValue) shape.BorderColor = borderColor.Value;
            return shape;
        }

        public ShapeElement AddLine(Point startPoint, Point endPoint, Color? color = null, int width = 1)
        {
            var shape = new ShapeElement(ShapeType.Line)
            {
                Location = new Point(Math.Min(startPoint.X, endPoint.X), Math.Min(startPoint.Y, endPoint.Y)),
                Size = new Size(Math.Abs(endPoint.X - startPoint.X), Math.Abs(endPoint.Y - startPoint.Y)),
                BorderColor = color ?? Color.Black,
                BorderWidth = width
            };
            AddElement(shape);
            return shape;
        }

        public ShapeElement AddArrow(Point? location = null, Size? size = null, Color? fillColor = null)
        {
            var shape = AddShape(ShapeType.Arrow, location, size);
            if (fillColor.HasValue) shape.FillColor = fillColor.Value;
            return shape;
        }

        public ShapeElement AddCustomShape(GraphicsPath path, Point? location = null, Size? size = null)
        {
            var shape = new ShapeElement(ShapeType.Custom)
            {
                Location = location ?? new Point(100, 100),
                Size = size ?? new Size(100, 100),
                CustomPath = path
            };
            AddElement(shape);
            return shape;
        }

        #endregion

        #region Drawing Management

        public DrawingElement AddDrawing(Point? location = null, Size? size = null)
        {
            var drawing = new DrawingElement
            {
                Location = location ?? new Point(50, 50),
                Size = size ?? new Size(200, 200)
            };
            AddElement(drawing);
            return drawing;
        }

        public DrawingElement AddFreehandDrawing(List<Point> points, Pen? pen = null)
        {
            var drawing = AddDrawing();
            pen ??= new Pen(Color.Black, 2);

            for (int i = 0; i < points.Count - 1; i++)
            {
                drawing.Operations.Add(new DrawLineOperation(points[i], points[i + 1], pen));
            }

            return drawing;
        }

        #endregion

        #region Element Management

        public void AddElement(SlideElement element)
        {
            if (element == null) throw new ArgumentNullException(nameof(element));
            
            Elements.Add(element);
            ElementAdded?.Invoke(this, new SlideElementEventArgs(element));
        }

        public bool RemoveElement(SlideElement element)
        {
            if (Elements.Remove(element))
            {
                ElementRemoved?.Invoke(this, new SlideElementEventArgs(element));
                return true;
            }
            return false;
        }

        public bool RemoveElement(string elementId)
        {
            var element = GetElement(elementId);
            return element != null && RemoveElement(element);
        }

        public SlideElement? GetElement(string elementId)
        {
            return Elements.FirstOrDefault(e => e.Id == elementId);
        }

        public T? GetElement<T>(string elementId) where T : SlideElement
        {
            return GetElement(elementId) as T;
        }

        public List<T> GetElementsOfType<T>() where T : SlideElement
        {
            return Elements.OfType<T>().ToList();
        }

        public void MoveElement(SlideElement element, Point newLocation)
        {
            element.Location = newLocation;
            ElementModified?.Invoke(this, new SlideElementEventArgs(element));
        }

        public void ResizeElement(SlideElement element, Size newSize)
        {
            element.Size = newSize;
            ElementModified?.Invoke(this, new SlideElementEventArgs(element));
        }

        public void SetElementZIndex(SlideElement element, int zIndex)
        {
            element.ZIndex = zIndex;
            ElementModified?.Invoke(this, new SlideElementEventArgs(element));
        }

        public void BringToFront(SlideElement element)
        {
            var maxZ = Elements.Count > 0 ? Elements.Max(e => e.ZIndex) : 0;
            SetElementZIndex(element, maxZ + 1);
        }

        public void SendToBack(SlideElement element)
        {
            var minZ = Elements.Count > 0 ? Elements.Min(e => e.ZIndex) : 0;
            SetElementZIndex(element, minZ - 1);
        }

        #endregion

        #region Utility Methods

        public void Clear()
        {
            var elementsToRemove = Elements.ToList();
            Elements.Clear();
            foreach (var element in elementsToRemove)
            {
                ElementRemoved?.Invoke(this, new SlideElementEventArgs(element));
            }
        }

        public SlideAPI Clone()
        {
            var clone = new SlideAPI
            {
                Title = Title + " (Copy)",
                Notes = Notes,
                Size = Size,
                BackgroundColor = BackgroundColor,
                BackgroundImage = BackgroundImage?.Clone() as Image
            };

            foreach (var element in Elements)
            {
                clone.Elements.Add(element.Clone());
            }

            return clone;
        }

        public List<Control> ToControls()
        {
            var controls = new List<Control>();
            var sortedElements = Elements.OrderBy(e => e.ZIndex).ToList();

            foreach (var element in sortedElements)
            {
                var control = element.ToControl();
                if (control != null)
                {
                    controls.Add(control);
                }
            }

            return controls;
        }

        public void ExportToBitmap(string filePath, int width = 0, int height = 0)
        {
            width = width > 0 ? width : Size.Width;
            height = height > 0 ? height : Size.Height;

            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            
            graphics.Clear(BackgroundColor);
            
            if (BackgroundImage != null)
            {
                graphics.DrawImage(BackgroundImage, 0, 0, width, height);
            }

            var sortedElements = Elements.OrderBy(e => e.ZIndex).Where(e => e.Visible).ToList();
            foreach (var element in sortedElements)
            {
                var bounds = new Rectangle(element.Location, element.Size);
                element.Draw(graphics, bounds);
            }

            bitmap.Save(filePath);
        }

        #endregion
    }

    #endregion

    #region Event Args

    public class SlideElementEventArgs : EventArgs
    {
        public SlideElement Element { get; }

        public SlideElementEventArgs(SlideElement element)
        {
            Element = element;
        }
    }

    #endregion

    #region Slide Collection API

    public class PresentationAPI
    {
        public string Title { get; set; } = "New Presentation";
        public string Author { get; set; } = Environment.UserName;
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Modified { get; set; } = DateTime.Now;
        public List<SlideAPI> Slides { get; private set; } = new();
        public SlideSize DefaultSlideSize { get; set; } = SlideSize.Standard;

        public event EventHandler<SlideEventArgs>? SlideAdded;
        public event EventHandler<SlideEventArgs>? SlideRemoved;
        public event EventHandler<SlideEventArgs>? SlideModified;

        public SlideAPI AddSlide(string title = "")
        {
            var slide = new SlideAPI
            {
                Title = string.IsNullOrEmpty(title) ? $"Slide {Slides.Count + 1}" : title,
                Size = DefaultSlideSize
            };
            
            Slides.Add(slide);
            Modified = DateTime.Now;
            SlideAdded?.Invoke(this, new SlideEventArgs(slide, Slides.Count - 1));
            return slide;
        }

        public bool RemoveSlide(SlideAPI slide)
        {
            var index = Slides.IndexOf(slide);
            if (index >= 0)
            {
                Slides.RemoveAt(index);
                Modified = DateTime.Now;
                SlideRemoved?.Invoke(this, new SlideEventArgs(slide, index));
                return true;
            }
            return false;
        }

        public void MoveSlide(int fromIndex, int toIndex)
        {
            if (fromIndex >= 0 && fromIndex < Slides.Count && toIndex >= 0 && toIndex < Slides.Count)
            {
                var slide = Slides[fromIndex];
                Slides.RemoveAt(fromIndex);
                Slides.Insert(toIndex, slide);
                Modified = DateTime.Now;
            }
        }

        public SlideAPI DuplicateSlide(int index)
        {
            if (index >= 0 && index < Slides.Count)
            {
                var clone = Slides[index].Clone();
                Slides.Insert(index + 1, clone);
                Modified = DateTime.Now;
                SlideAdded?.Invoke(this, new SlideEventArgs(clone, index + 1));
                return clone;
            }
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    public class SlideEventArgs : EventArgs
    {
        public SlideAPI Slide { get; }
        public int Index { get; }

        public SlideEventArgs(SlideAPI slide, int index)
        {
            Slide = slide;
            Index = index;
        }
    }

    #endregion
}