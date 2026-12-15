namespace Trio;

partial class MainForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            reveal.Dispose();
            chime.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(16, 20, 36);
        ClientSize = new Size(1000, 764);
        DoubleBuffered = true;
        MinimumSize = new Size(760, 620);
        Name = "MainForm";
        ResizeRedraw = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TRIO";
        ResumeLayout(false);
    }
}
