using OpenTK.Mathematics;

namespace Shot.Rendering.Objects;

public struct ShotTransform(Vector3 position)
{
    public Vector3 position = position;
    public Vector3 eularRotation = Vector3.Zero;
    public Vector3 scale = Vector3.One;

    public readonly Matrix4 Model => Matrix4.CreateScale(scale) * Matrix4.CreateFromQuaternion(Quaternion.FromEulerAngles(eularRotation)) * Matrix4.CreateTranslation(position);

    public void SetModel(Matrix4 model)
    {
        position = model.ExtractTranslation();
        eularRotation = model.ExtractRotation().ToEulerAngles();
        scale = model.ExtractScale();
    }  
}