
using System.Numerics;
using Assimp;
using OpenTK.Graphics.OpenGL;
using Shot.Main;
using Shot.Rendering.Objects;
using Shot.ShotMath;
using StbImageSharp;
using TextureWrapMode = OpenTK.Graphics.OpenGL.TextureWrapMode;

public class ShotModel
{
    public
        ShotModel(string path)
    {
        loadModel(path);
    }
    public void Draw(ShotMaterial shader)
    {
        foreach (var mesh in meshes)
        {
            mesh.Draw(shader);
        }
    }

    public List<ShotTexture> loadedTextures = [];


    // model data
    List<ShotMesh> meshes = [];
    string directory;

    void loadModel(string path)
    {
        AssimpContext importer = new AssimpContext();

        var scene = importer.ImportFile(path, PostProcessSteps.Triangulate | PostProcessSteps.FlipUVs);

        if (scene == null || (scene.SceneFlags & Assimp.SceneFlags.Incomplete) > 0 || scene.RootNode == null)
        {
            return;
        }

        directory = path[..path.LastIndexOf('/')];

        processNode(scene.RootNode, scene);

        _ = 0;

    }

    void processNode(Node node, Scene scene)
    {
        for (int i = 0; i < node.MeshCount; i++)
        {
            Mesh mesh = scene.Meshes[node.MeshIndices[i]];
            meshes.Add(processMesh(mesh, scene));
        }
        for (int i = 0; i < node.ChildCount; i++)
        {
            processNode(node.Children[i], scene);
        }
    }

    ShotMesh processMesh(Mesh mesh, Scene scene)
    {
        List<ShotVertex> vertices = [];
        List<uint> indices = [];
        List<ShotTexture> textures = [];

        for (int i = 0; i < mesh.VertexCount; i++)
        {
            ShotVertex vertex = new();
            // process vertex positions, normals and texture coordinates
            // [...]
            vertex.Position = mesh.Vertices[i].Sys2OpenTk();
            if (mesh.HasNormals)
            {
                vertex.Normal = mesh.Normals[i].Sys2OpenTk();
            }

            if (mesh.TextureCoordinateChannels != null && mesh.TextureCoordinateChannels[0] != null) // does the mesh contain texture coordinates?
            {
                float X = mesh.TextureCoordinateChannels[0][i].X;
                float Y = mesh.TextureCoordinateChannels[0][i].Y;
                vertex.TexCoords = new(X, Y);
            }
            else
                vertex.TexCoords = new(0);

            vertices.Add(vertex);
        }
        // process indices     
        for (int i = 0; i < mesh.FaceCount; i++)
        {
            Face face = mesh.Faces[i];
            for (int j = 0; j < face.IndexCount; j++)
                indices.Add((uint)face.Indices[j]);
        }
        // process material
        if (mesh.MaterialIndex >= 0)
        {
            Material material = scene.Materials[mesh.MaterialIndex];
            List<ShotTexture> diffuseMaps = loadMaterialTextures(material,
                                                TextureType.Diffuse, "texture_diffuse");
            textures.AddRange(diffuseMaps);
            List<ShotTexture> specularMaps = loadMaterialTextures(material,
                                                TextureType.Specular, "texture_specular");
            textures.AddRange(specularMaps);
        }

        return new ShotMesh(vertices, indices, textures);
    }

    List<ShotTexture> loadMaterialTextures(Material mat, TextureType type,
                                         string typeName)
    {
        List<ShotTexture> textures = [];
        for (int i = 0; i < mat.GetMaterialTextureCount(type); i++)
        {
            mat.GetMaterialTexture(type, i, out TextureSlot slot);
            bool skip = false;
            for (int j = 0; j < loadedTextures.Count; j++)
            {
                if (loadedTextures[j].path == slot.FilePath)
                {
                    textures.Add(loadedTextures[j]);
                    skip = true;
                    break;
                }
            }
            if (!skip)
            {
                ShotTexture texture;
                texture.id = TextureFromFile(slot.FilePath, directory);
                texture.type = typeName;
                texture.path = slot.FilePath;
                textures.Add(texture);
                loadedTextures.Add(texture);
            }
        }
        return textures;
    }

    uint TextureFromFile(string path, string directory, bool gamma = false)
    {
        string filename = path;
        filename = directory + '/' + filename;

        GL.GenTextures(1, out uint textureID);

        using var fs = File.Open(filename, FileMode.Open, FileAccess.Read);
        var image = ImageResult.FromStream(fs);
        var format = PixelFormat.Red;

        if (image.Comp == ColorComponents.RedGreenBlue)
        {
            format = PixelFormat.Rgb;
        }
        else if (image.Comp == ColorComponents.RedGreenBlueAlpha)
        {
            format = PixelFormat.Rgba;
        }

        GL.BindTexture(TextureTarget.Texture2D, textureID);
        GL.TexImage2D(TextureTarget.Texture2D, 0, (PixelInternalFormat)format, image.Width, image.Height, 0, format,
            PixelType.UnsignedByte, image.Data);
        GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

        return textureID;
    }
}