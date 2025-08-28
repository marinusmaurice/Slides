using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class SlideshowOptionsForm : Form
    {
        public bool AutoAdvance { get; private set; }
        public int AdvanceInterval { get; private set; } = 5000; // Default 5 seconds
        public bool LoopPresentation { get; private set; }
        public bool ShowControls { get; private set; } = true;

        private CheckBox autoAdvanceCheckBox;
        private NumericUpDown intervalNumericUpDown;
        private CheckBox loopCheckBox;
        private CheckBox showControlsCheckBox;
        private Button okButton;
        private Button cancelButton;
        private Label instructionsLabel;

        public SlideshowOptionsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.autoAdvanceCheckBox = new CheckBox();
            this.intervalNumericUpDown = new NumericUpDown();
            this.loopCheckBox = new CheckBox();
            this.showControlsCheckBox = new CheckBox();
            this.okButton = new Button();
            this.cancelButton = new Button();
            this.instructionsLabel = new Label();

            this.SuspendLayout();

            // Form properties
            this.Text = "Slideshow Options";
            this.Size = new Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Instructions label
            this.instructionsLabel.Text = "Configure your slideshow presentation settings:";
            this.instructionsLabel.Location = new Point(20, 20);
            this.instructionsLabel.Size = new Size(350, 20);
            this.instructionsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Auto advance checkbox
            this.autoAdvanceCheckBox.Text = "Auto-advance slides";
            this.autoAdvanceCheckBox.Location = new Point(30, 60);
            this.autoAdvanceCheckBox.Size = new Size(150, 24);
            this.autoAdvanceCheckBox.CheckedChanged += AutoAdvanceCheckBox_CheckedChanged;

            // Interval numeric up down
            var intervalLabel = new Label
            {
                Text = "Advance every:",
                Location = new Point(50, 90),
                Size = new Size(100, 20)
            };

            this.intervalNumericUpDown.Location = new Point(160, 88);
            this.intervalNumericUpDown.Size = new Size(60, 20);
            this.intervalNumericUpDown.Minimum = 1;
            this.intervalNumericUpDown.Maximum = 60;
            this.intervalNumericUpDown.Value = 5;
            this.intervalNumericUpDown.Enabled = false;

            var secondsLabel = new Label
            {
                Text = "seconds",
                Location = new Point(230, 90),
                Size = new Size(60, 20)
            };

            // Loop checkbox
            this.loopCheckBox.Text = "Loop presentation continuously";
            this.loopCheckBox.Location = new Point(30, 120);
            this.loopCheckBox.Size = new Size(200, 24);

            // Show controls checkbox
            this.showControlsCheckBox.Text = "Show navigation controls";
            this.showControlsCheckBox.Location = new Point(30, 150);
            this.showControlsCheckBox.Size = new Size(200, 24);
            this.showControlsCheckBox.Checked = true;

            // Keyboard shortcuts info
            var shortcutsLabel = new Label
            {
                Text = "Keyboard shortcuts during slideshow:\n" +
                       "• Arrow keys, Space, Enter: Next slide\n" +
                       "• Backspace, Up arrow: Previous slide\n" +
                       "• Home/End: First/Last slide\n" +
                       "• F5: Toggle auto-advance\n" +
                       "• C: Toggle controls\n" +
                       "• B/W: Black/White screen\n" +
                       "• Escape: Exit slideshow",
                Location = new Point(30, 180),
                Size = new Size(340, 120),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.DarkBlue
            };

            // OK button
            this.okButton.Text = "Start Slideshow";
            this.okButton.Location = new Point(200, 310);
            this.okButton.Size = new Size(120, 30);
            this.okButton.DialogResult = DialogResult.OK;
            this.okButton.BackColor = Color.FromArgb(0, 120, 215);
            this.okButton.ForeColor = Color.White;
            this.okButton.FlatStyle = FlatStyle.Flat;
            this.okButton.Click += OkButton_Click;

            // Cancel button
            this.cancelButton.Text = "Cancel";
            this.cancelButton.Location = new Point(330, 310);
            this.cancelButton.Size = new Size(80, 30);
            this.cancelButton.DialogResult = DialogResult.Cancel;
            this.cancelButton.FlatStyle = FlatStyle.Flat;

            // Add controls to form
            this.Controls.Add(this.instructionsLabel);
            this.Controls.Add(this.autoAdvanceCheckBox);
            this.Controls.Add(intervalLabel);
            this.Controls.Add(this.intervalNumericUpDown);
            this.Controls.Add(secondsLabel);
            this.Controls.Add(this.loopCheckBox);
            this.Controls.Add(this.showControlsCheckBox);
            this.Controls.Add(shortcutsLabel);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.cancelButton);

            this.AcceptButton = this.okButton;
            this.CancelButton = this.cancelButton;

            // Adjust form height to fit all controls
            this.Height = 380;

            this.ResumeLayout(false);
        }

        private void AutoAdvanceCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            intervalNumericUpDown.Enabled = autoAdvanceCheckBox.Checked;
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            AutoAdvance = autoAdvanceCheckBox.Checked;
            AdvanceInterval = (int)(intervalNumericUpDown.Value * 1000); // Convert to milliseconds
            LoopPresentation = loopCheckBox.Checked;
            ShowControls = showControlsCheckBox.Checked;
        }
    }
}