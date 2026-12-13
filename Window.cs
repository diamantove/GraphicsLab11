using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

partial class Lab11Window : GameWindow
{
    private int program;
    private int vbo;
    private int vertexShader;
    private int fragmentShader;
    private int coord;
    private int vertexColor;
    private int colorMode;
    private int flatColor;
    private int currentColorMode;

    public Lab11Window() : base(GameWindowSettings.Default, new NativeWindowSettings
    {
        ClientSize = new Vector2i(700, 500),
        Title = "Lab 11: 2D figures",
        APIVersion = new Version(3, 3),
        Profile = ContextProfile.Compatability,
        Flags = ContextFlags.Default
    })
    {
        VSync = VSyncMode.On;
    }

    private static void CheckError(string action)
    {
        OpenTK.Graphics.OpenGL4.ErrorCode error;
        while ((error = GL.GetError()) != OpenTK.Graphics.OpenGL4.ErrorCode.NoError)
            Console.Error.WriteLine($"{action}: {error}");
    }

    private static void CompileShader(int shader, string source)
    {
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        string log = GL.GetShaderInfoLog(shader);
        if (!string.IsNullOrWhiteSpace(log))
            Console.WriteLine(log);

        GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
        if (success == 0)
            throw new Exception("Ошибка компиляции шейдера.");
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        InitShader();
        InitVbo();

        GL.ClearColor(0f, 0f, 0f, 1f);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnKeyDown(KeyboardKeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Keys.D1) currentColorMode = 0;
        if (e.Key == Keys.D2) currentColorMode = 1;
        if (e.Key == Keys.D3) currentColorMode = 2;
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs args)
    {
        base.OnFramebufferResize(args);
        GL.Viewport(0, 0, args.Width, args.Height);
    }

    protected override void OnUnload()
    {
        GL.DeleteProgram(program);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);
        GL.DeleteBuffer(vbo);
        base.OnUnload();
    }
}
