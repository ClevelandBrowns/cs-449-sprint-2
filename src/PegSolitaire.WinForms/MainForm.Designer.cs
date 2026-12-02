namespace PegSolitaire.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    private Label titleLabel = null!;
    private GroupBox boardTypeGroup = null!;
    private RadioButton englishRadio = null!;
    private RadioButton hexagonRadio = null!;
    private RadioButton diamondRadio = null!;
    private GroupBox gameModeGroup = null!;
    private RadioButton manualRadio = null!;
    private RadioButton automatedRadio = null!;
    private CheckBox recordCheckBox = null!;
    private Label helpLabel = null!;
    private Label sizeLabel = null!;
    private NumericUpDown sizeUpDown = null!;
    private Button replayButton = null!;
    private Button newGameButton = null!;
    private Button autoplayButton = null!;
    private Button randomizeButton = null!;
    private BoardPanel boardPanel = null!;
    private Label statusLabel = null!;
    private System.Windows.Forms.Timer autoplayTimer = null!;
    private System.Windows.Forms.Timer replayTimer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        titleLabel = new Label();
        boardTypeGroup = new GroupBox();
        englishRadio = new RadioButton();
        hexagonRadio = new RadioButton();
        diamondRadio = new RadioButton();
        gameModeGroup = new GroupBox();
        manualRadio = new RadioButton();
        automatedRadio = new RadioButton();
        recordCheckBox = new CheckBox();
        helpLabel = new Label();
        sizeLabel = new Label();
        sizeUpDown = new NumericUpDown();
        replayButton = new Button();
        newGameButton = new Button();
        autoplayButton = new Button();
        randomizeButton = new Button();
        boardPanel = new BoardPanel();
        statusLabel = new Label();
        autoplayTimer = new System.Windows.Forms.Timer(components);
        replayTimer = new System.Windows.Forms.Timer(components);
        boardTypeGroup.SuspendLayout();
        gameModeGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)sizeUpDown).BeginInit();
        SuspendLayout();

        // titleLabel
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        titleLabel.Location = new Point(12, 12);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Peg Solitaire";

        // boardTypeGroup
        boardTypeGroup.Controls.Add(englishRadio);
        boardTypeGroup.Controls.Add(hexagonRadio);
        boardTypeGroup.Controls.Add(diamondRadio);
        boardTypeGroup.Location = new Point(12, 50);
        boardTypeGroup.Name = "boardTypeGroup";
        boardTypeGroup.Size = new Size(140, 110);
        boardTypeGroup.Text = "Board Type";

        englishRadio.AutoSize = true;
        englishRadio.Checked = true;
        englishRadio.Location = new Point(12, 24);
        englishRadio.Name = "englishRadio";
        englishRadio.TabStop = true;
        englishRadio.Text = "English";

        hexagonRadio.AutoSize = true;
        hexagonRadio.Location = new Point(12, 50);
        hexagonRadio.Name = "hexagonRadio";
        hexagonRadio.Text = "Hexagon";

        diamondRadio.AutoSize = true;
        diamondRadio.Location = new Point(12, 76);
        diamondRadio.Name = "diamondRadio";
        diamondRadio.Text = "Diamond";

        // gameModeGroup
        gameModeGroup.Controls.Add(manualRadio);
        gameModeGroup.Controls.Add(automatedRadio);
        gameModeGroup.Location = new Point(12, 170);
        gameModeGroup.Name = "gameModeGroup";
        gameModeGroup.Size = new Size(140, 85);
        gameModeGroup.Text = "Game Mode";

        manualRadio.AutoSize = true;
        manualRadio.Checked = true;
        manualRadio.Location = new Point(12, 24);
        manualRadio.Name = "manualRadio";
        manualRadio.TabStop = true;
        manualRadio.Text = "Manual";

        automatedRadio.AutoSize = true;
        automatedRadio.Location = new Point(12, 50);
        automatedRadio.Name = "automatedRadio";
        automatedRadio.Text = "Automated";

        // helpLabel
        helpLabel.Location = new Point(12, 270);
        helpLabel.Name = "helpLabel";
        helpLabel.Size = new Size(145, 150);
        helpLabel.Text =
            "Manual: click a peg, then a green hole to jump.\n\n" +
            "Autoplay: the computer plays the current game (click again to pause).\n\n" +
            "Randomize: moves the remaining pegs to random holes.";

        // recordCheckBox
        recordCheckBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        recordCheckBox.AutoSize = true;
        recordCheckBox.Location = new Point(12, 470);
        recordCheckBox.Name = "recordCheckBox";
        recordCheckBox.Text = "Record game";
        recordCheckBox.CheckedChanged += RecordCheckBox_CheckedChanged;

        // sizeLabel
        sizeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        sizeLabel.AutoSize = true;
        sizeLabel.Location = new Point(608, 16);
        sizeLabel.Name = "sizeLabel";
        sizeLabel.Text = "Board size";

        // sizeUpDown
        sizeUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        sizeUpDown.Increment = 2;
        sizeUpDown.Location = new Point(684, 13);
        sizeUpDown.Name = "sizeUpDown";
        sizeUpDown.Size = new Size(56, 23);

        // replayButton
        replayButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        replayButton.Location = new Point(625, 60);
        replayButton.Name = "replayButton";
        replayButton.Size = new Size(115, 30);
        replayButton.Text = "Replay";
        replayButton.UseVisualStyleBackColor = true;
        replayButton.Click += ReplayButton_Click;

        // newGameButton
        newGameButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        newGameButton.Location = new Point(625, 100);
        newGameButton.Name = "newGameButton";
        newGameButton.Size = new Size(115, 30);
        newGameButton.Text = "New Game";
        newGameButton.UseVisualStyleBackColor = true;
        newGameButton.Click += NewGameButton_Click;

        // autoplayButton
        autoplayButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        autoplayButton.BackColor = Color.FromArgb(146, 208, 80);
        autoplayButton.Location = new Point(625, 420);
        autoplayButton.Name = "autoplayButton";
        autoplayButton.Size = new Size(115, 30);
        autoplayButton.Text = "Autoplay";
        autoplayButton.UseVisualStyleBackColor = false;
        autoplayButton.Click += AutoplayButton_Click;

        // randomizeButton
        randomizeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        randomizeButton.BackColor = Color.FromArgb(146, 208, 80);
        randomizeButton.Location = new Point(625, 460);
        randomizeButton.Name = "randomizeButton";
        randomizeButton.Size = new Size(115, 30);
        randomizeButton.Text = "Randomize";
        randomizeButton.UseVisualStyleBackColor = false;
        randomizeButton.Click += RandomizeButton_Click;

        // boardPanel
        boardPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        boardPanel.BorderStyle = BorderStyle.FixedSingle;
        boardPanel.Location = new Point(165, 50);
        boardPanel.Name = "boardPanel";
        boardPanel.Size = new Size(445, 440);

        // statusLabel
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        statusLabel.AutoEllipsis = true;
        statusLabel.Location = new Point(12, 500);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(728, 20);
        statusLabel.Text = "";

        // autoplayTimer: one computer move per tick
        autoplayTimer.Interval = 400;
        autoplayTimer.Tick += AutoplayTimer_Tick;

        // replayTimer: one recorded step per tick
        replayTimer.Interval = 600;
        replayTimer.Tick += ReplayTimer_Tick;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(755, 530);
        Controls.Add(titleLabel);
        Controls.Add(boardTypeGroup);
        Controls.Add(gameModeGroup);
        Controls.Add(helpLabel);
        Controls.Add(recordCheckBox);
        Controls.Add(sizeLabel);
        Controls.Add(sizeUpDown);
        Controls.Add(replayButton);
        Controls.Add(newGameButton);
        Controls.Add(autoplayButton);
        Controls.Add(randomizeButton);
        Controls.Add(boardPanel);
        Controls.Add(statusLabel);
        MinimumSize = new Size(700, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Peg Solitaire";

        boardTypeGroup.ResumeLayout(false);
        boardTypeGroup.PerformLayout();
        gameModeGroup.ResumeLayout(false);
        gameModeGroup.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)sizeUpDown).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
