
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;

namespace AsteroidWatch.Graphics
{
    public class CircleRenderer : IDisposable
    {
        private readonly Shader shader;
        private readonly int vao;
        private readonly int vbo;
        private readonly int vertexCount;

        public CircleRenderer(
            string vertexPath,
            string fragmentPath,
            int segments = 100)
        {
            shader = new Shader(vertexPath, fragmentPath);

            float[] vertices = new float[(segments + 2) * 2];

            // Center point
            vertices[0] = 0f;
            vertices[1] = 0f;

            // Circle perimeter points
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)(i * 2.0 * Math.PI / segments);

                vertices[(i + 1) * 2] = MathF.Cos(angle);
                vertices[(i + 1) * 2 + 1] = MathF.Sin(angle);
            }

            vertexCount = segments + 2;

            vao = GL.GenVertexArray();
            vbo = GL.GenBuffer();

            GL.BindVertexArray(vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);

            GL.BufferData(
                BufferTarget.ArrayBuffer,
                vertices.Length * sizeof(float),
                vertices,
                BufferUsageHint.StaticDraw
            );

            GL.VertexAttribPointer(
                0,
                2,
                VertexAttribPointerType.Float,
                false,
                2 * sizeof(float),
                0
            );

            GL.EnableVertexAttribArray(0);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindVertexArray(0);
        }

        public void Draw(Vector2 center,float radius,Vector4 color,float aspectRatio)
        {
            shader.Use();

            int centerLocation =
                GL.GetUniformLocation(shader.Handle, "uCenter");

            int radiusLocation =
                GL.GetUniformLocation(shader.Handle, "uRadius");

            int colorLocation =
                GL.GetUniformLocation(shader.Handle, "uColor");

            GL.Uniform2(centerLocation, center);
            GL.Uniform1(radiusLocation, radius);
            int aspectLocation =
            GL.GetUniformLocation(shader.Handle, "uAspectRatio");

            GL.Uniform1(aspectLocation, aspectRatio);
            GL.Uniform4(colorLocation, color);

            GL.BindVertexArray(vao);

            GL.DrawArrays(
                PrimitiveType.TriangleFan,
                0,
                vertexCount
            );

            GL.BindVertexArray(0);
        }


        public void DrawOutline(Vector2 center, float radius, Vector4 color, float aspectRatio)
        {
            shader.Use();

            int centerLocation =
                GL.GetUniformLocation(shader.Handle, "uCenter");

            int radiusLocation =
                GL.GetUniformLocation(shader.Handle, "uRadius");

            int colorLocation =
                GL.GetUniformLocation(shader.Handle, "uColor");

            int aspectLocation =
                GL.GetUniformLocation(shader.Handle, "uAspectRatio");

            GL.Uniform2(centerLocation, center);
            GL.Uniform1(radiusLocation, radius);
            GL.Uniform1(aspectLocation, aspectRatio);
            GL.Uniform4(colorLocation, color);

            GL.BindVertexArray(vao);

            GL.DrawArrays(
                PrimitiveType.LineLoop,
                1,
                vertexCount - 1
            );

            GL.BindVertexArray(0);
        }


        public void Dispose()
        {
            GL.DeleteBuffer(vbo);
            GL.DeleteVertexArray(vao);
            shader.Dispose();
        }
    }
}
