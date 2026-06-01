using System.Runtime.InteropServices;
using ImGuiNET;
using ImGuizmoNET;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Shot.GUI;
using Shot.Rendering.Objects;
using Shot.ShotMath;
using StbImageSharp;

namespace Shot.Main;

public class ShotGame(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
    : GameWindow(gameWindowSettings, nativeWindowSettings)
{
    private readonly ShotCamera _camera = new ShotCamera();
    private ImGuiController _controller = null!;
    private MODE _gizmoMode = MODE.WORLD;
    private OPERATION _gizmoOperation = OPERATION.TRANSLATE;

    private readonly float[] _vertices =
    [
        // positions          // normals           // texture coords
        -0.5f, -0.5f, -0.5f, 0.0f, 0.0f, -1.0f, 0.0f, 0.0f,
        0.5f, -0.5f, -0.5f, 0.0f, 0.0f, -1.0f, 1.0f, 0.0f,
        0.5f, 0.5f, -0.5f, 0.0f, 0.0f, -1.0f, 1.0f, 1.0f,
        0.5f, 0.5f, -0.5f, 0.0f, 0.0f, -1.0f, 1.0f, 1.0f,
        -0.5f, 0.5f, -0.5f, 0.0f, 0.0f, -1.0f, 0.0f, 1.0f,
        -0.5f, -0.5f, -0.5f, 0.0f, 0.0f, -1.0f, 0.0f, 0.0f,

        -0.5f, -0.5f, 0.5f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f,
        0.5f, -0.5f, 0.5f, 0.0f, 0.0f, 1.0f, 1.0f, 0.0f,
        0.5f, 0.5f, 0.5f, 0.0f, 0.0f, 1.0f, 1.0f, 1.0f,
        0.5f, 0.5f, 0.5f, 0.0f, 0.0f, 1.0f, 1.0f, 1.0f,
        -0.5f, 0.5f, 0.5f, 0.0f, 0.0f, 1.0f, 0.0f, 1.0f,
        -0.5f, -0.5f, 0.5f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f,

        -0.5f, 0.5f, 0.5f, -1.0f, 0.0f, 0.0f, 1.0f, 0.0f,
        -0.5f, 0.5f, -0.5f, -1.0f, 0.0f, 0.0f, 1.0f, 1.0f,
        -0.5f, -0.5f, -0.5f, -1.0f, 0.0f, 0.0f, 0.0f, 1.0f,
        -0.5f, -0.5f, -0.5f, -1.0f, 0.0f, 0.0f, 0.0f, 1.0f,
        -0.5f, -0.5f, 0.5f, -1.0f, 0.0f, 0.0f, 0.0f, 0.0f,
        -0.5f, 0.5f, 0.5f, -1.0f, 0.0f, 0.0f, 1.0f, 0.0f,

        0.5f, 0.5f, 0.5f, 1.0f, 0.0f, 0.0f, 1.0f, 0.0f,
        0.5f, 0.5f, -0.5f, 1.0f, 0.0f, 0.0f, 1.0f, 1.0f,
        0.5f, -0.5f, -0.5f, 1.0f, 0.0f, 0.0f, 0.0f, 1.0f,
        0.5f, -0.5f, -0.5f, 1.0f, 0.0f, 0.0f, 0.0f, 1.0f,
        0.5f, -0.5f, 0.5f, 1.0f, 0.0f, 0.0f, 0.0f, 0.0f,
        0.5f, 0.5f, 0.5f, 1.0f, 0.0f, 0.0f, 1.0f, 0.0f,

        -0.5f, -0.5f, -0.5f, 0.0f, -1.0f, 0.0f, 0.0f, 1.0f,
        0.5f, -0.5f, -0.5f, 0.0f, -1.0f, 0.0f, 1.0f, 1.0f,
        0.5f, -0.5f, 0.5f, 0.0f, -1.0f, 0.0f, 1.0f, 0.0f,
        0.5f, -0.5f, 0.5f, 0.0f, -1.0f, 0.0f, 1.0f, 0.0f,
        -0.5f, -0.5f, 0.5f, 0.0f, -1.0f, 0.0f, 0.0f, 0.0f,
        -0.5f, -0.5f, -0.5f, 0.0f, -1.0f, 0.0f, 0.0f, 1.0f,

        -0.5f, 0.5f, -0.5f, 0.0f, 1.0f, 0.0f, 0.0f, 1.0f,
        0.5f, 0.5f, -0.5f, 0.0f, 1.0f, 0.0f, 1.0f, 1.0f,
        0.5f, 0.5f, 0.5f, 0.0f, 1.0f, 0.0f, 1.0f, 0.0f,
        0.5f, 0.5f, 0.5f, 0.0f, 1.0f, 0.0f, 1.0f, 0.0f,
        -0.5f, 0.5f, 0.5f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f,
        -0.5f, 0.5f, -0.5f, 0.0f, 1.0f, 0.0f, 0.0f, 1.0f
    ];

    private readonly ShotTransform[] _cubeTransforms =
    [
        new ShotTransform(new Vector3(0.0f, 0.0f, 0.0f)),
        new ShotTransform(new Vector3(2.0f, 5.0f, -15.0f)),
        new ShotTransform(new Vector3(-1.5f, -2.2f, -2.5f)),
        new ShotTransform(new Vector3(-3.8f, -2.0f, -12.3f)),
        new ShotTransform(new Vector3(2.4f, -0.4f, -3.5f)),
        new ShotTransform(new Vector3(-1.7f, 3.0f, -7.5f)),
        new ShotTransform(new Vector3(1.3f, -2.0f, -2.5f)),
        new ShotTransform(new Vector3(1.5f, 2.0f, -2.5f)),
        new ShotTransform(new Vector3(1.5f, 0.2f, -1.5f)),
        new ShotTransform(new Vector3(-1.3f, 1.0f, -1.5f))
    ];

    private readonly ShotTransform[] _lightTransforms =
    [
        new ShotTransform(new Vector3(0.7f, 0.2f, 2.0f)),
        new ShotTransform(new Vector3(2.3f, -3.3f, -4.0f)),
        new ShotTransform(new Vector3(-4.0f, 2.0f, -12.0f)),
        new ShotTransform(new Vector3(0.0f, 0.0f, -3.0f))
    ];

    private uint _cubeVao;
    private uint _lightVao;
    private uint _vbo;
    private ShotMaterial _lampMat = null!;
    private ShotMaterial _objectMat = null!;
    private uint _tex1;
    private uint _tex2;
    private int _selectedObject;

    protected override void OnLoad()
    {
        base.OnLoad();
        _camera.aspectRatio = (float)FramebufferSize.X / FramebufferSize.Y;
        _camera.LockCamera();
        _controller = new ImGuiController(ClientSize.X, ClientSize.Y);

        GL.DebugMessageCallback(DebugMessages, IntPtr.Zero);
        GL.Enable(EnableCap.DebugOutput);
        GL.Enable(EnableCap.DebugOutputSynchronous);
        GL.Enable(EnableCap.DepthTest);

        _lampMat = new ShotMaterial(new Dictionary<ShaderType, string>
        {
            { ShaderType.VertexShader, File.ReadAllText("Assets/Shaders/cube.vert") },
            { ShaderType.FragmentShader, File.ReadAllText("Assets/Shaders/cube.frag") }
        });

        _objectMat = new ShotMaterial(new Dictionary<ShaderType, string>
        {
            { ShaderType.VertexShader, File.ReadAllText("Assets/Shaders/light.vert") },
            { ShaderType.FragmentShader, File.ReadAllText("Assets/Shaders/light.frag") }
        });

        GL.GenVertexArrays(1, out _cubeVao);
        GL.BindVertexArray(_cubeVao);

        GL.GenBuffers(1, out _vbo);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, Marshal.SizeOf<ShotVertex>() * _vertices.Length, _vertices,
            BufferUsageHint.StaticDraw);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, sizeof(float) * 8,
            0);
        GL.EnableVertexAttribArray(0);

        GL.GenVertexArrays(1, out _lightVao);
        GL.BindVertexArray(_lightVao);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, sizeof(float) * 8,
            0);
        GL.EnableVertexAttribArray(0);

        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, sizeof(float) * 8,
            3 * sizeof(float));
        GL.EnableVertexAttribArray(1);

        GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, sizeof(float) * 8,
            6 * sizeof(float));
        GL.EnableVertexAttribArray(2);

        _tex1 = LoadTexture("Assets/container2.png");
        _tex2 = LoadTexture("Assets/lighting_maps_specular_color.png");

        _objectMat.Use();

        _objectMat.SetIntUniform("material.diffuse", 0);
        _objectMat.SetIntUniform("material.specular", 1);
        for (int i = 0; i < _cubeTransforms.Length; i++)
        {
            var rot = MathHelper.DegreesToRadians(20f * i);
            _cubeTransforms[i].eularRotation =
                Quaternion.FromAxisAngle(new Vector3(1.0f, 0.3f, 0.5f), rot).ToEulerAngles();
        }

        for (int i = 0; i < _lightTransforms.Length; i++)
        {
            _lightTransforms[i].scale = Vector3.One * 0.25f;
        }
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        var moveInput = Vector3.Zero;

        moveInput.X = Convert.ToSingle(KeyboardState[Keys.D]) - Convert.ToSingle(KeyboardState[Keys.A]);
        moveInput.Y = Convert.ToSingle(KeyboardState[Keys.W]) - Convert.ToSingle(KeyboardState[Keys.S]);
        moveInput.Z = Convert.ToSingle(KeyboardState[Keys.E]) - Convert.ToSingle(KeyboardState[Keys.Q]);

        _camera.MoveCamera(moveInput, (float)args.Time, MouseState.ScrollDelta.Y);

        _camera.UpdateCamera();
    }

    protected override void OnMouseMove(MouseMoveEventArgs e)
    {
        base.OnMouseMove(e);
        const float sensitivity = 0.04f;

        var moveX = e.DeltaX * sensitivity;
        var moveY = e.DeltaY * sensitivity;

        _camera.RotateCamera(moveX, moveY);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.ClearColor(new Color4(0.1f, 0.1f, 0.1f, 1.0f));
        _controller.Update(this, (float)e.Time);

        _objectMat.Use();
        _objectMat.SetVector3Uniform("viewPos", _camera.Position);
        _objectMat.SetFloatUniform("material.shininess", 32.0f);
        // directional light
        _objectMat.SetVector3Uniform("dirLight.direction",new Vector3(-0.2f, -1.0f, -0.3f));
        _objectMat.SetVector3Uniform("dirLight.ambient", new Vector3(0.05f, 0.05f, 0.05f));
        _objectMat.SetVector3Uniform("dirLight.diffuse", new Vector3(0.4f, 0.4f, 0.4f));
        _objectMat.SetVector3Uniform("dirLight.specular", new Vector3(0.5f, 0.5f, 0.5f));
        // point light 1
        _objectMat.SetVector3Uniform("pointLights[0].position", _lightTransforms[0].position);
        _objectMat.SetVector3Uniform("pointLights[0].ambient", new Vector3(0.05f, 0.05f, 0.05f));
        _objectMat.SetVector3Uniform("pointLights[0].diffuse", new Vector3(0.8f, 0.8f, 0.8f));
        _objectMat.SetVector3Uniform("pointLights[0].specular", new Vector3(1.0f, 1.0f, 1.0f));
        _objectMat.SetFloatUniform("pointLights[0].constant", 1.0f);
        _objectMat.SetFloatUniform("pointLights[0].linear", 0.09f);
        _objectMat.SetFloatUniform("pointLights[0].quadratic", 0.032f);
        // point light 2
        _objectMat.SetVector3Uniform("pointLights[1].position", _lightTransforms[1].position);
        _objectMat.SetVector3Uniform("pointLights[1].ambient", new Vector3(0.05f, 0.05f, 0.05f));
        _objectMat.SetVector3Uniform("pointLights[1].diffuse", new Vector3(0.8f, 0.8f, 0.8f));
        _objectMat.SetVector3Uniform("pointLights[1].specular", new Vector3(1.0f, 1.0f, 1.0f));
        _objectMat.SetFloatUniform("pointLights[1].constant", 1.0f);
        _objectMat.SetFloatUniform("pointLights[1].linear", 0.09f);
        _objectMat.SetFloatUniform("pointLights[1].quadratic", 0.032f);
        // point light 3
        _objectMat.SetVector3Uniform("pointLights[2].position", _lightTransforms[2].position);
        _objectMat.SetVector3Uniform("pointLights[2].ambient", new Vector3(0.05f, 0.05f, 0.05f));
        _objectMat.SetVector3Uniform("pointLights[2].diffuse", new Vector3(0.8f, 0.8f, 0.8f));
        _objectMat.SetVector3Uniform("pointLights[2].specular", new Vector3(1.0f, 1.0f, 1.0f));
        _objectMat.SetFloatUniform("pointLights[2].constant", 1.0f);
        _objectMat.SetFloatUniform("pointLights[2].linear", 0.09f);
        _objectMat.SetFloatUniform("pointLights[2].quadratic", 0.032f);
        // point light 4
        _objectMat.SetVector3Uniform("pointLights[3].position", _lightTransforms[3].position);
        _objectMat.SetVector3Uniform("pointLights[3].ambient", new Vector3(0.05f, 0.05f, 0.05f));
        _objectMat.SetVector3Uniform("pointLights[3].diffuse", new Vector3(0.8f, 0.8f, 0.8f));
        _objectMat.SetVector3Uniform("pointLights[3].specular", new Vector3(1.0f, 1.0f, 1.0f));
        _objectMat.SetFloatUniform("pointLights[3].constant", 1.0f);
        _objectMat.SetFloatUniform("pointLights[3].linear", 0.09f);
        _objectMat.SetFloatUniform("pointLights[3].quadratic", 0.032f);
        // spotLight
       _objectMat.SetVector3Uniform("spotLight.position", _camera.Position);
       _objectMat.SetVector3Uniform("spotLight.direction", _camera.Forward);
       _objectMat.SetVector3Uniform("spotLight.ambient", new Vector3(0.0f, 0.0f, 0.0f));
       _objectMat.SetVector3Uniform("spotLight.diffuse", new Vector3(1.0f, 1.0f, 1.0f));
       _objectMat.SetVector3Uniform("spotLight.specular",new Vector3( 1.0f, 1.0f, 1.0f));
       _objectMat.SetFloatUniform("spotLight.constant", 1.0f);
       _objectMat.SetFloatUniform("spotLight.linear", 0.09f);
       _objectMat.SetFloatUniform("spotLight.quadratic", 0.032f);
       _objectMat.SetFloatUniform("spotLight.cutOff", MathF.Cos(float.DegreesToRadians(12.5f)));
       _objectMat.SetFloatUniform("spotLight.outerCutOff", MathF.Cos(float.DegreesToRadians(15.0f)));

        _objectMat.SetMatrix4Uniform("view", _camera.view);
        _objectMat.SetMatrix4Uniform("projection", _camera.projection);

        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, _tex1);
        GL.ActiveTexture(TextureUnit.Texture1);
        GL.BindTexture(TextureTarget.Texture2D, _tex2);

        GL.BindVertexArray(_lightVao);
        for (int i = 0; i < _cubeTransforms.Length; i++)
        {
            var objectModel = _cubeTransforms[i].Model;

            _objectMat.SetMatrix4Uniform("model", objectModel);
            _objectMat.SetIntUniform("selected", i == _selectedObject ? 1 : 0);

            GL.DrawArrays(PrimitiveType.Triangles, 0, 36);
        }

        _lampMat.Use();
        _lampMat.SetMatrix4Uniform("proj", _camera.projection);
        _lampMat.SetMatrix4Uniform("view", _camera.view);
        foreach (var t in _lightTransforms)
        {
            _lampMat.SetMatrix4Uniform("model", t.Model);
            GL.BindVertexArray(_cubeVao);
            GL.DrawArrays(PrimitiveType.Triangles, 0, 36);
        }


        if (ImGui.Begin("Test"))
        {
            ImGui.Text($"Camera Position:{_camera.Position}");
            ImGui.Text($"Camera Rotation:{_camera.yaw}, {_camera.pitch}");
            ImGui.Text($"Camera Zoom: {_camera.Fov}");
            for (int i = 0; i < _lightTransforms.Length; i++)
            {
                var snLightPos = _lightTransforms[i].position.OpenTk2Sys();
                ImGui.DragFloat3($"{i}##Light position", ref snLightPos, 0.01f);
                _lightTransforms[i].position = snLightPos.Sys2OpenTk();

            }
            ImGui.End();
        }

        if (ImGui.Begin("Inspector"))
        {
            Matrix4 selectedObjectModel = _cubeTransforms[_selectedObject].Model;
            ImGuizmo.Manipulate(ref _camera.view.Row0.X, ref _camera.projection.Row0.X, _gizmoOperation, _gizmoMode,
                ref selectedObjectModel.Row0.X);
            _cubeTransforms[_selectedObject].SetModel(selectedObjectModel);

            var selectedPosition = _cubeTransforms[_selectedObject].position.OpenTk2Sys();
            ImGui.DragFloat3("Position", ref selectedPosition, 0.01f);
            _cubeTransforms[_selectedObject].position = selectedPosition.Sys2OpenTk();
            var selectedRotation = _cubeTransforms[_selectedObject].eularRotation.OpenTk2Sys();
            ImGui.DragFloat3("Rotation", ref selectedRotation, 1.0f, -180, 180);
            _cubeTransforms[_selectedObject].eularRotation = selectedRotation.Sys2OpenTk();
            var selectedScale = _cubeTransforms[_selectedObject].scale.OpenTk2Sys();
            ImGui.DragFloat3("Scale", ref selectedScale, 0.1f);
            _cubeTransforms[_selectedObject].scale = selectedScale.Sys2OpenTk();
            ImGui.End();
        }

        if (ImGui.Begin("Hierarchy"))
        {
            for (int i = 0; i < _cubeTransforms.Length; i++)
            {
                if (ImGui.Selectable($"Cube {i}", i == _selectedObject))
                {
                    _selectedObject = i;
                }
            }
            ImGui.End();
        }

        _controller.Render();
        SwapBuffers();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);

        GL.Viewport(0, 0, e.Width, e.Height);

        _camera.aspectRatio = e.Width / (float)e.Height;
        _controller.WindowResized(e.Width, e.Height);
    }

    protected override void OnKeyDown(KeyboardKeyEventArgs e)
    {
        base.OnKeyDown(e);

        switch (e.Key)
        {
            case Keys.D1:
                _gizmoOperation = OPERATION.TRANSLATE;
                break;
            case Keys.D2:
                _gizmoOperation = OPERATION.ROTATE;
                break;
            case Keys.D3:
                _gizmoOperation = OPERATION.SCALE;
                break;
            case Keys.K:
                _gizmoMode = _gizmoMode == MODE.LOCAL ? MODE.WORLD : MODE.LOCAL;
                break;
            case Keys.J:
                CursorState = _camera.LockCamera();
                break;
            case Keys.Escape:
                Close();
                break;
        }
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);
        _controller.MouseScroll(e.Offset);
    }

    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);

        _controller.PressChar((char)e.Unicode);
    }

    private void DebugMessages(DebugSource source, DebugType type, int id, DebugSeverity severity, int length,
        IntPtr message, IntPtr userParam)
    {
        var msg = Marshal.PtrToStringAnsi(message, length);

        switch (severity)
        {
            case DebugSeverity.DontCare:
            case DebugSeverity.DebugSeverityNotification:
                ShotLogger.LogInfo("{0}, {1}", type, msg);
                break;
            case DebugSeverity.DebugSeverityHigh:
            case DebugSeverity.DebugSeverityMedium:
            case DebugSeverity.DebugSeverityLow:
                ShotLogger.LogError("{0}, {1}", type, msg);
                break;
        }
    }

    private uint LoadTexture(string path)
    {
        GL.GenTextures(1, out uint textureId);

        using var fs = File.Open(path, FileMode.Open, FileAccess.Read);
        var image = ImageResult.FromStream(fs);
        var format = PixelFormat.Red;

        if (image.Comp == ColorComponents.RedGreenBlue)
        {
            format = PixelFormat.Rgb;
        }
        else if (image.Comp == ColorComponents.RedGreenBlueAlpha){
            format = PixelFormat.Rgba;
        }

        GL.BindTexture(TextureTarget.Texture2D, textureId);
        GL.TexImage2D(TextureTarget.Texture2D, 0, (PixelInternalFormat)format, image.Width, image.Height, 0, format,
            PixelType.UnsignedByte, image.Data);
        GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

        return textureId;
    }
}
