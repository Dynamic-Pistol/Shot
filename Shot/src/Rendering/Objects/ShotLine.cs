using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace Shot.Rendering.Objects;

public class ShotLine : IDisposable
{
    private static readonly Dictionary<int, (uint vao, uint vbo)> LinesData = [];
    private static int _idCounter;
    private readonly int _id;
    
    public ShotLine(Vector3 origin, Vector3 target)
    {
        _id = _idCounter;
        _idCounter++;
        GL.GenVertexArrays(1, out uint lineVao);
        GL.BindVertexArray(lineVao);
    
        GL.GenBuffers(1, out uint lineVbo);
        GL.BindBuffer(BufferTarget.ArrayBuffer, lineVbo);
        GL.BufferData(BufferTarget.ArrayBuffer, 2 * Marshal.SizeOf<Vector3>(), [origin, origin + target],
            BufferUsageHint.StaticDraw);
    
    
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, Marshal.SizeOf<Vector3>(),
            0);
        GL.EnableVertexAttribArray(0);
    
        LinesData.Add(_id, (lineVao, lineVbo));
    }

    public void Render()
    {
        var lineData = LinesData[_id];
        GL.BindVertexArray(lineData.vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, lineData.vbo);
        GL.DrawArrays(PrimitiveType.Lines, 0, 2);
    }


    public void Dispose()
    {
        var lineData = LinesData[_id];
        GL.DeleteVertexArray(lineData.vao);
        GL.DeleteBuffer(lineData.vbo);
    }
}