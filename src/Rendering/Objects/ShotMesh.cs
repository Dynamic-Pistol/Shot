
using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL;
using Shot.Rendering.Objects;

public class ShotMesh
{
    // mesh data
    public List<ShotVertex> vertices;
    public List<uint> indices;
    public List<ShotTexture> textures;

    public ShotMesh(List<ShotVertex> vertices, List<uint> indices, List<ShotTexture> textures)
    {
        this.vertices = vertices;
        this.indices = indices;
        this.textures = textures;

        setupMesh();
    }

    public void Draw(ShotMaterial shader)
    {
        uint diffuseNr = 1;
        uint specularNr = 1;
        for (int i = 0; i < textures.Count; i++)
        {
            GL.ActiveTexture((TextureUnit)((int)(TextureUnit.Texture0) + i)); // activate proper texture unit before binding
                                                           // retrieve texture number (the N in diffuse_textureN)
            string number = string.Empty;
            string name = textures[i].type;
            if (name == "texture_diffuse")
            {
                number = diffuseNr.ToString();
                diffuseNr += 1;
            }
            else if (name == "texture_specular")
            {

                number = specularNr.ToString();
                specularNr += 1;
            }

            shader.SetIntUniform((name + number), i);
            GL.BindTexture(TextureTarget.Texture2D, textures[i].id);
        }
        GL.ActiveTexture(TextureUnit.Texture0);

        // draw mesh
        GL.BindVertexArray(vao);
        GL.DrawElements(BeginMode.Triangles, indices.Count, DrawElementsType.UnsignedInt, 0);
        GL.BindVertexArray(0);
    }

    //  render data
    private uint vao, vbo, ebo;

    private void setupMesh()
    {
        GL.GenVertexArrays(1, out vao);
        GL.GenBuffers(1, out vbo);
        GL.GenBuffers(1, out ebo);

        GL.BindVertexArray(vao);

        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, Marshal.SizeOf<ShotVertex>() * vertices.Count, vertices.ToArray(),
            BufferUsageHint.StaticDraw);

        GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo);
        GL.BufferData(BufferTarget.ElementArrayBuffer, Marshal.SizeOf<ShotVertex>() * indices.Count, indices.ToArray(),
            BufferUsageHint.StaticDraw);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, Marshal.SizeOf<ShotVertex>(),
            0);
        GL.EnableVertexAttribArray(0);

        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, Marshal.SizeOf<ShotVertex>(),
            Marshal.OffsetOf<ShotVertex>("Normal"));
        GL.EnableVertexAttribArray(1);

        GL.VertexAttribPointer(2, 3, VertexAttribPointerType.Float, false, Marshal.SizeOf<ShotVertex>(),
            Marshal.OffsetOf<ShotVertex>("TexCoords"));
        GL.EnableVertexAttribArray(2);
    }
}