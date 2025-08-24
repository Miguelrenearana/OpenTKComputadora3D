using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.IO;

namespace OpenTKComputadora3D
{
    public class Game : GameWindow
    {
        // Shader
        private int _shaderProgram;
        private int _uModel, _uView, _uProj, _uColor;

        // Cámara
        private Matrix4 _view, _projection;

        // Objetos
        private readonly List<Object3D> _objects = new();

        // Transformación de grupo (mueve todo junto con el ratón)
        private Vector3 _groupPosition = new(0f, 0f, 0f);
        private Vector3 _groupRotation = Vector3.Zero; // Euler rad
        private float _groupScale = 1.0f;

        // Ratón
        private bool _dragLeft = false;
        private bool _dragRight = false;
        private const float RotSens = 0.01f;   // sensibilidad rotación
        private const float MoveSens = 0.005f; // sensibilidad traslación
        private const float ZoomStep = 0.2f;   // rueda

        // Cámara fija mirando al centro del grupo
        private Vector3 _cameraPos = new(0f, 1.2f, 3.5f);
        private Vector3 _cameraUp = Vector3.UnitY;

        [Obsolete]
        public Game(int width, int height, string title)
            : base(GameWindowSettings.Default, new NativeWindowSettings
            {
                Size = new Vector2i(width, height),
                Title = title
            })
        { }

        protected override void OnLoad()
        {
            base.OnLoad();

            GL.ClearColor(0.6f, 0.6f, 0.65f, 1.0f); // fondo gris
            GL.Enable(EnableCap.DepthTest);

            _shaderProgram = CreateShader("Shaders/shader.vert", "Shaders/shader.frag");
            _uModel = GL.GetUniformLocation(_shaderProgram, "model");
            _uView  = GL.GetUniformLocation(_shaderProgram, "view");
            _uProj  = GL.GetUniformLocation(_shaderProgram, "projection");
            _uColor = GL.GetUniformLocation(_shaderProgram, "baseColor");

            _projection = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(60f),
                ClientSize.X / (float)ClientSize.Y,
                0.1f, 100f
            );

            BuildScene();
        }

        // === Colores ===
        Vector3 brown       = new Vector3(0.59f, 0.29f, 0.0f);   // Marrón
        Vector3 lightGray   = new Vector3(0.83f, 0.83f, 0.83f);  // Gris claro
        Vector3 darkGray    = new Vector3(0.33f, 0.33f, 0.33f);  // Gris oscuro
        Vector3 black       = new Vector3(0.0f, 0.0f, 0.0f);     // Negro puro
        Vector3 lightBlack  = new Vector3(0.05f, 0.05f, 0.05f);  // Negro suavizado
        Vector3 screenBlack = new Vector3(0.02f, 0.02f, 0.02f);  // Casi negro
        Vector3 screenBlue  = new Vector3(0.0f, 0.45f, 0.8f);    // Azul pantalla



        private void BuildScene()
        {
            // Colores
            var lightBlack   = new Vector3(0.15f, 0.15f, 0.17f); // torre, marco
            var screenBlack  = new Vector3(0.12f, 0.12f, 0.14f); // pantalla apagada
            var screenBlue   = new Vector3(0.05f, 0.05f, 0.25f); // pantalla encendida azul oscuro
            var keyboardDark = new Vector3(0.20f, 0.20f, 0.22f); // teclado
            var mouseGray    = new Vector3(0.22f, 0.22f, 0.24f); // mouse
            var buttonGray   = new Vector3(0.5f, 0.5f, 0.5f);    // botones CPU

            // Torre (CPU) más profunda y más cerca
            var torre = Object3D.CreateBox(new Vector3(0.40f, 0.80f, 0.70f), lightBlack);
            torre.Position = new Vector3(-0.9f, 0.40f, -0.25f);
            _objects.Add(torre);

            // Botón de encendido
            var botonPower = Object3D.CreateBox(new Vector3(0.05f, 0.05f, 0.01f), buttonGray);
            botonPower.Position = new Vector3(
                torre.Position.X + 0.20f,  // lado frontal derecho
                torre.Position.Y + 0.20f,
                torre.Position.Z + (0.70f / 2f) + 0.005f
            );
            _objects.Add(botonPower);

            // Ranura de DVD
            var ranuraDVD = Object3D.CreateBox(new Vector3(0.25f, 0.02f, 0.01f), buttonGray);
            ranuraDVD.Position = new Vector3(
                torre.Position.X,
                torre.Position.Y + 0.40f,
                torre.Position.Z + (0.70f / 2f) + 0.005f
            );
            _objects.Add(ranuraDVD);

            // Monitor - marco
            var marco = Object3D.CreateBox(new Vector3(1.20f, 0.70f, 0.05f), lightBlack);
            marco.Position = new Vector3(0f, 0.60f, 0f); // un poco más alto para base
            _objects.Add(marco);

            // Pantalla negra (apagada)
            var pantalla = Object3D.CreateBox(new Vector3(1.08f, 0.60f, 0.01f), screenBlack);
            pantalla.Position = new Vector3(0f, 0.60f, 0.028f);
            _objects.Add(pantalla);

            // Rectángulo azul oscuro simulando imagen en pantalla
            var pantallaAzul = Object3D.CreateBox(new Vector3(1.00f, 0.55f, 0.002f), screenBlue);
            pantallaAzul.Position = new Vector3(0f, 0.60f, 0.029f);
            _objects.Add(pantallaAzul);

            // Base del monitor
            var baseVertical = Object3D.CreateBox(new Vector3(0.10f, 0.20f, 0.10f), lightBlack);
            baseVertical.Position = new Vector3(0f, 0.25f, 0f);
            _objects.Add(baseVertical);

            var baseHorizontal = Object3D.CreateBox(new Vector3(0.40f, 0.05f, 0.30f), lightBlack);
            baseHorizontal.Position = new Vector3(0f, 0.025f, 0f);
            _objects.Add(baseHorizontal);

            // Teclado (sin teclas)
            var teclado = Object3D.CreateBox(new Vector3(1.00f, 0.05f, 0.30f), keyboardDark);
            teclado.Position = new Vector3(0f, 0.025f, -0.55f);
            _objects.Add(teclado);

            // Mouse
            var mouse = Object3D.CreateBox(new Vector3(0.12f, 0.04f, 0.20f), mouseGray);
            mouse.Position = new Vector3(0.65f, 0.02f, -0.55f);
            _objects.Add(mouse);
        }




        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            // Cámara fija mirando al origen del grupo
            var target = _groupPosition;
            _view = Matrix4.LookAt(_cameraPos, target, _cameraUp);
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            GL.UseProgram(_shaderProgram);

            // Uniformes de cámara
            GL.UniformMatrix4(_uView, false, ref _view);
            GL.UniformMatrix4(_uProj, false, ref _projection);

            // Matriz del grupo (aplica a todos)
            var groupModel =
                Matrix4.CreateScale(_groupScale) *
                Matrix4.CreateRotationX(_groupRotation.X) *
                Matrix4.CreateRotationY(_groupRotation.Y) *
                Matrix4.CreateRotationZ(_groupRotation.Z) *
                Matrix4.CreateTranslation(_groupPosition);

            // Dibujar objetos
            foreach (var obj in _objects)
            {
                var model = obj.ModelMatrix * groupModel; // local -> grupo
                GL.UniformMatrix4(_uModel, false, ref model);
                GL.Uniform3(_uColor, obj.Color);
                obj.Draw();
            }

            SwapBuffers();
        }

        // Controles de ratón (mueven el grupo)
        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButton.Left) _dragLeft = true;
            if (e.Button == MouseButton.Right) _dragRight = true;
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButton.Left) _dragLeft = false;
            if (e.Button == MouseButton.Right) _dragRight = false;
        }

        protected override void OnMouseMove(MouseMoveEventArgs e)
        {
            base.OnMouseMove(e);

            if (_dragLeft)
            {
                _groupRotation.Y += e.Delta.X * RotSens;
                _groupRotation.X += -e.Delta.Y * RotSens;
                _groupRotation.X = MathHelper.Clamp(_groupRotation.X, -MathHelper.PiOver2 + 0.05f, MathHelper.PiOver2 - 0.05f);
            }
            if (_dragRight)
            {
                _groupPosition.X += e.Delta.X * MoveSens;
                _groupPosition.Z += e.Delta.Y * MoveSens;
            }
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            // Zoom acercando/alejando el grupo respecto a la cámara
            _groupPosition.Z += -e.OffsetY * ZoomStep;
        }

        protected override void OnUnload()
        {
            base.OnUnload();
            foreach (var obj in _objects)
                obj.Dispose();

            if (_shaderProgram != 0) GL.DeleteProgram(_shaderProgram);
        }

        private static int CreateShader(string vertexPath, string fragmentPath)
        {
            string vsrc = File.ReadAllText(vertexPath);
            string fsrc = File.ReadAllText(fragmentPath);

            int vs = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vs, vsrc);
            GL.CompileShader(vs);
            GL.GetShader(vs, ShaderParameter.CompileStatus, out int vOk);
            if (vOk == 0) throw new Exception($"Vertex shader error:\n{GL.GetShaderInfoLog(vs)}");

            int fs = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fs, fsrc);
            GL.CompileShader(fs);
            GL.GetShader(fs, ShaderParameter.CompileStatus, out int fOk);
            if (fOk == 0) throw new Exception($"Fragment shader error:\n{GL.GetShaderInfoLog(fs)}");

            int program = GL.CreateProgram();
            GL.AttachShader(program, vs);
            GL.AttachShader(program, fs);
            GL.LinkProgram(program);
            GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int pOk);
            if (pOk == 0) throw new Exception($"Program link error:\n{GL.GetProgramInfoLog(program)}");

            GL.DeleteShader(vs);
            GL.DeleteShader(fs);
            return program;
        }
    }
}