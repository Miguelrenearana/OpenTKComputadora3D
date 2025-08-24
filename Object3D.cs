using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;

namespace OpenTKComputadora3D
{
    public class Object3D : IDisposable
    {
        private int _vao, _vbo;
        private int _vertexCount;

        public Vector3 Position = Vector3.Zero;
        public Vector3 RotationEuler = Vector3.Zero; // radianes
        public Vector3 Scale = Vector3.One;
        public Vector3 Color = new(1f, 1f, 1f);

        public Matrix4 ModelMatrix =>
            Matrix4.CreateScale(Scale) *
            Matrix4.CreateRotationX(RotationEuler.X) *
            Matrix4.CreateRotationY(RotationEuler.Y) *
            Matrix4.CreateRotationZ(RotationEuler.Z) *
            Matrix4.CreateTranslation(Position);

        private Object3D(float[] interleavedPosNormal, int vertexCount, Vector3 color)
        {
            _vertexCount = vertexCount;
            Color = color;

            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();

            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, interleavedPosNormal.Length * sizeof(float), interleavedPosNormal, BufferUsageHint.StaticDraw);

            int stride = 6 * sizeof(float);
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);                   // aPos
            GL.EnableVertexAttribArray(0);
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));  // aNormal
            GL.EnableVertexAttribArray(1);

            GL.BindVertexArray(0);
        }

        public static Object3D CreateBox(Vector3 size, Vector3 color)
        {
            float sx = size.X * 0.5f;
            float sy = size.Y * 0.5f;
            float sz = size.Z * 0.5f;

            var verts = new System.Collections.Generic.List<float>();

            void Face(Vector3 n, Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
            {
                // Tri 1
                verts.AddRange(new float[] { v0.X, v0.Y, v0.Z, n.X, n.Y, n.Z });
                verts.AddRange(new float[] { v1.X, v1.Y, v1.Z, n.X, n.Y, n.Z });
                verts.AddRange(new float[] { v2.X, v2.Y, v2.Z, n.X, n.Y, n.Z });
                // Tri 2
                verts.AddRange(new float[] { v2.X, v2.Y, v2.Z, n.X, n.Y, n.Z });
                verts.AddRange(new float[] { v3.X, v3.Y, v3.Z, n.X, n.Y, n.Z });
                verts.AddRange(new float[] { v0.X, v0.Y, v0.Z, n.X, n.Y, n.Z });
            }

            Vector3 p000 = new(-sx, -sy, -sz);
            Vector3 p001 = new(-sx, -sy,  sz);
            Vector3 p010 = new(-sx,  sy, -sz);
            Vector3 p011 = new(-sx,  sy,  sz);
            Vector3 p100 = new( sx, -sy, -sz);
            Vector3 p101 = new( sx, -sy,  sz);
            Vector3 p110 = new( sx,  sy, -sz);
            Vector3 p111 = new( sx,  sy,  sz);

            // +Z
            Face(new Vector3(0, 0, 1), p001, p101, p111, p011);
            // -Z
            Face(new Vector3(0, 0, -1), p100, p000, p010, p110);
            // +X
            Face(new Vector3(1, 0, 0), p101, p100, p110, p111);
            // -X
            Face(new Vector3(-1, 0, 0), p000, p001, p011, p010);
            // +Y
            Face(new Vector3(0, 1, 0), p011, p111, p110, p010);
            // -Y
            Face(new Vector3(0, -1, 0), p000, p100, p101, p001);

            return new Object3D(verts.ToArray(), 36, color);
        }

        public void Draw()
        {
            GL.BindVertexArray(_vao);
            GL.DrawArrays(PrimitiveType.Triangles, 0, _vertexCount);
            GL.BindVertexArray(0);
        }

        public void Dispose()
        {
            if (_vbo != 0) GL.DeleteBuffer(_vbo);
            if (_vao != 0) GL.DeleteVertexArray(_vao);
            _vbo = 0; _vao = 0;
        }
    }
}