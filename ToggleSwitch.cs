using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class ToggleSwitch : CheckBox
{

    private readonly Timer _animationTimer;
    private float _animationProgress; 
    private const float AnimationSpeed = 0.15f; 
    private const int TargetFps = 60; 

    public ToggleSwitch()
    {
        this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        this.AutoSize = false;

        this.Size = new Size(36, 28);


        _animationTimer = new Timer
        {
            Interval = 1000 / TargetFps 
        };
        _animationTimer.Tick += AnimationTimer_Tick;
        _animationProgress = this.Checked ? 1.0f : 0.0f;
    }


    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaintBackground(pevent);
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        // ios colors 
        Color trackColorOn = Color.FromArgb(52, 199, 89);   
        Color trackColorOff = Color.FromArgb(233, 233, 235); 
        Color thumbColor = Color.White;

        int padding = 2; 
        int thumbSize = this.Height - (padding * 2);

        Color currentTrackColor = BlendColors(trackColorOff, trackColorOn, _animationProgress);
        int thumbStartX = padding;
        int thumbEndX = this.Width - thumbSize - padding;
        float currentThumbX = thumbStartX + (thumbEndX - thumbStartX) * _animationProgress;

        Rectangle trackRect = new Rectangle(0, 0, this.Width, this.Height);
        using (GraphicsPath trackPath = GetRoundedRectangle(trackRect, this.Height))
        using (SolidBrush trackBrush = new SolidBrush(currentTrackColor))
        {
            g.FillPath(trackBrush, trackPath);
        }
        RectangleF thumbRect = new RectangleF(currentThumbX, padding, thumbSize, thumbSize);
        RectangleF shadowRect = thumbRect;
        shadowRect.Offset(0, 1); 
        using (GraphicsPath shadowPath = new GraphicsPath())
        {
            shadowPath.AddEllipse(shadowRect);
            using (PathGradientBrush pgb = new PathGradientBrush(shadowPath))
            {
                pgb.CenterColor = Color.FromArgb(50, Color.Black);
                pgb.SurroundColors = new Color[] { Color.FromArgb(0, Color.Black) };
                g.FillPath(pgb, shadowPath);
            }
        }
        using (SolidBrush thumbBrush = new SolidBrush(thumbColor))
        {
            g.FillEllipse(thumbBrush, thumbRect);
            g.DrawEllipse(new Pen(Color.FromArgb(20, 0, 0, 0)), thumbRect);
        }
    }
    protected override void OnCheckedChanged(EventArgs e)
    {
        base.OnCheckedChanged(e);
        _animationTimer.Start();
    }

    private void AnimationTimer_Tick(object sender, EventArgs e)
    {
        if (this.Checked)
        {
            _animationProgress += AnimationSpeed;
            if (_animationProgress >= 1.0f)
            {
                _animationProgress = 1.0f;
                _animationTimer.Stop();
            }
        }
        else
        {

            _animationProgress -= AnimationSpeed;
            if (_animationProgress <= 0.0f)
            {
                _animationProgress = 0.0f;
                _animationTimer.Stop(); 
            }
        }
        this.Invalidate();
    }

    private static Color BlendColors(Color color1, Color color2, float amount)
    {
        amount = Math.Max(0, Math.Min(1, amount)); 

        byte r = (byte)((color1.R * (1 - amount)) + (color2.R * amount));
        byte g = (byte)((color1.G * (1 - amount)) + (color2.G * amount));
        byte b = (byte)((color1.B * (1 - amount)) + (color2.B * amount));

        return Color.FromArgb(r, g, b);
    }

    private GraphicsPath GetRoundedRectangle(Rectangle rect, int diameter)
    {
        GraphicsPath path = new GraphicsPath();
        diameter = Math.Min(diameter, Math.Min(rect.Width, rect.Height));
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animationTimer?.Dispose();
        }
        base.Dispose(disposing);
    }
}