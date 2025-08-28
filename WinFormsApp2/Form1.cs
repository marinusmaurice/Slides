using System.Drawing.Drawing2D;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private PresentationAPI presentation;
        private int currentSlideIndex;
        private TextBox? currentTextBox;
        private Font currentFont;
        private bool isBold, isItalic, isUnderline;
        private Color currentFillColor = Color.Blue;
        private Color currentBorderColor = Color.Black;
        private Control? selectedElement;
        private bool isDrawingMode = false;
        private List<Point> drawingPoints = new List<Point>();

        public Form1()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            presentation = new PresentationAPI();
            currentSlideIndex = 0;
            currentFont = new Font("Arial", 14);
            isBold = false;
            isItalic = false;
            isUnderline = false;

            // Set window title
            this.Text = "PowerPoint Clone - Advanced Slide API";

            // Initialize color buttons with default colors
            fillColorButton.BackColor = currentFillColor;
            borderColorButton.BackColor = currentBorderColor;

            // Initialize font combo box
            foreach (FontFamily fontFamily in FontFamily.Families)
            {
                fontComboBox.Items.Add(fontFamily.Name);
            }
            fontComboBox.SelectedItem = "Arial";

            // Initialize font size combo box
            int[] fontSizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 72 };
            foreach (int size in fontSizes)
            {
                fontSizeComboBox.Items.Add(size.ToString());
            }
            fontSizeComboBox.SelectedItem = "14";

            // Initialize animation combo box
            foreach (AnimationType animation in Enum.GetValues<AnimationType>())
            {
                animationComboBox.Items.Add(animation.ToString());
            }
            animationComboBox.SelectedItem = "None";

            // Subscribe to presentation events
            presentation.SlideAdded += (s, e) => UpdateSlidesList();
            presentation.SlideRemoved += (s, e) => UpdateSlidesList();

            // Create first slide
            AddNewSlide();
            
            // Add keyboard shortcuts for slideshow
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            
            // Show helpful status message
            statusLabel.Text = "Ready - Press F9 to test shapes";
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Global keyboard shortcuts
            if (e.KeyCode == Keys.F5)
            {
                StartSlideShow(0); // Start from beginning
            }
            else if (e.KeyCode == Keys.F5 && e.Shift)
            {
                StartSlideShow(currentSlideIndex); // Start from current slide
            }
            else if (e.KeyCode == Keys.Delete && selectedElement != null)
            {
                DeleteSelectedElement();
            }
            else if (e.KeyCode == Keys.F9) // Add F9 key for testing shapes
            {
                TestShapes();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateSlidesList();
            UpdateStatusBar();
            InitializeSlidesContextMenu();
        }

        #region Slide Management

        private void AddNewSlide()
        {
            var slide = presentation.AddSlide();
            currentSlideIndex = presentation.Slides.Count - 1;
            UpdateSlidesList();
            UpdateStatusBar();
            LoadCurrentSlide();
        }

        private void UpdateSlidesList()
        {
            slidesListBox.Items.Clear();
            for (int i = 0; i < presentation.Slides.Count; i++)
            {
                slidesListBox.Items.Add(presentation.Slides[i]);
            }
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                slidesListBox.SelectedIndex = currentSlideIndex;
            }
        }

        private void UpdateStatusBar()
        {
            slideCountLabel.Text = $"Slide {currentSlideIndex + 1} of {presentation.Slides.Count}";
            zoomLabel.Text = "Zoom: 100%";
        }

        private void LoadCurrentSlide()
        {
            slideContentPanel.Controls.Clear();
            selectedElement = null;
            
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = $"Loading slide with {currentSlide.Elements.Count} elements...";
                
                try
                {
                    var controls = currentSlide.ToControls();
                    statusLabel.Text = $"Created {controls.Count} controls from {currentSlide.Elements.Count} elements";
                    
                    foreach (var control in controls)
                    {
                        slideContentPanel.Controls.Add(control);
                        
                        // Add click event for selection
                        control.Click += (s, e) => {
                            selectedElement = control;
                            statusLabel.Text = $"Selected: {control.GetType().Name} at {control.Location}";
                        };
                        
                        // Ensure the control is visible and properly sized
                        control.Visible = true;
                        if (control.Size.Width == 0 || control.Size.Height == 0)
                        {
                            control.Size = new Size(100, 100); // Default size for zero-sized controls
                        }
                    }
                    
                    // Set background color
                    slideContentPanel.BackColor = currentSlide.BackgroundColor;
                    
                    // Set background image if exists
                    if (currentSlide.BackgroundImage != null)
                    {
                        slideContentPanel.BackgroundImage = currentSlide.BackgroundImage;
                        slideContentPanel.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                    else
                    {
                        slideContentPanel.BackgroundImage = null;
                    }
                    
                    statusLabel.Text = $"Slide loaded: {controls.Count} controls displayed";
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error loading slide: {ex.Message}";
                    MessageBox.Show($"Error loading slide: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
            slideContentPanel.Invalidate();
            
            // Update window title with current slide info
            this.Text = $"PowerPoint Clone - Slide {currentSlideIndex + 1} of {presentation.Slides.Count}";
        }

        #endregion

        #region Menu Event Handlers

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            presentation = new PresentationAPI();
            currentSlideIndex = 0;
            AddNewSlide();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Open functionality not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Save functionality not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Save As functionality not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void exportAsImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                using var saveDialog = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp",
                    DefaultExt = "png"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var currentSlide = presentation.Slides[currentSlideIndex];
                        currentSlide.ExportToBitmap(saveDialog.FileName, 1920, 1080);
                        MessageBox.Show("Slide exported successfully!", "Export Complete", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error exporting slide: {ex.Message}", "Export Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void newSlideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewSlide();
        }

        private void startFromBeginningToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (presentation.Slides.Count == 0)
            {
                MessageBox.Show("No slides to present. Please create at least one slide.", "No Slides", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartSlideShow(0);
        }

        private void startFromCurrentSlideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (presentation.Slides.Count == 0)
            {
                MessageBox.Show("No slides to present. Please create at least one slide.", "No Slides", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            StartSlideShow(currentSlideIndex);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("PowerPoint Clone\nVersion 2.0\nBuilt with Windows Forms\nFeaturing Advanced Slide API\n\nSupports:\n- Any WinForms Control\n- Custom Shapes\n- Free-hand Drawing\n- Animations\n- Advanced Element Management", 
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void apiDocumentationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("API Documentation is available in the API_Documentation.md file in the project directory.", 
                "API Documentation", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void examplesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Would you like to load example slides to see the API in action?", 
                "Load Examples", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoadExampleSlides();
            }
        }

        // Add a simple test method for shapes
        private void TestShapes()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                
                // Clear existing elements
                currentSlide.Clear();
                
                // Add a simple rectangle with bright colors for visibility
                var rect = currentSlide.AddRectangle(new Point(50, 50), new Size(150, 100), 
                    Color.Red, Color.Black);
                
                // Add a circle
                var circle = currentSlide.AddCircle(new Point(250, 50), 75, 
                    Color.Blue, Color.Black);
                
                // Add a triangle
                var triangle = currentSlide.AddShape(ShapeType.Triangle, new Point(450, 50), new Size(120, 100));
                triangle.FillColor = Color.Green;
                triangle.BorderColor = Color.Black;
                
                statusLabel.Text = $"Test shapes added: Rectangle, Circle, Triangle";
                LoadCurrentSlide();
            }
        }

        #endregion

        #region Control Methods

        private void textBoxToolStripMenuItem_Click(object sender, EventArgs e) => AddTextBox();
        private void addTextButton_Click(object sender, EventArgs e) => AddTextBox();

        private void labelToolStripMenuItem_Click(object sender, EventArgs e) => AddLabel();
        private void addLabelButton_Click(object sender, EventArgs e) => AddLabel();

        private void buttonToolStripMenuItem_Click(object sender, EventArgs e) => AddButton();
        private void addButtonButton_Click(object sender, EventArgs e) => AddButton();

        private void imageToolStripMenuItem_Click(object sender, EventArgs e) => AddImage();
        private void addImageButton_Click(object sender, EventArgs e) => AddImage();

        private void checkBoxToolStripMenuItem_Click(object sender, EventArgs e) => AddCheckBox();
        private void comboBoxToolStripMenuItem_Click(object sender, EventArgs e) => AddComboBox();
        private void listBoxToolStripMenuItem_Click(object sender, EventArgs e) => AddListBox();

        private void AddTextBox()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                var element = currentSlide.AddTextBox("Click to edit text", 
                    new Point(50, 50), new Size(200, 25));
                
                var textBox = element.Control as TextBox;
                if (textBox != null)
                {
                    textBox.Font = GetCurrentFont();
                    textBox.Enter += (s, e) => currentTextBox = textBox;
                    textBox.Leave += (s, e) => currentTextBox = null;
                }
                
                LoadCurrentSlide();
                textBox?.Focus();
            }
        }

        private void AddLabel()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                var element = currentSlide.AddLabel("Label Text", 
                    new Point(50, 50), new Size(100, 25));
                
                var label = element.Control as Label;
                if (label != null)
                {
                    label.Font = GetCurrentFont();
                }
                
                LoadCurrentSlide();
            }
        }

        private void AddButton()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                var element = currentSlide.AddButton("Button", 
                    new Point(50, 50), new Size(100, 30));
                
                var button = element.Control as Button;
                if (button != null)
                {
                    button.Font = GetCurrentFont();
                    button.Click += (s, e) => MessageBox.Show("Button clicked!", "Button Event");
                }
                
                LoadCurrentSlide();
            }
        }

        private void AddImage()
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var image = Image.FromFile(openFileDialog.FileName);
                        if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
                        {
                            var currentSlide = presentation.Slides[currentSlideIndex];
                            currentSlide.AddPictureBox(image, new Point(100, 100), new Size(200, 150));
                            LoadCurrentSlide();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AddCheckBox()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var checkBox = new CheckBox
                {
                    Text = "Check me",
                    Location = new Point(50, 50),
                    Size = new Size(100, 25),
                    Font = GetCurrentFont()
                };
                
                var currentSlide = presentation.Slides[currentSlideIndex];
                currentSlide.AddControl(checkBox);
                LoadCurrentSlide();
            }
        }

        private void AddComboBox()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var comboBox = new ComboBox
                {
                    Location = new Point(50, 50),
                    Size = new Size(150, 25),
                    Font = GetCurrentFont()
                };
                comboBox.Items.AddRange(new[] { "Option 1", "Option 2", "Option 3" });
                
                var currentSlide = presentation.Slides[currentSlideIndex];
                currentSlide.AddControl(comboBox);
                LoadCurrentSlide();
            }
        }

        private void AddListBox()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var listBox = new ListBox
                {
                    Location = new Point(50, 50),
                    Size = new Size(150, 100),
                    Font = GetCurrentFont()
                };
                listBox.Items.AddRange(new[] { "Item 1", "Item 2", "Item 3", "Item 4" });
                
                var currentSlide = presentation.Slides[currentSlideIndex];
                currentSlide.AddControl(listBox);
                LoadCurrentSlide();
            }
        }

        #endregion

        #region Shape Methods

        private void rectangleToolStripMenuItem_Click(object sender, EventArgs e) => AddRectangle();
        private void rectangleButton_Click(object sender, EventArgs e) => AddRectangle();

        private void circleToolStripMenuItem_Click(object sender, EventArgs e) => AddCircle();
        private void circleButton_Click(object sender, EventArgs e) => AddCircle();

        private void ellipseToolStripMenuItem_Click(object sender, EventArgs e) => AddEllipse();
        private void ellipseButton_Click(object sender, EventArgs e) => AddEllipse();

        private void lineToolStripMenuItem_Click(object sender, EventArgs e) => AddLine();
        private void lineButton_Click(object sender, EventArgs e) => AddLine();

        private void arrowToolStripMenuItem_Click(object sender, EventArgs e) => AddArrow();
        private void arrowButton_Click(object sender, EventArgs e) => AddArrow();

        private void triangleToolStripMenuItem_Click(object sender, EventArgs e) => AddTriangle();
        private void triangleButton_Click(object sender, EventArgs e) => AddTriangle();

        private void starToolStripMenuItem_Click(object sender, EventArgs e) => AddStar();
        private void starButton_Click(object sender, EventArgs e) => AddStar();

        private void AddRectangle()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = "Adding rectangle...";
                
                try
                {
                    var shape = currentSlide.AddRectangle(new Point(150, 150), new Size(100, 80), 
                        currentFillColor, currentBorderColor);
                    
                    statusLabel.Text = $"Rectangle added: {shape.Id} at {shape.Location}";
                    LoadCurrentSlide();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error adding rectangle: {ex.Message}";
                    MessageBox.Show($"Error adding rectangle: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddCircle()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = "Adding circle...";
                
                try
                {
                    var shape = currentSlide.AddCircle(new Point(200, 200), 50, 
                        currentFillColor, currentBorderColor);
                    
                    statusLabel.Text = $"Circle added: {shape.Id} at {shape.Location}";
                    LoadCurrentSlide();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error adding circle: {ex.Message}";
                    MessageBox.Show($"Error adding circle: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddEllipse()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = "Adding ellipse...";
                
                try
                {
                    var shape = currentSlide.AddEllipse(new Point(150, 150), new Size(120, 80), 
                        currentFillColor, currentBorderColor);
                    
                    statusLabel.Text = $"Ellipse added: {shape.Id} at {shape.Location}";
                    LoadCurrentSlide();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error adding ellipse: {ex.Message}";
                    MessageBox.Show($"Error adding ellipse: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddLine()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = "Adding line...";
                
                try
                {
                    var shape = currentSlide.AddLine(new Point(100, 100), new Point(200, 150), 
                        currentBorderColor, 2);
                    
                    statusLabel.Text = $"Line added: {shape.Id} at {shape.Location}";
                    LoadCurrentSlide();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error adding line: {ex.Message}";
                    MessageBox.Show($"Error adding line: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddArrow()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = "Adding arrow...";
                
                try
                {
                    var shape = currentSlide.AddArrow(new Point(100, 250), new Size(150, 50), currentFillColor);
                    
                    statusLabel.Text = $"Arrow added: {shape.Id} at {shape.Location}";
                    LoadCurrentSlide();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error adding arrow: {ex.Message}";
                    MessageBox.Show($"Error adding arrow: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddTriangle()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = "Adding triangle...";
                
                try
                {
                    var shape = currentSlide.AddShape(ShapeType.Triangle, new Point(150, 150), new Size(100, 100));
                    shape.FillColor = currentFillColor;
                    shape.BorderColor = currentBorderColor;
                    
                    statusLabel.Text = $"Triangle added: {shape.Id} at {shape.Location}";
                    LoadCurrentSlide();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error adding triangle: {ex.Message}";
                    MessageBox.Show($"Error adding triangle: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddStar()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                statusLabel.Text = "Adding star...";
                
                try
                {
                    var shape = currentSlide.AddShape(ShapeType.Star, new Point(150, 150), new Size(100, 100));
                    shape.FillColor = currentFillColor;
                    shape.BorderColor = currentBorderColor;
                    
                    statusLabel.Text = $"Star added: {shape.Id} at {shape.Location}";
                    LoadCurrentSlide();
                }
                catch (Exception ex)
                {
                    statusLabel.Text = $"Error adding star: {ex.Message}";
                    MessageBox.Show($"Error adding star: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Format and Properties

        private void fillColorButton_Click(object sender, EventArgs e)
        {
            using var colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                currentFillColor = colorDialog.Color;
                fillColorButton.BackColor = currentFillColor;
            }
        }

        private void borderColorButton_Click(object sender, EventArgs e)
        {
            using var colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                currentBorderColor = colorDialog.Color;
                borderColorButton.BackColor = currentBorderColor;
            }
        }

        private void backgroundColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                using var colorDialog = new ColorDialog();
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    var currentSlide = presentation.Slides[currentSlideIndex];
                    currentSlide.BackgroundColor = colorDialog.Color;
                    LoadCurrentSlide();
                }
            }
        }

        private void backgroundImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                using var openDialog = new OpenFileDialog
                {
                    Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
                };

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var image = Image.FromFile(openDialog.FileName);
                        var currentSlide = presentation.Slides[currentSlideIndex];
                        currentSlide.BackgroundImage = image;
                        LoadCurrentSlide();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading image: {ex.Message}", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void standardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSlideSize(SlideSize.Standard);
        }

        private void widescreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSlideSize(SlideSize.Widescreen);
        }

        private void a4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSlideSize(SlideSize.A4);
        }

        private void customSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Create a simple input dialog instead of using Microsoft.VisualBasic
            using (var inputForm = CreateInputDialog("Enter custom size (width,height):", "Custom Size", "1600,900"))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string input = inputForm.Tag?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(input))
                    {
                        var parts = input.Split(',');
                        if (parts.Length == 2 && int.TryParse(parts[0], out int width) && int.TryParse(parts[1], out int height))
                        {
                            SetSlideSize(new SlideSize(width, height));
                        }
                    }
                }
            }
        }

        private void SetSlideSize(SlideSize size)
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var currentSlide = presentation.Slides[currentSlideIndex];
                currentSlide.Size = size;
                slideContentPanel.Size = new Size(size.Width, size.Height);
                LoadCurrentSlide();
            }
        }

        private void bringToFrontToolStripMenuItem_Click(object sender, EventArgs e) => BringSelectedToFront();
        private void bringToFrontButton_Click(object sender, EventArgs e) => BringSelectedToFront();

        private void sendToBackToolStripMenuItem_Click(object sender, EventArgs e) => SendSelectedToBack();
        private void sendToBackButton_Click(object sender, EventArgs e) => SendSelectedToBack();

        private void rotateToolStripMenuItem_Click(object sender, EventArgs e) => RotateSelected();
        private void rotateLeftButton_Click(object sender, EventArgs e) => RotateSelectedLeft();
        private void rotateRightButton_Click(object sender, EventArgs e) => RotateSelectedRight();

        private void animationToolStripMenuItem_Click(object sender, EventArgs e) => SetSelectedAnimation();
        private void animationComboBox_SelectedIndexChanged(object sender, EventArgs e) => SetSelectedAnimation();

        private void BringSelectedToFront()
        {
            // Implementation would require tracking selected element in API
            statusLabel.Text = "Bring to front functionality - requires element selection";
        }

        private void SendSelectedToBack()
        {
            statusLabel.Text = "Send to back functionality - requires element selection";
        }

        private void RotateSelected()
        {
            using (var inputForm = CreateInputDialog("Enter rotation angle (degrees):", "Rotate Element", "15"))
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string input = inputForm.Tag?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(input) && float.TryParse(input, out float angle))
                    {
                        statusLabel.Text = $"Rotation functionality - would rotate by {angle} degrees";
                    }
                }
            }
        }

        private void RotateSelectedLeft()
        {
            statusLabel.Text = "Rotate left by 15 degrees";
        }

        private void RotateSelectedRight()
        {
            statusLabel.Text = "Rotate right by 15 degrees";
        }

        private void SetSelectedAnimation()
        {
            if (animationComboBox.SelectedItem != null)
            {
                statusLabel.Text = $"Animation set to: {animationComboBox.SelectedItem}";
            }
        }

        #endregion

        #region Drawing

        private void freeHandDrawingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isDrawingMode = !isDrawingMode;
            if (isDrawingMode)
            {
                statusLabel.Text = "Drawing mode enabled - click and drag to draw";
                slideContentPanel.Cursor = Cursors.Cross;
                drawingPoints.Clear();
            }
            else
            {
                statusLabel.Text = "Drawing mode disabled";
                slideContentPanel.Cursor = Cursors.Default;
                
                if (drawingPoints.Count > 1 && currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
                {
                    var currentSlide = presentation.Slides[currentSlideIndex];
                    currentSlide.AddFreehandDrawing(drawingPoints, new Pen(currentBorderColor, 2));
                    LoadCurrentSlide();
                }
                
                drawingPoints.Clear();
            }
        }

        #endregion

        #region Slide Navigation and Management

        private void slidesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (slidesListBox.SelectedIndex >= 0)
            {
                currentSlideIndex = slidesListBox.SelectedIndex;
                LoadCurrentSlide();
                UpdateStatusBar();
            }
        }

        private void slidesListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            
            var slide = presentation.Slides[e.Index];
            var rect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 5, e.Bounds.Width - 10, e.Bounds.Height - 10);
            
            // Draw slide thumbnail background with gradient
            using (var brush = new LinearGradientBrush(rect, Color.White, Color.LightGray, 45))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
            
            // Draw border with current slide highlight
            var borderColor = (e.Index == currentSlideIndex) ? Color.Blue : Color.Black;
            var borderWidth = (e.Index == currentSlideIndex) ? 2 : 1;
            using (var pen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawRectangle(pen, rect);
            }
            
            // Draw slide number
            using (var font = new Font("Arial", 8, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString($"{e.Index + 1}", font, brush, rect.X + 2, rect.Y + 2);
            }
            
            // Draw mini preview of slide content
            if (slide.Elements.Count > 0)
            {
                var previewRect = new Rectangle(rect.X + 20, rect.Y + 15, rect.Width - 25, rect.Height - 20);
                using (var font = new Font("Arial", 6))
                using (var brush = new SolidBrush(Color.DarkBlue))
                {
                    var elementCount = slide.Elements.Count;
                    var elementInfo = elementCount == 1 ? "1 element" : $"{elementCount} elements";
                    e.Graphics.DrawString(elementInfo, font, brush, previewRect);
                }
            }
            
            e.DrawFocusRectangle();
        }

        private void addSlideButton_Click(object sender, EventArgs e)
        {
            AddNewSlide();
        }

        private void deleteSlideButton_Click(object sender, EventArgs e)
        {
            if (presentation.Slides.Count > 1 && currentSlideIndex >= 0)
            {
                var slideToRemove = presentation.Slides[currentSlideIndex];
                presentation.RemoveSlide(slideToRemove);
                
                if (currentSlideIndex >= presentation.Slides.Count)
                {
                    currentSlideIndex = presentation.Slides.Count - 1;
                }
                UpdateSlidesList();
                UpdateStatusBar();
                LoadCurrentSlide();
            }
        }

        private void duplicateSlideButton_Click(object sender, EventArgs e)
        {
            DuplicateCurrentSlide();
        }

        private void slideTemplatesButton_Click(object sender, EventArgs e)
        {
            var templateMenu = new ContextMenuStrip();
            
            var basicTemplate = new ToolStripMenuItem("Basic Slide");
            basicTemplate.Click += (s, e) => CreateBasicTemplate();
            
            var titleTemplate = new ToolStripMenuItem("Title Slide");
            titleTemplate.Click += (s, e) => CreateTitleTemplate();
            
            var dataTemplate = new ToolStripMenuItem("Data Slide");
            dataTemplate.Click += (s, e) => CreateDataTemplate();
            
            var shapesTemplate = new ToolStripMenuItem("Shapes Demo");
            shapesTemplate.Click += (s, e) => CreateShapesTemplate();
            
            templateMenu.Items.AddRange(new ToolStripItem[] 
            { 
                basicTemplate, titleTemplate, dataTemplate, shapesTemplate 
            });
            
            templateMenu.Show(slideTemplatesButton, new Point(0, slideTemplatesButton.Height));
        }

        #endregion

        #region Template Methods

        private void CreateBasicTemplate()
        {
            var slide = SlideAPIExamples.CreateBasicSlide();
            presentation.Slides.Add(slide);
            currentSlideIndex = presentation.Slides.Count - 1;
            UpdateSlidesList();
            LoadCurrentSlide();
        }

        private void CreateTitleTemplate()
        {
            var slide = presentation.AddSlide("Title Slide");
            slide.BackgroundColor = Color.Navy;
            
            var title = slide.AddLabel("Presentation Title", new Point(100, 150), new Size(600, 80));
            title.Control.Font = new Font("Arial", 32, FontStyle.Bold);
            title.Control.ForeColor = Color.White;
            
            var subtitle = slide.AddLabel("Subtitle", new Point(150, 250), new Size(500, 40));
            subtitle.Control.Font = new Font("Arial", 18, FontStyle.Italic);
            subtitle.Control.ForeColor = Color.LightGray;
            
            currentSlideIndex = presentation.Slides.Count - 1;
            UpdateSlidesList();
            LoadCurrentSlide();
        }

        private void CreateDataTemplate()
        {
            var slide = SlideAPIExamples.CreateDataSlide();
            presentation.Slides.Add(slide);
            currentSlideIndex = presentation.Slides.Count - 1;
            UpdateSlidesList();
            LoadCurrentSlide();
        }

        private void CreateShapesTemplate()
        {
            var slide = SlideAPIExamples.CreateShapesSlide();
            presentation.Slides.Add(slide);
            currentSlideIndex = presentation.Slides.Count - 1;
            UpdateSlidesList();
            LoadCurrentSlide();
        }

        private void LoadExampleSlides()
        {
            presentation = SlideAPIExamples.CreateSamplePresentation();
            currentSlideIndex = 0;
            UpdateSlidesList();
            LoadCurrentSlide();
            UpdateStatusBar();
        }

        #endregion

        #region Helper Methods

        private Font GetCurrentFont()
        {
            var style = FontStyle.Regular;
            if (isBold) style |= FontStyle.Bold;
            if (isItalic) style |= FontStyle.Italic;
            if (isUnderline) style |= FontStyle.Underline;
            
            return new Font(fontComboBox.Text, float.Parse(fontSizeComboBox.Text), style);
        }

        private void fontComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCurrentFont();
        }

        private void fontSizeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCurrentFont();
        }

        private void boldButton_Click(object sender, EventArgs e)
        {
            isBold = !isBold;
            boldButton.Checked = isBold;
            UpdateCurrentFont();
        }

        private void italicButton_Click(object sender, EventArgs e)
        {
            isItalic = !isItalic;
            italicButton.Checked = isItalic;
            UpdateCurrentFont();
        }

        private void underlineButton_Click(object sender, EventArgs e)
        {
            isUnderline = !isUnderline;
            underlineButton.Checked = isUnderline;
            UpdateCurrentFont();
        }

        private void UpdateCurrentFont()
        {
            if (currentTextBox != null)
            {
                currentTextBox.Font = GetCurrentFont();
            }
        }

        private void DeleteSelectedElement()
        {
            if (selectedElement != null)
            {
                slideContentPanel.Controls.Remove(selectedElement);
                selectedElement = null;
                statusLabel.Text = "Element deleted";
            }
        }

        private void previewButton_Click(object sender, EventArgs e)
        {
            StartSlideShow(currentSlideIndex);
        }

        // Helper method to create a simple input dialog
        private Form CreateInputDialog(string text, string caption, string defaultValue)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 350, Text = text };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 350, Text = defaultValue };
            Button confirmation = new Button() { Text = "OK", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "Cancel", Left = 290, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            confirmation.Click += (sender, e) => { prompt.Tag = textBox.Text; prompt.Close(); };
            cancel.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            return prompt;
        }

        #endregion

        #region Panel Events

        private void slideContentPanel_Paint(object sender, PaintEventArgs e)
        {
            // Draw grid or guidelines if needed
            using (var pen = new Pen(Color.LightGray, 1))
            {
                pen.DashStyle = DashStyle.Dot;
                // Draw some grid lines for alignment
                for (int x = 0; x < slideContentPanel.Width; x += 50)
                {
                    e.Graphics.DrawLine(pen, x, 0, x, slideContentPanel.Height);
                }
                for (int y = 0; y < slideContentPanel.Height; y += 50)
                {
                    e.Graphics.DrawLine(pen, 0, y, slideContentPanel.Width, y);
                }
            }
        }

        private void slideContentPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (isDrawingMode)
            {
                drawingPoints.Add(e.Location);
                statusLabel.Text = $"Drawing points: {drawingPoints.Count}";
            }
            else
            {
                slideContentPanel.Focus();
                selectedElement = null;
                statusLabel.Text = "Ready";
            }
        }

        private void slideContentPanel_MouseMove(object sender, MouseEventArgs e)
        {
            coordinatesLabel.Text = $"X: {e.X}, Y: {e.Y}";
            
            if (isDrawingMode && e.Button == MouseButtons.Left)
            {
                drawingPoints.Add(e.Location);
            }
        }

        #endregion

        #region Slideshow and Context Menu

        private void StartSlideShow(int startIndex)
        {
            try
            {
                // Validate that we have slides to show
                if (presentation.Slides == null || presentation.Slides.Count == 0)
                {
                    MessageBox.Show("No slides available for presentation.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ensure start index is valid
                if (startIndex < 0 || startIndex >= presentation.Slides.Count)
                {
                    startIndex = 0;
                }

                // Convert SlideAPI to old format for compatibility with existing slideshow
                var compatibilitySlides = ConvertToCompatibilityFormat();

                // Show slideshow options dialog
                using (var optionsForm = new SlideshowOptionsForm())
                {
                    if (optionsForm.ShowDialog() == DialogResult.OK)
                    {
                        var slideShowForm = new SlideshowForm(compatibilitySlides, startIndex);
                        
                        // Apply options from dialog
                        if (optionsForm.AutoAdvance)
                        {
                            slideShowForm.SetAutoAdvance(optionsForm.AdvanceInterval);
                        }
                        
                        slideShowForm.SetLoopPresentation(optionsForm.LoopPresentation);
                        slideShowForm.SetShowControls(optionsForm.ShowControls);
                        
                        slideShowForm.ShowDialog();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting slideshow: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Slide> ConvertToCompatibilityFormat()
        {
            var compatibilitySlides = new List<Slide>();
            
            foreach (var apiSlide in presentation.Slides)
            {
                var slide = new Slide(apiSlide.Title);
                var controls = apiSlide.ToControls();
                slide.Elements.AddRange(controls);
                compatibilitySlides.Add(slide);
            }
            
            return compatibilitySlides;
        }

        private void InitializeSlidesContextMenu()
        {
            var contextMenu = new ContextMenuStrip();
            
            var duplicateItem = new ToolStripMenuItem("Duplicate Slide");
            duplicateItem.Click += (s, e) => DuplicateCurrentSlide();
            
            var moveUpItem = new ToolStripMenuItem("Move Up");
            moveUpItem.Click += (s, e) => MoveSlideUp();
            
            var moveDownItem = new ToolStripMenuItem("Move Down");
            moveDownItem.Click += (s, e) => MoveSlideDown();
            
            var deleteItem = new ToolStripMenuItem("Delete Slide");
            deleteItem.Click += (s, e) => DeleteCurrentSlide();

            var separator1 = new ToolStripSeparator();
            
            var addShapeMenu = new ToolStripMenuItem("Add Shape");
            var rectangleItem = new ToolStripMenuItem("Rectangle");
            rectangleItem.Click += (s, e) => AddRectangle();
            var circleItem = new ToolStripMenuItem("Circle");
            circleItem.Click += (s, e) => AddCircle();
            var arrowItem = new ToolStripMenuItem("Arrow");
            arrowItem.Click += (s, e) => AddArrow();
            
            addShapeMenu.DropDownItems.AddRange(new ToolStripItem[] { rectangleItem, circleItem, arrowItem });
            
            contextMenu.Items.AddRange(new ToolStripItem[] 
            { 
                duplicateItem, 
                new ToolStripSeparator(),
                moveUpItem, 
                moveDownItem,
                new ToolStripSeparator(),
                addShapeMenu,
                separator1,
                deleteItem 
            });
            
            slidesListBox.ContextMenuStrip = contextMenu;
        }

        private void DuplicateCurrentSlide()
        {
            if (currentSlideIndex >= 0 && currentSlideIndex < presentation.Slides.Count)
            {
                var duplicatedSlide = presentation.DuplicateSlide(currentSlideIndex);
                currentSlideIndex++;
                UpdateSlidesList();
                UpdateStatusBar();
                LoadCurrentSlide();
            }
        }

        private void MoveSlideUp()
        {
            if (currentSlideIndex > 0)
            {
                presentation.MoveSlide(currentSlideIndex, currentSlideIndex - 1);
                currentSlideIndex--;
                UpdateSlidesList();
                UpdateStatusBar();
            }
        }

        private void MoveSlideDown()
        {
            if (currentSlideIndex < presentation.Slides.Count - 1)
            {
                presentation.MoveSlide(currentSlideIndex, currentSlideIndex + 1);
                currentSlideIndex++;
                UpdateSlidesList();
                UpdateStatusBar();
            }
        }

        private void DeleteCurrentSlide()
        {
            if (presentation.Slides.Count > 1 && currentSlideIndex >= 0)
            {
                var result = MessageBox.Show($"Are you sure you want to delete slide {currentSlideIndex + 1}?", 
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    var slideToRemove = presentation.Slides[currentSlideIndex];
                    presentation.RemoveSlide(slideToRemove);
                    
                    if (currentSlideIndex >= presentation.Slides.Count)
                    {
                        currentSlideIndex = presentation.Slides.Count - 1;
                    }
                    UpdateSlidesList();
                    UpdateStatusBar();
                    LoadCurrentSlide();
                }
            }
            else
            {
                MessageBox.Show("Cannot delete the last remaining slide.", "Cannot Delete", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion
    }

    // Legacy compatibility class
    public class Slide
    {
        public string Title { get; set; }
        public List<Control> Elements { get; set; }

        public Slide(string title)
        {
            Title = title;
            Elements = new List<Control>();
        }

        public override string ToString()
        {
            return Title;
        }
    }
}
