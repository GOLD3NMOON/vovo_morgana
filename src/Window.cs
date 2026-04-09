using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using vovo_morgana.Core.Shader;

namespace vovo_morgana;

public class Window : GameWindow
{

    private readonly Shader _shader;
    private int _vao;
    private int _vbo;

    private readonly float[] _vertices = {
        // x     y      z   // era essa ordem que eu queria saber
        0.5f, 0.5f, 0.0f,   //  0   // vertice superior direito
        0.5f, -0.5f, 0.0f,  //  1   // vertice inferior direito
        -0.5f, -0.5f, 0.0f, //  2   // vertice inferior esquerdo 
        -0.5f, 0.5f, 0.0f,  //  3   // vertice superior esquerdo
        
    }; // não vou falar nada....

    private readonly uint[] _indices =
    {
        0, 1, 3, // primeiro triangulo
        1, 2, 3 // segundo triangulo
    }; // eu tenho toc tá torto


    public int VertexBufferObject;
    public int ElementBufferObject;
    public int VertexArrayObject;

    public Window(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings)
    {
        _shader = new Shader("res/Shaders/shader.vert", "res/Shaders/shader.frag");
    }

    protected override void OnLoad()
    {
        base.OnLoad();

        VSync = VSyncMode.On;

        GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        ElementBufferObject = GL.GenBuffer();

        // não é que o layout do teclado tá trocado
        // não sei o que fazer então vou imitar você e vou reescrever tudo.
        // decoreba
        // essa aluna tirou de letra essa materia escolar governamental.


        GL.BindVertexArray(_vao);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

        // não faço ideia, não complica, deixa eu

        GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
        GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices, BufferUsageHint.StaticDraw);



        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        GL.BindVertexArray(0);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        if (KeyboardState.IsKeyDown(Keys.Escape))
        {
            Close();
        }

    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);  // render

        GL.Clear(ClearBufferMask.ColorBufferBit);
        _shader.Use();
        GL.BindVertexArray(_vao);
        GL.DrawElements(PrimitiveType.Triangles, _indices.Length, DrawElementsType.UnsignedInt, 0);
        SwapBuffers();
    }

    protected override void OnUnload()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);

        _shader.Dispose();

        base.OnUnload();
    }


}