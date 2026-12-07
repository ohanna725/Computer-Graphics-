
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

            glControl.Load += GLControl_Load;
            glControl.Paint += GLControl_Paint;
            glControl.Resize += GLControl_Resize;
        }

        private void GLControl_Load(object? sender, EventArgs e)
        {
            glControl.MakeCurrent();

            GL.ClearColor(0.02f, 0.02f, 0.08f, 1.0f);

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

            GL.Viewport(
                0,
                0,
                glControl.ClientSize.Width,
                glControl.ClientSize.Height
            );
        }

        private void GLControl_Paint(object? sender, PaintEventArgs e)
        {
            glControl.MakeCurrent();

            GL.Clear(ClearBufferMask.ColorBufferBit);

            float aspectRatio =
     (float)glControl.ClientSize.Width /
     glControl.ClientSize.Height;

            circleRenderer?.Draw(
                new Vector2(0f, 0f),
                0.3f,
                new Vector4(1f, 0.65f, 0.1f, 1f),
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (glControl.IsHandleCreated)
            {
                glControl.MakeCurrent();
                circleRenderer?.Dispose();
            }

            base.OnFormClosed(e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
