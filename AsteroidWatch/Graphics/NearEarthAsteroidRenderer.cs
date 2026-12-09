
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;

namespace AsteroidWatch.Graphics
{
    public class NearEarthAsteroidRenderer : IDisposable
    {
        private readonly Shader shader;
        private readonly int vao;
        private readonly int vbo;
        private readonly int vertexCount;

        private readonly float orbitRadius;
        private readonly float asteroidSize;

        private float angle = 0f;

        public Vector2 Position { get; private set; }

        public NearEarthAsteroidRenderer(
            string vertexPath,
            string fragmentPath,
            float orbitRadius = 0.32f,
            float asteroidSize = 0.018f)
        {
            shader = new Shader(vertexPath, fragmentPath);

            this.orbitRadius = orbitRadius;
            this.asteroidSize = asteroidSize;

            Position = new Vector2(orbitRadius, 0f);

            int segments = 40;
            float[] vertices = new float[(segments + 2) * 2];

            vertices[0] = 0f;
            vertices[1] = 0f;

            for (int i = 0; i <= segments; i++)
            {
                float currentAngle =
                    i * MathF.Tau / segments;

                vertices[(i + 1) * 2] =
                    MathF.Cos(currentAngle);

                vertices[(i + 1) * 2 + 1] =
                    MathF.Sin(currentAngle);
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

        public void Update(float deltaAngle)
        {
            angle += deltaAngle;

            if (angle >= MathF.Tau)
                angle %= MathF.Tau;

            Position = new Vector2(
                orbitRadius * MathF.Cos(angle),
                orbitRadius * MathF.Sin(angle)
            );
        }

        public void Draw(float aspectRatio)
        {
            shader.Use();

            GL.Uniform2(
                GL.GetUniformLocation(shader.Handle, "uCenter"),
                Position
            );

            GL.Uniform1(
                GL.GetUniformLocation(shader.Handle, "uRadius"),
                asteroidSize
            );

            GL.Uniform1(
                GL.GetUniformLocation(shader.Handle, "uAspectRatio"),
                aspectRatio
            );

            GL.Uniform4(
                GL.GetUniformLocation(shader.Handle, "uColor"),
                new Vector4(1f, 0.35f, 0.08f, 1f)
            );

            GL.BindVertexArray(vao);

            GL.DrawArrays(
                PrimitiveType.TriangleFan,
                0,
                vertexCount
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
