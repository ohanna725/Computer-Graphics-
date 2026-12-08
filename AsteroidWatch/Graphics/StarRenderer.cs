
using OpenTK.Graphics.OpenGL4;
using System;

namespace AsteroidWatch.Graphics
{
    public class StarRenderer : IDisposable
    {
        private readonly Shader shader;
        private readonly int vao;
        private readonly int vbo;
        private readonly int starCount;

        public StarRenderer(
            string vertexPath,
            string fragmentPath,
            int numberOfStars = 250)
        {
            shader = new Shader(vertexPath, fragmentPath);

            starCount = numberOfStars;

            float[] vertices = new float[starCount * 4];

            Random random = new Random(42);

            for (int i = 0; i < starCount; i++)
            {
                int index = i * 4;

                // Random position
                vertices[index] =
                    (float)(random.NextDouble() * 2.0 - 1.0);

                vertices[index + 1] =
                    (float)(random.NextDouble() * 2.0 - 1.0);

                // Random star size
                vertices[index + 2] =
                    1.5f + (float)random.NextDouble() * 2.0f;

                // Random brightness
                vertices[index + 3] =
                    0.45f + (float)random.NextDouble() * 0.55f;
            }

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

            int stride = 4 * sizeof(float);

            // Position attribute
            GL.VertexAttribPointer(
                0,
                2,
                VertexAttribPointerType.Float,
                false,
                stride,
                0
            );

            GL.EnableVertexAttribArray(0);

            // Size attribute
            GL.VertexAttribPointer(
                1,
                1,
                VertexAttribPointerType.Float,
                false,
                stride,
                2 * sizeof(float)
            );

            GL.EnableVertexAttribArray(1);

            // Brightness attribute
            GL.VertexAttribPointer(
                2,
                1,
                VertexAttribPointerType.Float,
                false,
                stride,
                3 * sizeof(float)
            );

            GL.EnableVertexAttribArray(2);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindVertexArray(0);
        }

        public void Draw()
        {
            shader.Use();

            GL.BindVertexArray(vao);

            GL.DrawArrays(
                PrimitiveType.Points,
                0,
                starCount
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
