
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;

namespace AsteroidWatch.Graphics
{
    public class AsteroidRenderer : IDisposable
    {
        private readonly Shader shader;
        private readonly int vao;
        private readonly int vbo;
        private readonly int asteroidCount;

        private readonly float[] asteroids;

        public AsteroidRenderer(
            string vertexPath,
            string fragmentPath,
            int numberOfAsteroids = 150)
        {
            shader = new Shader(vertexPath, fragmentPath);

            asteroidCount = numberOfAsteroids;

            asteroids = new float[asteroidCount * 6];

            Random random = new Random(123);

            for (int i = 0; i < asteroidCount; i++)
            {
                int index = i * 6;

                float angle =
                    (float)(random.NextDouble() * Math.PI * 2.0);

                float radius =
                    0.52f + (float)random.NextDouble() * 0.09f;

                float x = radius * MathF.Cos(angle);
                float y = radius * MathF.Sin(angle);

                asteroids[index] = x;
                asteroids[index + 1] = y;

                asteroids[index + 2] =
                    2.0f + (float)random.NextDouble() * 3.0f;

                asteroids[index + 3] = 0.55f;
                asteroids[index + 4] = 0.55f;
                asteroids[index + 5] = 0.60f;
            }

            vao = GL.GenVertexArray();
            vbo = GL.GenBuffer();

            GL.BindVertexArray(vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);

            GL.BufferData(
                BufferTarget.ArrayBuffer,
                asteroids.Length * sizeof(float),
                asteroids,
                BufferUsageHint.DynamicDraw
            );

            int stride = 6 * sizeof(float);

            GL.VertexAttribPointer(
                0,
                2,
                VertexAttribPointerType.Float,
                false,
                stride,
                0
            );

            GL.EnableVertexAttribArray(0);

            GL.VertexAttribPointer(
                1,
                1,
                VertexAttribPointerType.Float,
                false,
                stride,
                2 * sizeof(float)
            );

            GL.EnableVertexAttribArray(1);

            GL.VertexAttribPointer(
                2,
                3,
                VertexAttribPointerType.Float,
                false,
                stride,
                3 * sizeof(float)
            );

            GL.EnableVertexAttribArray(2);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindVertexArray(0);
        }


        public void Update(float deltaAngle)
        {
            float cosAngle = MathF.Cos(deltaAngle);
            float sinAngle = MathF.Sin(deltaAngle);

            for (int i = 0; i < asteroidCount; i++)
            {
                int index = i * 6;

                float currentX = asteroids[index];
                float currentY = asteroids[index + 1];

                asteroids[index] =
                    currentX * cosAngle - currentY * sinAngle;

                asteroids[index + 1] =
                    currentX * sinAngle + currentY * cosAngle;
            }

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);

            GL.BufferSubData(
                BufferTarget.ArrayBuffer,
                IntPtr.Zero,
                asteroids.Length * sizeof(float),
                asteroids
            );

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }


        public void Draw(float aspectRatio)
        {
            shader.Use();

            int aspectLocation =
                GL.GetUniformLocation(shader.Handle, "uAspectRatio");

            GL.Uniform1(aspectLocation, aspectRatio);

            GL.BindVertexArray(vao);

            GL.DrawArrays(
                PrimitiveType.Points,
                0,
                asteroidCount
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
