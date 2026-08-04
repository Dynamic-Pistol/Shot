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

    private ShotModel backpack;
    private ShotMaterial backpackMat;

    protected override void OnLoad()
    {
        base.OnLoad();
        StbImage.stbi_set_flip_vertically_on_load(1);

        _camera.aspectRatio = (float)FramebufferSize.X / FramebufferSize.Y;
        _camera.LockCamera();
        _controller = new ImGuiController(ClientSize.X, ClientSize.Y);

        GL.DebugMessageCallback(DebugMessages, IntPtr.Zero);
        GL.Enable(EnableCap.DebugOutput);
        GL.Enable(EnableCap.DebugOutputSynchronous);
        GL.Enable(EnableCap.DepthTest);

        backpack = new ShotModel("Assets/backpack/backpack.obj");
        backpackMat = new ShotMaterial(new Dictionary<ShaderType, string>
        {
            { ShaderType.VertexShader, File.ReadAllText("Assets/Shaders/model_light.vert") },
            { ShaderType.FragmentShader, File.ReadAllText("Assets/Shaders/model_light.frag") }
        });
        // GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Line);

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

        backpackMat.Use();
        backpackMat.SetMatrix4Uniform("projection", _camera.projection);
        backpackMat.SetMatrix4Uniform("view", _camera.view);
        backpackMat.SetVector3Uniform("viewPos", _camera.Position);

        Matrix4 model = Matrix4.Identity;
        model *= Matrix4.CreateTranslation(0, 0, 0);
        model *= Matrix4.CreateScale(15);
        backpackMat.SetMatrix4Uniform("model", model);
        backpack.Draw(backpackMat);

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
            case Keys.L:
                backpackMat.SetVector3Uniform("lightPos", _camera.Position);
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
}
