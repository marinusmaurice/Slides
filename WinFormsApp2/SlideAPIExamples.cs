using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp2
{
    /// <summary>
    /// Examples demonstrating how to use the comprehensive Slide API
    /// </summary>
    public static class SlideAPIExamples
    {
        /// <summary>
        /// Example 1: Basic slide creation with text and shapes
        /// </summary>
        public static SlideAPI CreateBasicSlide()
        {
            var slide = new SlideAPI
            {
                Title = "Welcome Slide",
                BackgroundColor = Color.LightBlue
            };

            // Add a title
            slide.AddLabel("Welcome to Our Presentation", 
                new Point(100, 50), new Size(600, 80))
                .Control.Font = new Font("Arial", 24, FontStyle.Bold);

            // Add subtitle
            slide.AddLabel("Powered by Advanced Slide API", 
                new Point(150, 120), new Size(500, 40))
                .Control.Font = new Font("Arial", 16, FontStyle.Italic);

            // Add decorative shapes
            slide.AddRectangle(new Point(50, 200), new Size(700, 5), Color.Navy);
            slide.AddCircle(new Point(50, 250), 30, Color.Orange);
            slide.AddCircle(new Point(650, 250), 30, Color.Orange);

            return slide;
        }

        /// <summary>
        /// Example 2: Advanced shapes and custom drawing
        /// </summary>
        public static SlideAPI CreateShapesSlide()
        {
            var slide = new SlideAPI
            {
                Title = "Shapes Showcase",
                BackgroundColor = Color.White
            };

            // Add various shapes
            slide.AddRectangle(new Point(50, 50), new Size(150, 100), Color.LightCoral, Color.Red);
            slide.AddCircle(new Point(250, 50), 50, Color.LightGreen, Color.Green);
            slide.AddEllipse(new Point(400, 50), new Size(120, 80), Color.LightYellow, Color.Orange);
            
            // Add arrow
            slide.AddArrow(new Point(50, 200), new Size(200, 60), Color.Purple);
            
            // Add triangle
            slide.AddShape(ShapeType.Triangle, new Point(300, 200), new Size(100, 100));
            
            // Add star
            slide.AddShape(ShapeType.Star, new Point(450, 180), new Size(120, 120));

            // Add custom shape (heart)
            var heartPath = CreateHeartPath();
            slide.AddCustomShape(heartPath, new Point(600, 200), new Size(80, 80));

            return slide;
        }

        /// <summary>
        /// Example 3: Complex slide with multiple controls
        /// </summary>
        public static SlideAPI CreateControlsSlide()
        {
            var slide = new SlideAPI
            {
                Title = "Controls Demo",
                BackgroundColor = Color.WhiteSmoke
            };

            // Add title
            var title = slide.AddLabel("Interactive Controls", 
                new Point(200, 20), new Size(400, 50));
            title.Control.Font = new Font("Arial", 20, FontStyle.Bold);
            title.Control.ForeColor = Color.DarkBlue;

            // Add text input
            var textBox = slide.AddTextBox("Enter your name here...", 
                new Point(100, 100), new Size(300, 30));
            textBox.Control.Font = new Font("Arial", 12);

            // Add button
            var button = slide.AddButton("Click Me!", 
                new Point(420, 100), new Size(100, 30));
            button.Control.BackColor = Color.LightGreen;

            // Add checkbox
            var checkBox = new CheckBox
            {
                Text = "Enable notifications",
                Location = new Point(100, 150),
                Size = new Size(200, 25)
            };
            slide.AddControl(checkBox);

            // Add combo box
            var comboBox = new ComboBox
            {
                Location = new Point(100, 200),
                Size = new Size(150, 25)
            };
            comboBox.Items.AddRange(new[] { "Option 1", "Option 2", "Option 3" });
            slide.AddControl(comboBox);

            // Add list box
            var listBox = new ListBox
            {
                Location = new Point(400, 150),
                Size = new Size(150, 100)
            };
            listBox.Items.AddRange(new[] { "Item 1", "Item 2", "Item 3", "Item 4" });
            slide.AddControl(listBox);

            return slide;
        }

        /// <summary>
        /// Example 4: Slide with free-hand drawing
        /// </summary>
        public static SlideAPI CreateDrawingSlide()
        {
            var slide = new SlideAPI
            {
                Title = "Drawing Demo",
                BackgroundColor = Color.LemonChiffon
            };

            // Add title
            slide.AddLabel("Free-hand Drawing", 
                new Point(250, 20), new Size(300, 40))
                .Control.Font = new Font("Arial", 18, FontStyle.Bold);

            // Create a signature-like drawing
            var signaturePoints = new List<Point>
            {
                new(100, 150), new(120, 140), new(150, 130), new(180, 135),
                new(200, 145), new(220, 160), new(240, 180), new(250, 200),
                new(240, 220), new(220, 235), new(200, 240), new(180, 235),
                new(160, 225), new(150, 210), new(155, 190), new(170, 175)
            };

            slide.AddFreehandDrawing(signaturePoints, new Pen(Color.Blue, 3));

            // Add drawing instructions
            slide.AddLabel("Signature drawn with API", 
                new Point(100, 260), new Size(200, 25))
                .Control.Font = new Font("Arial", 10, FontStyle.Italic);

            return slide;
        }

        /// <summary>
        /// Example 5: Data visualization slide
        /// </summary>
        public static SlideAPI CreateDataSlide()
        {
            var slide = new SlideAPI
            {
                Title = "Data Visualization",
                BackgroundColor = Color.White
            };

            // Add title
            slide.AddLabel("Sales Performance Q1-Q4", 
                new Point(200, 20), new Size(400, 40))
                .Control.Font = new Font("Arial", 18, FontStyle.Bold);

            // Create simple bar chart using rectangles
            var quarters = new[] { "Q1", "Q2", "Q3", "Q4" };
            var values = new[] { 120, 150, 180, 200 };
            var colors = new[] { Color.Red, Color.Green, Color.Blue, Color.Orange };

            for (int i = 0; i < quarters.Length; i++)
            {
                var x = 100 + i * 120;
                var height = values[i];
                var y = 300 - height;

                // Add bar
                slide.AddRectangle(new Point(x, y), new Size(80, height), colors[i]);
                
                // Add label
                slide.AddLabel(quarters[i], new Point(x + 20, 310), new Size(40, 20))
                    .Control.Font = new Font("Arial", 12, FontStyle.Bold);
                
                // Add value
                slide.AddLabel(values[i].ToString(), new Point(x + 25, y - 25), new Size(40, 20))
                    .Control.Font = new Font("Arial", 10);
            }

            return slide;
        }

        /// <summary>
        /// Example 6: Creating a complete presentation
        /// </summary>
        public static PresentationAPI CreateSamplePresentation()
        {
            var presentation = new PresentationAPI
            {
                Title = "Sample Presentation",
                Author = "Slide API Demo"
            };

            // Add example slides
            var slide1 = CreateBasicSlide();
            presentation.Slides.Add(slide1);

            var slide2 = CreateShapesSlide();
            presentation.Slides.Add(slide2);

            var slide3 = CreateControlsSlide();
            presentation.Slides.Add(slide3);

            var slide4 = CreateDrawingSlide();
            presentation.Slides.Add(slide4);

            var slide5 = CreateDataSlide();
            presentation.Slides.Add(slide5);

            return presentation;
        }

        /// <summary>
        /// Example 7: Advanced element manipulation
        /// </summary>
        public static void DemonstrateElementManipulation(SlideAPI slide)
        {
            // Add elements
            var textElement = slide.AddLabel("Rotated Text", new Point(200, 100), new Size(150, 30));
            var shapeElement = slide.AddRectangle(new Point(200, 150), new Size(100, 50), Color.Yellow);

            // Apply transformations
            textElement.Rotation = 15f; // Rotate 15 degrees
            shapeElement.Opacity = 0.7f; // Semi-transparent

            // Set Z-index for layering
            slide.BringToFront(textElement);
            slide.SendToBack(shapeElement);

            // Add custom properties
            textElement.CustomProperties["IsHighlighted"] = true;
            textElement.CustomProperties["ImportanceLevel"] = 5;

            // Set animations
            textElement.Animation = AnimationType.FadeIn;
            textElement.AnimationDelay = 1000; // 1 second delay

            shapeElement.Animation = AnimationType.SlideIn;
            shapeElement.AnimationDelay = 2000; // 2 second delay
        }

        /// <summary>
        /// Example 8: Event handling
        /// </summary>
        public static void DemonstrateEventHandling()
        {
            var presentation = new PresentationAPI();

            // Subscribe to presentation events
            presentation.SlideAdded += (sender, e) =>
            {
                Console.WriteLine($"Slide added: {e.Slide.Title} at index {e.Index}");
            };

            presentation.SlideRemoved += (sender, e) =>
            {
                Console.WriteLine($"Slide removed: {e.Slide.Title} from index {e.Index}");
            };

            var slide = new SlideAPI { Title = "Event Demo" };

            // Subscribe to slide element events
            slide.ElementAdded += (sender, e) =>
            {
                Console.WriteLine($"Element added: {e.Element.Name} ({e.Element.ElementType})");
            };

            slide.ElementRemoved += (sender, e) =>
            {
                Console.WriteLine($"Element removed: {e.Element.Name}");
            };

            slide.ElementModified += (sender, e) =>
            {
                Console.WriteLine($"Element modified: {e.Element.Name}");
            };

            // Add slide and elements to trigger events
            presentation.Slides.Add(slide);
            slide.AddLabel("Test Label");
            slide.AddRectangle();
        }

        /// <summary>
        /// Helper method to create a heart-shaped path
        /// </summary>
        private static GraphicsPath CreateHeartPath()
        {
            var path = new GraphicsPath();
            
            // Create heart shape using curves
            var points = new PointF[]
            {
                new(40, 20), new(20, 0), new(0, 10), new(0, 30),
                new(20, 50), new(40, 70), new(60, 50), new(80, 30),
                new(80, 10), new(60, 0), new(40, 20)
            };
            
            path.AddCurve(points);
            return path;
        }

        /// <summary>
        /// Example 9: Export functionality
        /// </summary>
        public static void DemonstrateExport(SlideAPI slide)
        {
            // Export slide as image
            slide.ExportToBitmap("slide_export.png", 1920, 1080);
            
            // Export with custom size
            slide.ExportToBitmap("slide_thumbnail.png", 400, 300);
        }

        /// <summary>
        /// Example 10: Working with different slide sizes
        /// </summary>
        public static SlideAPI CreateCustomSizeSlide()
        {
            var slide = new SlideAPI
            {
                Title = "Custom Size Slide",
                Size = new SlideSize(1600, 900), // Custom 16:9 ratio
                BackgroundColor = Color.DarkSlateBlue
            };

            // Add content that utilizes the custom size
            slide.AddLabel("Wide Format Presentation", 
                new Point(500, 100), new Size(600, 80))
                .Control.Font = new Font("Arial", 32, FontStyle.Bold);

            return slide;
        }
    }
}