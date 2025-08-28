using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp2
{
    // Custom label that can be drawn on slide background
    public class SlideLabel : Control
    {
        private string _text = "";
        private ContentAlignment _textAlign = ContentAlignment.TopLeft;

        public override string Text 
        { 
            get => _text; 
            set 
            { 
                _text = value ?? ""; 
                Invalidate(); 
            } 
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ContentAlignment TextAlign 
        { 
            get => _textAlign; 
            set 
            { 
                _textAlign = value; 
                Invalidate(); 
            } 
        }

        public SlideLabel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | 
                     ControlStyles.OptimizedDoubleBuffer | 
                     ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!string.IsNullOrEmpty(Text))
            {
                var rect = ClientRectangle;
                var format = new StringFormat();
                
                // Set alignment
                switch (TextAlign)
                {
                    case ContentAlignment.TopLeft:
                        format.Alignment = StringAlignment.Near;
                        format.LineAlignment = StringAlignment.Near;
                        break;
                    case ContentAlignment.TopCenter:
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Near;
                        break;
                    case ContentAlignment.TopRight:
                        format.Alignment = StringAlignment.Far;
                        format.LineAlignment = StringAlignment.Near;
                        break;
                    case ContentAlignment.MiddleLeft:
                        format.Alignment = StringAlignment.Near;
                        format.LineAlignment = StringAlignment.Center;
                        break;
                    case ContentAlignment.MiddleCenter:
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Center;
                        break;
                    case ContentAlignment.MiddleRight:
                        format.Alignment = StringAlignment.Far;
                        format.LineAlignment = StringAlignment.Center;
                        break;
                    case ContentAlignment.BottomLeft:
                        format.Alignment = StringAlignment.Near;
                        format.LineAlignment = StringAlignment.Far;
                        break;
                    case ContentAlignment.BottomCenter:
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Far;
                        break;
                    case ContentAlignment.BottomRight:
                        format.Alignment = StringAlignment.Far;
                        format.LineAlignment = StringAlignment.Far;
                        break;
                }

                using (var brush = new SolidBrush(ForeColor))
                {
                    e.Graphics.DrawString(Text, Font, brush, rect, format);
                }
            }
            
            base.OnPaint(e);
        }
    }

    public partial class SlideshowForm : Form
    {
        private List<Slide> slides;
        private int currentSlideIndex;
        private Panel slideDisplayPanel;
        private System.Windows.Forms.Timer autoAdvanceTimer;
        private Panel controlPanel;
        private Button previousButton, nextButton, exitButton, playPauseButton;
        private Label slideCounter;
        private TrackBar progressBar;
        private bool isAutoPlay;
        private int autoAdvanceInterval = 5000; // 5 seconds
        private bool showControls = true;
        private System.Windows.Forms.Timer fadeTimer;
        private float fadeOpacity = 1.0f;
        private bool isFading = false;
        private bool loopPresentation = false;

        public SlideshowForm(List<Slide> slides, int startIndex)
        {
            this.slides = slides;
            this.currentSlideIndex = startIndex;
            InitializeComponent();
            SetupSlideshow();
            LoadCurrentSlide();
        }

        public void SetAutoAdvance(int intervalMs)
        {
            autoAdvanceInterval = intervalMs;
            autoAdvanceTimer.Interval = intervalMs;
            isAutoPlay = true;
            autoAdvanceTimer.Start();
        }

        public void SetLoopPresentation(bool loop)
        {
            loopPresentation = loop;
        }

        public void SetShowControls(bool show)
        {
            showControls = show;
            controlPanel.Visible = show;
        }

        private void InitializeComponent()
        {
            this.slideDisplayPanel = new Panel();
            this.controlPanel = new Panel();
            this.previousButton = new Button();
            this.nextButton = new Button();
            this.exitButton = new Button();
            this.playPauseButton = new Button();
            this.slideCounter = new Label();
            this.progressBar = new TrackBar();
            this.autoAdvanceTimer = new System.Windows.Forms.Timer();
            this.fadeTimer = new System.Windows.Forms.Timer();
            
            this.SuspendLayout();
            
            // slideDisplayPanel
            this.slideDisplayPanel.BackColor = Color.White;
            this.slideDisplayPanel.Dock = DockStyle.Fill;
            this.slideDisplayPanel.Location = new Point(0, 0);
            this.slideDisplayPanel.Name = "slideDisplayPanel";
            this.slideDisplayPanel.Size = new Size(800, 600);
            this.slideDisplayPanel.TabIndex = 0;
            this.slideDisplayPanel.MouseMove += SlideDisplayPanel_MouseMove;
            this.slideDisplayPanel.Click += SlideDisplayPanel_Click;
            this.slideDisplayPanel.Paint += SlideDisplayPanel_Paint;
            
            // controlPanel
            this.controlPanel.BackColor = Color.FromArgb(200, 0, 0, 0);
            this.controlPanel.Height = 70;
            this.controlPanel.Dock = DockStyle.Bottom;
            this.controlPanel.Visible = false;
            
            // previousButton
            this.previousButton.Text = "? Previous";
            this.previousButton.Size = new Size(100, 30);
            this.previousButton.Location = new Point(10, 20);
            this.previousButton.BackColor = Color.FromArgb(100, 255, 255, 255);
            this.previousButton.FlatStyle = FlatStyle.Flat;
            this.previousButton.ForeColor = Color.White;
            this.previousButton.Click += PreviousButton_Click;
            
            // playPauseButton
            this.playPauseButton.Text = "? Pause";
            this.playPauseButton.Size = new Size(80, 30);
            this.playPauseButton.Location = new Point(120, 20);
            this.playPauseButton.BackColor = Color.FromArgb(100, 100, 255, 100);
            this.playPauseButton.FlatStyle = FlatStyle.Flat;
            this.playPauseButton.ForeColor = Color.White;
            this.playPauseButton.Click += PlayPauseButton_Click;
            
            // nextButton
            this.nextButton.Text = "Next ?";
            this.nextButton.Size = new Size(100, 30);
            this.nextButton.Location = new Point(210, 20);
            this.nextButton.BackColor = Color.FromArgb(100, 255, 255, 255);
            this.nextButton.FlatStyle = FlatStyle.Flat;
            this.nextButton.ForeColor = Color.White;
            this.nextButton.Click += NextButton_Click;
            
            // exitButton
            this.exitButton.Text = "Exit";
            this.exitButton.Size = new Size(80, 30);
            this.exitButton.Location = new Point(320, 20);
            this.exitButton.BackColor = Color.FromArgb(100, 255, 100, 100);
            this.exitButton.FlatStyle = FlatStyle.Flat;
            this.exitButton.ForeColor = Color.White;
            this.exitButton.Click += ExitButton_Click;
            
            // slideCounter
            this.slideCounter.ForeColor = Color.White;
            this.slideCounter.Font = new Font("Arial", 12, FontStyle.Bold);
            this.slideCounter.Size = new Size(150, 30);
            this.slideCounter.Location = new Point(410, 20);
            this.slideCounter.TextAlign = ContentAlignment.MiddleLeft;
            
            // progressBar
            this.progressBar.Orientation = Orientation.Horizontal;
            this.progressBar.Size = new Size(200, 30);
            this.progressBar.Location = new Point(570, 20);
            this.progressBar.Minimum = 0;
            this.progressBar.Maximum = Math.Max(0, slides.Count - 1);
            this.progressBar.Value = currentSlideIndex;
            this.progressBar.TickStyle = TickStyle.None;
            this.progressBar.ValueChanged += ProgressBar_ValueChanged;
            
            // Add controls to controlPanel
            this.controlPanel.Controls.Add(this.previousButton);
            this.controlPanel.Controls.Add(this.playPauseButton);
            this.controlPanel.Controls.Add(this.nextButton);
            this.controlPanel.Controls.Add(this.exitButton);
            this.controlPanel.Controls.Add(this.slideCounter);
            this.controlPanel.Controls.Add(this.progressBar);
            
            // autoAdvanceTimer
            this.autoAdvanceTimer.Interval = autoAdvanceInterval;
            this.autoAdvanceTimer.Tick += AutoAdvanceTimer_Tick;
            
            // fadeTimer
            this.fadeTimer.Interval = 50;
            this.fadeTimer.Tick += FadeTimer_Tick;
            
            // SlideshowForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Black;
            this.ClientSize = new Size(800, 600);
            this.Controls.Add(this.slideDisplayPanel);
            this.Controls.Add(this.controlPanel);
            this.FormBorderStyle = FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "SlideshowForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Slideshow";
            this.WindowState = FormWindowState.Maximized;
            this.KeyDown += new KeyEventHandler(this.SlideshowForm_KeyDown);
            this.MouseMove += SlideshowForm_MouseMove;
            
            this.ResumeLayout(false);
        }

        private void SetupSlideshow()
        {
            this.TopMost = true;
            this.Cursor = Cursors.Cross;
            UpdateSlideCounter();
            progressBar.Maximum = Math.Max(0, slides.Count - 1);
            
            // Update play/pause button based on auto-play state
            UpdatePlayPauseButton();
            
            // Hide mouse cursor after 3 seconds of inactivity
            var hideTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            hideTimer.Tick += (s, e) => { 
                this.Cursor = Cursors.Cross; 
                hideTimer.Stop(); 
            };
            hideTimer.Start();
        }

        private void UpdatePlayPauseButton()
        {
            if (isAutoPlay && autoAdvanceTimer.Enabled)
            {
                playPauseButton.Text = "? Pause";
            }
            else
            {
                playPauseButton.Text = "? Play";
            }
        }

        private void LoadCurrentSlide()
        {
            if (isFading) return;
            
            // Start fade transition
            StartFadeTransition();
        }

        private void StartFadeTransition()
        {
            LoadSlideContent(); // For now, load directly without fade effect
            // TODO: Implement smooth fade transition
        }

        private void FadeTimer_Tick(object sender, EventArgs e)
        {
            // Simplified fade implementation
            fadeTimer.Stop();
            isFading = false;
        }

        private void LoadSlideContent()
        {
            slideDisplayPanel.Controls.Clear();
            
            if (currentSlideIndex >= 0 && currentSlideIndex < slides.Count)
            {
                var slide = slides[currentSlideIndex];
                
                // Calculate scaling for fullscreen display
                var scaleX = (float)slideDisplayPanel.Width / 946; // Original slide width
                var scaleY = (float)slideDisplayPanel.Height / 548; // Original slide height
                var scale = Math.Min(scaleX, scaleY); // Maintain aspect ratio
                
                // Center the content
                var offsetX = (slideDisplayPanel.Width - (946 * scale)) / 2;
                var offsetY = (slideDisplayPanel.Height - (548 * scale)) / 2;
                
                foreach (var element in slide.Elements)
                {
                    Control clonedControl = CloneControl(element);
                    
                    // Scale and position the control
                    clonedControl.Location = new Point(
                        (int)(element.Location.X * scale + offsetX),
                        (int)(element.Location.Y * scale + offsetY)
                    );
                    clonedControl.Size = new Size(
                        (int)(element.Size.Width * scale),
                        (int)(element.Size.Height * scale)
                    );
                    
                    // Scale font for text controls
                    if (clonedControl is SlideLabel slideLabel && element is TextBox originalTextForLabel)
                    {
                        var scaledFontSize = Math.Max(8, originalTextForLabel.Font.Size * scale);
                        slideLabel.Font = new Font(originalTextForLabel.Font.FontFamily, scaledFontSize, originalTextForLabel.Font.Style);
                    }
                    else if (clonedControl is Label label && element is Label originalLabel)
                    {
                        var scaledFontSize = Math.Max(8, originalLabel.Font.Size * scale);
                        label.Font = new Font(originalLabel.Font.FontFamily, scaledFontSize, originalLabel.Font.Style);
                    }
                    
                    slideDisplayPanel.Controls.Add(clonedControl);
                }
            }
            
            UpdateSlideCounter();
            if (progressBar.Maximum > 0)
                progressBar.Value = Math.Min(currentSlideIndex, progressBar.Maximum);
        }

        private Control CloneControl(Control original)
        {
            if (original is TextBox textBox)
            {
                // For slideshow, convert TextBox to SlideLabel for better transparency support
                return new SlideLabel
                {
                    Text = textBox.Text,
                    Font = textBox.Font,
                    ForeColor = textBox.ForeColor,
                    TextAlign = GetContentAlignment(textBox.TextAlign)
                };
            }
            else if (original is PictureBox pictureBox)
            {
                return new PictureBox
                {
                    Image = pictureBox.Image,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = slideDisplayPanel.BackColor // Match slide background
                };
            }
            else if (original is Label label)
            {
                return new SlideLabel
                {
                    Text = label.Text,
                    Font = label.Font,
                    ForeColor = label.ForeColor,
                    TextAlign = label.TextAlign
                };
            }
            
            // Generic control cloning - use simple approach
            return new SlideLabel 
            { 
                Text = original.Text,
                Font = original.Font,
                ForeColor = original.ForeColor
            };
        }

        private ContentAlignment GetContentAlignment(HorizontalAlignment textAlign)
        {
            return textAlign switch
            {
                HorizontalAlignment.Left => ContentAlignment.MiddleLeft,
                HorizontalAlignment.Center => ContentAlignment.MiddleCenter,
                HorizontalAlignment.Right => ContentAlignment.MiddleRight,
                _ => ContentAlignment.MiddleLeft
            };
        }

        private void UpdateSlideCounter()
        {
            slideCounter.Text = $"Slide {currentSlideIndex + 1} of {slides.Count}";
        }

        // Event Handlers
        private void SlideshowForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Right:
                case Keys.Down:
                case Keys.PageDown:
                case Keys.Space:
                case Keys.Enter:
                    NextSlide();
                    break;
                case Keys.Left:
                case Keys.Up:
                case Keys.PageUp:
                case Keys.Back:
                    PreviousSlide();
                    break;
                case Keys.Home:
                    GoToSlide(0);
                    break;
                case Keys.End:
                    GoToSlide(slides.Count - 1);
                    break;
                case Keys.Escape:
                    this.Close();
                    break;
                case Keys.F5:
                    ToggleAutoPlay();
                    break;
                case Keys.C:
                    ToggleControls();
                    break;
                case Keys.B:
                    // Black screen
                    slideDisplayPanel.BackColor = slideDisplayPanel.BackColor == Color.Black ? Color.White : Color.Black;
                    LoadCurrentSlide(); // Refresh to update background
                    break;
                case Keys.W:
                    // White screen
                    slideDisplayPanel.BackColor = slideDisplayPanel.BackColor == Color.White ? Color.Black : Color.White;
                    LoadCurrentSlide(); // Refresh to update background
                    break;
                // Number keys for direct slide navigation
                case Keys.D1: case Keys.NumPad1: GoToSlide(0); break;
                case Keys.D2: case Keys.NumPad2: GoToSlide(1); break;
                case Keys.D3: case Keys.NumPad3: GoToSlide(2); break;
                case Keys.D4: case Keys.NumPad4: GoToSlide(3); break;
                case Keys.D5: case Keys.NumPad5: GoToSlide(4); break;
                case Keys.D6: case Keys.NumPad6: GoToSlide(5); break;
                case Keys.D7: case Keys.NumPad7: GoToSlide(6); break;
                case Keys.D8: case Keys.NumPad8: GoToSlide(7); break;
                case Keys.D9: case Keys.NumPad9: GoToSlide(8); break;
            }
        }

        private void SlideshowForm_MouseMove(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Default;
            if (e.Y > this.Height - 100)
            {
                ShowControls();
            }
        }

        private void SlideDisplayPanel_MouseMove(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void SlideDisplayPanel_Click(object sender, EventArgs e)
        {
            NextSlide();
        }

        private void SlideDisplayPanel_Paint(object sender, PaintEventArgs e)
        {
            // Draw slide number in corner if no content
            if (currentSlideIndex >= 0 && currentSlideIndex < slides.Count)
            {
                var slide = slides[currentSlideIndex];
                if (slide.Elements.Count == 0)
                {
                    using (var font = new Font("Arial", 48, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.LightGray))
                    {
                        var text = $"Slide {currentSlideIndex + 1}";
                        var size = e.Graphics.MeasureString(text, font);
                        var x = (slideDisplayPanel.Width - size.Width) / 2;
                        var y = (slideDisplayPanel.Height - size.Height) / 2;
                        e.Graphics.DrawString(text, font, brush, x, y);
                    }
                }
            }
        }

        private void PreviousButton_Click(object sender, EventArgs e)
        {
            PreviousSlide();
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            NextSlide();
        }

        private void PlayPauseButton_Click(object sender, EventArgs e)
        {
            ToggleAutoPlay();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ProgressBar_ValueChanged(object sender, EventArgs e)
        {
            if (progressBar.Value != currentSlideIndex && progressBar.Value >= 0 && progressBar.Value < slides.Count)
            {
                GoToSlide(progressBar.Value);
            }
        }

        private void AutoAdvanceTimer_Tick(object sender, EventArgs e)
        {
            NextSlide();
        }

        // Navigation Methods
        private void NextSlide()
        {
            if (currentSlideIndex < slides.Count - 1)
            {
                currentSlideIndex++;
                LoadCurrentSlide();
            }
            else
            {
                // End of presentation
                if (loopPresentation)
                {
                    GoToSlide(0);
                }
                else
                {
                    autoAdvanceTimer.Stop();
                    var result = MessageBox.Show("End of presentation. Would you like to restart from the beginning?", 
                        "Slideshow Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        GoToSlide(0);
                        if (isAutoPlay) autoAdvanceTimer.Start();
                    }
                    else
                    {
                        this.Close();
                    }
                }
            }
        }

        private void PreviousSlide()
        {
            if (currentSlideIndex > 0)
            {
                currentSlideIndex--;
                LoadCurrentSlide();
            }
        }

        private void GoToSlide(int slideIndex)
        {
            if (slideIndex >= 0 && slideIndex < slides.Count)
            {
                currentSlideIndex = slideIndex;
                LoadCurrentSlide();
            }
        }

        private void ToggleAutoPlay()
        {
            isAutoPlay = !isAutoPlay;
            if (isAutoPlay)
            {
                autoAdvanceTimer.Start();
            }
            else
            {
                autoAdvanceTimer.Stop();
            }
            UpdatePlayPauseButton();
        }

        private void ToggleControls()
        {
            showControls = !showControls;
            controlPanel.Visible = showControls;
        }

        private void ShowControls()
        {
            if (showControls)
            {
                controlPanel.Visible = true;
                var hideControlsTimer = new System.Windows.Forms.Timer { Interval = 3000 };
                hideControlsTimer.Tick += (s, e) => 
                { 
                    controlPanel.Visible = false; 
                    hideControlsTimer.Stop(); 
                };
                hideControlsTimer.Start();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            autoAdvanceTimer?.Stop();
            fadeTimer?.Stop();
            base.OnFormClosed(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (isFading)
            {
                using (var brush = new SolidBrush(Color.FromArgb((int)(255 * (1 - fadeOpacity)), Color.Black)))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            }
            base.OnPaint(e);
        }
    }
}