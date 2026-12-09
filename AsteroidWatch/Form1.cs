
using OpenTK.GLControl;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using AsteroidWatch.Graphics;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AsteroidWatch
{
    public partial class Form1 : Form
    {
        private GLControl glControl;
        private CircleRenderer? circleRenderer;
        private StarRenderer? starRenderer;
        private AsteroidRenderer? asteroidRenderer;
        private NearEarthAsteroidRenderer? nearEarthAsteroidRenderer;

        // Tracking Dashboard Controls
        private Label asteroidNameLabel;
        private Label trackingStatusLabel;
        private Label positionLabel;
        private Label distanceLabel;
        private Label speedLabel;

        private System.Windows.Forms.Timer animationTimer;

        private float planet1Angle = 0f;
        private float planet2Angle = 1.5f;
        private float planet3Angle = 3f;

        private float animationSpeed = 1f;
        private bool isAnimationPaused = false;

        public Form1()
        {
            InitializeComponent();

            Text = "Asteroid Watch - OpenGL";
            Size = new Size(1200, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;

            glControl = new GLControl
            {
                API = ContextAPI.OpenGL,
                APIVersion = new Version(3, 3, 0, 0),
                Profile = ContextProfile.Core,
                Dock = DockStyle.Fill
            };

            Controls.Add(glControl);

            Panel trackingPanel = CreateTrackingPanel();
            Controls.Add(trackingPanel);
            trackingPanel.BringToFront();

            glControl.Load += GLControl_Load;
            glControl.Paint += GLControl_Paint;
            glControl.Resize += GLControl_Resize;

            animationTimer = new System.Windows.Forms.Timer
            {
                Interval = 16
            };

            animationTimer.Tick += AnimationTimer_Tick;
        }

        private Panel CreateTrackingPanel()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 280,
                BackColor = Color.FromArgb(16, 23, 43),
                Padding = new Padding(20)
            };

            Label headerLabel = new Label
            {
                Text = "ASTEROID TRACKING",
                Location = new Point(20, 30),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold)
            };

            asteroidNameLabel = new Label
            {
                Text = "NEA-2026",
                Location = new Point(20, 100),
                AutoSize = true,
                ForeColor = Color.FromArgb(255, 165, 60),
                Font = new Font("Segoe UI", 16, FontStyle.Bold)
            };

            trackingStatusLabel = new Label
            {
                Text = "● ACTIVE",
                Location = new Point(20, 145),
                AutoSize = true,
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label positionHeader = new Label
            {
                Text = "POSITION",
                Location = new Point(20, 210),
                AutoSize = true,
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            positionLabel = new Label
            {
                Text = "X: 0.000   Y: 0.000",
                Location = new Point(20, 240),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };

            Label distanceHeader = new Label
            {
                Text = "DISTANCE FROM SUN",
                Location = new Point(20, 300),
                AutoSize = true,
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            distanceLabel = new Label
            {
                Text = "0.320 units",
                Location = new Point(20, 330),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11)
            };

            Label speedHeader = new Label
            {
                Text = "ORBITAL SPEED",
                Location = new Point(20, 390),
                AutoSize = true,
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            speedLabel = new Label
            {
                Text = "1.0x",
                Location = new Point(20, 420),
                AutoSize = true,
                ForeColor = Color.FromArgb(100, 190, 255),
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            panel.Controls.AddRange(new Control[]
            {
                 headerLabel,
                 asteroidNameLabel,
                 trackingStatusLabel,
                 positionHeader,
                 positionLabel,
                 distanceHeader,
                 distanceLabel,
                 speedHeader,
                 speedLabel
            });

            return panel;
        }

        private void GLControl_Load(object? sender, EventArgs e)
        {
            glControl.MakeCurrent();

            GL.ClearColor(0.02f, 0.02f, 0.08f, 1.0f);

            GL.Enable(EnableCap.ProgramPointSize);

            string vertexPath = Path.Combine(
                AppContext.BaseDirectory,
                "Shaders",
                "circle.vert"
            );

            string fragmentPath = Path.Combine(
                AppContext.BaseDirectory,
                "Shaders",
                "circle.frag"
            );

            circleRenderer = new CircleRenderer(
                vertexPath,
                fragmentPath
            );

            string starVertexPath = Path.Combine(
                AppContext.BaseDirectory,
                "Shaders",
                "star.vert"
            );

            string starFragmentPath = Path.Combine(
                AppContext.BaseDirectory,
                "Shaders",
                "star.frag"
            );

            starRenderer = new StarRenderer(
                starVertexPath,
                starFragmentPath,
                300
            );

            string asteroidVertexPath = Path.Combine(
              AppContext.BaseDirectory,
              "Shaders",
              "asteroid.vert"
);

            string asteroidFragmentPath = Path.Combine(
                AppContext.BaseDirectory,
                "Shaders",
                "asteroid.frag"
            );

            asteroidRenderer = new AsteroidRenderer(
                asteroidVertexPath,
                asteroidFragmentPath,
                150
            );

            nearEarthAsteroidRenderer = new NearEarthAsteroidRenderer(
              vertexPath,
              fragmentPath,
              0.32f,
              0.018f
            );

            GL.Viewport(
                0,
                0,
                glControl.ClientSize.Width,
                glControl.ClientSize.Height
            );

            animationTimer.Start();
        }

        private void GLControl_Paint(object? sender, PaintEventArgs e)
        {
            glControl.MakeCurrent();

            GL.Clear(ClearBufferMask.ColorBufferBit);

            GL.Enable(EnableCap.ProgramPointSize);

            // Draw stars in the background
            starRenderer?.Draw();

            if (circleRenderer == null)
            {
                glControl.SwapBuffers();
                return;
            }

            float aspectRatio = glControl.ClientSize.Height > 0
                ? (float)glControl.ClientSize.Width / glControl.ClientSize.Height
                : 1f;

            // Draw asteroid belt
            asteroidRenderer?.Draw(aspectRatio);

            // Draw Near-Earth Asteroid orbit
            circleRenderer.DrawOutline(
                new Vector2(0f, 0f),
                0.32f,
                new Vector4(1f, 0.35f, 0.08f, 0.5f),
                aspectRatio
            );

            // Draw Near-Earth Asteroid
            nearEarthAsteroidRenderer?.Draw(aspectRatio);

            // Orbit paths
            circleRenderer.DrawOutline(
                new Vector2(0f, 0f),
                0.25f,
                new Vector4(0.4f, 0.4f, 0.5f, 1f),
                aspectRatio
            );

            circleRenderer.DrawOutline(
                new Vector2(0f, 0f),
                0.45f,
                new Vector4(0.4f, 0.4f, 0.5f, 1f),
                aspectRatio
            );

            circleRenderer.DrawOutline(
                new Vector2(0f, 0f),
                0.68f,
                new Vector4(0.4f, 0.4f, 0.5f, 1f),
                aspectRatio
            );

            // Sun
            circleRenderer.Draw(
                new Vector2(0f, 0f),
                0.09f,
                new Vector4(1f, 0.65f, 0.1f, 1f),
                aspectRatio
            );

            // Calculate planet positions using trigonometry
            float planet1X = 0.25f * MathF.Cos(planet1Angle);
            float planet1Y = 0.25f * MathF.Sin(planet1Angle);

            float planet2X = 0.45f * MathF.Cos(planet2Angle);
            float planet2Y = 0.45f * MathF.Sin(planet2Angle);

            float planet3X = 0.68f * MathF.Cos(planet3Angle);
            float planet3Y = 0.68f * MathF.Sin(planet3Angle);

            // Planet 1
            circleRenderer.Draw(
                new Vector2(planet1X, planet1Y),
                0.025f,
                new Vector4(0.5f, 0.8f, 1f, 1f),
                aspectRatio
            );

            // Planet 2
            circleRenderer.Draw(
                new Vector2(planet2X, planet2Y),
                0.04f,
                new Vector4(0.2f, 0.8f, 0.4f, 1f),
                aspectRatio
            );

            // Planet 3
            circleRenderer.Draw(
                new Vector2(planet3X, planet3Y),
                0.05f,
                new Vector4(0.9f, 0.3f, 0.3f, 1f),
                aspectRatio
            );

            glControl.SwapBuffers();
        }

        private void GLControl_Resize(object? sender, EventArgs e)
        {
            if (!glControl.IsHandleCreated)
                return;

            glControl.MakeCurrent();

            GL.Viewport(
                0,
                0,
                glControl.ClientSize.Width,
                glControl.ClientSize.Height
            );

            glControl.Invalidate();
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            if (isAnimationPaused)
                return;

            glControl.MakeCurrent();

            asteroidRenderer?.Update(0.003f * animationSpeed);
            nearEarthAsteroidRenderer?.Update(0.018f * animationSpeed);

            if (nearEarthAsteroidRenderer != null)
            {
                Vector2 position = nearEarthAsteroidRenderer.Position;

                positionLabel.Text =
                    $"X: {position.X:F3}   Y: {position.Y:F3}";

                float distance = position.Length;

                distanceLabel.Text = $"{distance:F3} units";

                speedLabel.Text = $"{animationSpeed:F1}x";

                trackingStatusLabel.Text = "● ACTIVE";
            }

            // Update planet angles
            planet1Angle += 0.025f * animationSpeed;
            planet2Angle += 0.015f * animationSpeed;
            planet3Angle += 0.01f * animationSpeed;

            // Keep angles within 0 to 2 PI
            if (planet1Angle >= MathF.Tau)
                planet1Angle %= MathF.Tau;

            if (planet2Angle >= MathF.Tau)
                planet2Angle %= MathF.Tau;

            if (planet3Angle >= MathF.Tau)
                planet3Angle %= MathF.Tau;

            // Request a new frame
            glControl.Invalidate();
        }

        protected override bool ProcessCmdKey(
            ref Message msg,
            Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;

            switch (key)
            {
                case Keys.Space:
                    isAnimationPaused = !isAnimationPaused;
                    break;

                case Keys.Add:
                case Keys.Oemplus:
                    animationSpeed += 2.0f;
                    break;

                case Keys.Subtract:
                case Keys.OemMinus:
                    animationSpeed = Math.Max(
                        0.5f,
                        animationSpeed - 2.0f
                    );
                    break;

                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }

            string status = isAnimationPaused
                ? "Paused"
                : "Running";

            trackingStatusLabel.Text = isAnimationPaused
                ? "● PAUSED"
                : "● ACTIVE";

            trackingStatusLabel.ForeColor = isAnimationPaused
                ? Color.Orange
                : Color.LightGreen;

            Text = $"Asteroid Watch | {status} | Speed: {animationSpeed:F1}x";

            return true;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            animationTimer.Stop();
            animationTimer.Dispose();

            if (glControl.IsHandleCreated)
            {
                glControl.MakeCurrent();

                circleRenderer?.Dispose();
                starRenderer?.Dispose();
                asteroidRenderer?.Dispose();
            }

            base.OnFormClosed(e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}