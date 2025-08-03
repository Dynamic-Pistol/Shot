using OpenTK.Mathematics;
using OpenTK.Windowing.Common;

namespace Shot.Rendering.Objects;

public class ShotCamera
{
    public Matrix4 projection;
    public Matrix4 view;
    
    private readonly Vector3 _worldUp = Vector3.UnitY;
    private Vector3 _cameraUp = Vector3.UnitY;
    public Vector3 CameraForward { get; private set; } = -Vector3.UnitZ;
    private Vector3 _cameraRight = Vector3.UnitX;
    
    public Vector3 Position { get; private set; } = new Vector3(0, 0, 6);
    public float yaw = -90.0f;
    public float pitch;
    public float Fov { get; private set; } = 45.0f;

    private bool _canRotate = true;
    private const float Speed = 6;
    public float aspectRatio;

    public void UpdateCamera()
    { 
        view = Matrix4.LookAt(Position, Position + CameraForward, _cameraUp);
        projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(Fov),
            aspectRatio,
            0.1f, 100f);
    }

    public void SetCamera()
    {
        Position = view.ExtractTranslation();
    }
        
    public void MoveCamera(Vector3 moveInput, float delta, float scrollDelta)
    {
        Position += _cameraRight * moveInput.X * Speed * delta;
        Position += CameraForward * moveInput.Y * Speed * delta;
        Position += _cameraUp * moveInput.Z * Speed * delta;
        Fov = Math.Clamp(Fov - scrollDelta, 1, 45);
    }

    public void RotateCamera(float moveX, float moveY)
    {
        if (!_canRotate)
        {
            return;
        }

        Vector3 front;
        
        yaw += moveX;
        pitch -= moveY;

        pitch = Math.Clamp(pitch, -89f, 89f);
        front.X = MathF.Cos(MathHelper.DegreesToRadians(yaw)) * MathF.Cos(MathHelper.DegreesToRadians(pitch));
        front.Y = MathF.Sin(MathHelper.DegreesToRadians(pitch));
        front.Z = MathF.Sin(MathHelper.DegreesToRadians(yaw)) * MathF.Cos(MathHelper.DegreesToRadians(pitch));
        CameraForward = Vector3.Normalize(front);
        _cameraRight = Vector3.Normalize(Vector3.Cross(CameraForward, _worldUp));
        _cameraUp = Vector3.Normalize(Vector3.Cross(_cameraRight, CameraForward));
    }
    

    public CursorState LockCamera()
    {
            _canRotate = !_canRotate;
            return _canRotate ? CursorState.Grabbed : CursorState.Normal;
    }
}