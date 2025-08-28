# PowerPoint Clone - Advanced Slide API Documentation

## Overview

The Advanced Slide API provides a comprehensive, object-oriented interface for creating, managing, and manipulating presentation slides. It supports any WinForms control, custom shapes, free-hand drawings, animations, and advanced slide management features.

## Core Components

### 1. SlideAPI Class
The main class for individual slide management.

```csharp
var slide = new SlideAPI
{
    Title = "My Slide",
    BackgroundColor = Color.LightBlue,
    Size = SlideSize.Widescreen
};
```

#### Properties
- `Id`: Unique identifier for the slide
- `Title`: Slide title
- `Notes`: Speaker notes
- `Size`: Slide dimensions (Standard, Widescreen, A4, or custom)
- `BackgroundColor`: Slide background color
- `BackgroundImage`: Optional background image
- `Elements`: Collection of slide elements
- `Metadata`: Custom metadata dictionary

#### Events
- `ElementAdded`: Fired when an element is added
- `ElementRemoved`: Fired when an element is removed
- `ElementModified`: Fired when an element is modified

### 2. PresentationAPI Class
Manages collections of slides and presentation-wide settings.

```csharp
var presentation = new PresentationAPI
{
    Title = "My Presentation",
    Author = "John Doe"
};
```

#### Properties
- `Title`: Presentation title
- `Author`: Presentation author
- `Created`: Creation timestamp
- `Modified`: Last modification timestamp
- `Slides`: Collection of slides
- `DefaultSlideSize`: Default size for new slides

#### Events
- `SlideAdded`: Fired when a slide is added
- `SlideRemoved`: Fired when a slide is removed
- `SlideModified`: Fired when a slide is modified

## Element Types

### 1. ControlElement
Wraps any WinForms control for slide integration.

```csharp
// Add any control
var textBox = new TextBox { Text = "Hello World" };
var element = slide.AddControl(textBox);

// Or use convenience methods
var label = slide.AddLabel("Title", new Point(100, 50));
var button = slide.AddButton("Click Me", new Point(200, 100));
var pictureBox = slide.AddPictureBox(myImage, new Point(50, 150));
```

#### Supported Controls
- TextBox, Label, Button
- PictureBox, ListBox, ComboBox
- CheckBox, RadioButton
- Custom UserControls
- Any WinForms control

### 2. ShapeElement
Provides built-in and custom geometric shapes.

```csharp
// Basic shapes
slide.AddRectangle(new Point(50, 50), new Size(100, 80), Color.Blue);
slide.AddCircle(new Point(200, 50), 50, Color.Red);
slide.AddEllipse(new Point(300, 50), new Size(120, 80), Color.Green);

// Advanced shapes
slide.AddArrow(new Point(50, 200), new Size(150, 60));
slide.AddShape(ShapeType.Triangle, new Point(250, 200));
slide.AddShape(ShapeType.Star, new Point(350, 200));

// Custom shapes
var customPath = new GraphicsPath();
customPath.AddPolygon(customPoints);
slide.AddCustomShape(customPath, new Point(100, 300));
```

#### Available Shapes
- Rectangle, Circle, Ellipse
- Line, Arrow, Triangle
- Pentagon, Hexagon, Star
- Custom (using GraphicsPath)

#### Shape Properties
- `FillColor`: Interior color
- `BorderColor`: Outline color
- `BorderWidth`: Outline thickness
- `BorderStyle`: Line style (solid, dashed, etc.)

### 3. DrawingElement
Supports free-hand drawings and complex graphics operations.

```csharp
// Free-hand drawing
var points = new List<Point> { /* drawing points */ };
slide.AddFreehandDrawing(points, new Pen(Color.Black, 2));

// Custom drawing operations
var drawing = slide.AddDrawing();
drawing.Operations.Add(new DrawLineOperation(start, end, pen));
drawing.Operations.Add(new DrawTextOperation("Text", font, brush, location));
```

## Element Properties and Transformations

All slide elements support common properties:

```csharp
element.Location = new Point(100, 100);     // Position
element.Size = new Size(200, 150);          // Dimensions
element.ZIndex = 5;                         // Layering order
element.Visible = true;                     // Visibility
element.Opacity = 0.8f;                     // Transparency (0.0 - 1.0)
element.Rotation = 45f;                     // Rotation in degrees
element.Animation = AnimationType.FadeIn;   // Entry animation
element.AnimationDelay = 1000;              // Animation delay (ms)
```

### Custom Properties
```csharp
element.CustomProperties["IsHighlighted"] = true;
element.CustomProperties["ImportanceLevel"] = 5;
element.CustomProperties["Category"] = "Title";
```

## API Methods

### Control Management
```csharp
// Add controls
slide.AddTextBox("Text", location, size);
slide.AddLabel("Label", location, size);
slide.AddButton("Button", location, size);
slide.AddPictureBox(image, location, size);
slide.AddCustomControl(anyControl, location, size);
```

### Shape Management
```csharp
// Basic shapes
slide.AddRectangle(location, size, fillColor, borderColor);
slide.AddCircle(location, radius, fillColor, borderColor);
slide.AddEllipse(location, size, fillColor, borderColor);
slide.AddLine(startPoint, endPoint, color, width);
slide.AddArrow(location, size, fillColor);

// Advanced shapes
slide.AddShape(ShapeType.Triangle, location, size);
slide.AddCustomShape(graphicsPath, location, size);
```

### Element Manipulation
```csharp
// Find elements
var element = slide.GetElement("elementId");
var textElements = slide.GetElementsOfType<ControlElement>();

// Modify elements
slide.MoveElement(element, newLocation);
slide.ResizeElement(element, newSize);
slide.SetElementZIndex(element, zIndex);
slide.BringToFront(element);
slide.SendToBack(element);

// Remove elements
slide.RemoveElement(element);
slide.RemoveElement("elementId");
```

### Slide Operations
```csharp
// Clear slide
slide.Clear();

// Clone slide
var copy = slide.Clone();

// Export slide
slide.ExportToBitmap("slide.png", 1920, 1080);

// Convert to controls for display
var controls = slide.ToControls();
```

### Presentation Management
```csharp
// Add slides
var slide = presentation.AddSlide("Slide Title");

// Remove slides
presentation.RemoveSlide(slide);

// Reorder slides
presentation.MoveSlide(fromIndex, toIndex);

// Duplicate slides
var copy = presentation.DuplicateSlide(index);
```

## Advanced Features

### 1. Animations
```csharp
element.Animation = AnimationType.FadeIn;
element.AnimationDelay = 500; // 0.5 seconds

// Available animations
AnimationType.None
AnimationType.FadeIn
AnimationType.SlideIn
AnimationType.ZoomIn
AnimationType.RotateIn
AnimationType.Bounce
AnimationType.Flip
```

### 2. Event Handling
```csharp
// Slide events
slide.ElementAdded += (sender, e) => {
    Console.WriteLine($"Added: {e.Element.Name}");
};

slide.ElementRemoved += (sender, e) => {
    Console.WriteLine($"Removed: {e.Element.Name}");
};

slide.ElementModified += (sender, e) => {
    Console.WriteLine($"Modified: {e.Element.Name}");
};

// Presentation events
presentation.SlideAdded += (sender, e) => {
    Console.WriteLine($"Slide added at index {e.Index}");
};
```

### 3. Custom Drawing Operations
```csharp
public class CustomDrawOperation : DrawingOperation
{
    public override void Execute(Graphics graphics, Rectangle bounds)
    {
        // Custom drawing code
        graphics.DrawEllipse(Pens.Red, bounds);
    }

    public override DrawingOperation Clone()
    {
        return new CustomDrawOperation();
    }
}

// Use custom operation
var drawing = slide.AddDrawing();
drawing.Operations.Add(new CustomDrawOperation());
```

### 4. Slide Sizes
```csharp
// Predefined sizes
SlideSize.Standard      // 1024x768 (4:3)
SlideSize.Widescreen    // 1920x1080 (16:9)
SlideSize.A4           // 794x1123 (A4 paper)

// Custom size
var customSize = new SlideSize(1600, 900);
slide.Size = customSize;
```

## Integration Examples

### Example 1: Creating a Title Slide
```csharp
var slide = new SlideAPI
{
    Title = "Presentation Title",
    BackgroundColor = Color.Navy
};

// Add title
var title = slide.AddLabel("Welcome to Our Company", 
    new Point(100, 100), new Size(600, 80));
title.Control.Font = new Font("Arial", 32, FontStyle.Bold);
title.Control.ForeColor = Color.White;

// Add subtitle
var subtitle = slide.AddLabel("Annual Report 2024", 
    new Point(150, 200), new Size(500, 40));
subtitle.Control.Font = new Font("Arial", 18, FontStyle.Italic);
subtitle.Control.ForeColor = Color.LightGray;

// Add decorative elements
slide.AddRectangle(new Point(50, 300), new Size(700, 5), Color.Gold);
```

### Example 2: Data Visualization
```csharp
var slide = new SlideAPI { Title = "Sales Data" };

// Create bar chart
var data = new[] { 120, 150, 180, 200 };
var labels = new[] { "Q1", "Q2", "Q3", "Q4" };

for (int i = 0; i < data.Length; i++)
{
    var x = 100 + i * 150;
    var height = data[i];
    var y = 400 - height;
    
    // Add bar
    slide.AddRectangle(new Point(x, y), new Size(100, height), 
        Color.FromArgb(100 + i * 30, 150, 200));
    
    // Add label
    slide.AddLabel(labels[i], new Point(x + 35, 410), new Size(50, 20));
    
    // Add value
    slide.AddLabel(data[i].ToString(), new Point(x + 40, y - 25), new Size(40, 20));
}
```

### Example 3: Interactive Form
```csharp
var slide = new SlideAPI { Title = "User Input" };

// Add form controls
slide.AddLabel("Name:", new Point(50, 50));
slide.AddTextBox("", new Point(150, 50), new Size(200, 25));

slide.AddLabel("Email:", new Point(50, 100));
slide.AddTextBox("", new Point(150, 100), new Size(200, 25));

var submitButton = slide.AddButton("Submit", new Point(150, 150));
submitButton.Control.Click += (s, e) => {
    MessageBox.Show("Form submitted!");
};
```

## Best Practices

1. **Performance**: Use appropriate element types (prefer shapes over complex controls for simple graphics)
2. **Memory Management**: Dispose of images and graphics resources when done
3. **Event Handling**: Always unsubscribe from events to prevent memory leaks
4. **Z-Index Management**: Use consistent layering for predictable rendering
5. **Animations**: Use sparingly to maintain professional appearance
6. **Custom Properties**: Use for metadata and application-specific data
7. **Error Handling**: Wrap API calls in try-catch blocks for robust applications

## Error Handling

```csharp
try
{
    var slide = new SlideAPI();
    slide.AddTextBox("Test");
    var controls = slide.ToControls();
}
catch (ArgumentException ex)
{
    // Handle invalid arguments
    Console.WriteLine($"Invalid argument: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    // Handle invalid operations
    Console.WriteLine($"Invalid operation: {ex.Message}");
}
```

This comprehensive API provides everything needed to create sophisticated presentations programmatically while maintaining flexibility and ease of use.