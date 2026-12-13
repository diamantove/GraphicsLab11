using OpenTK.Graphics.OpenGL4;

partial class Lab11Window
{
    private const string VertexSource = @"
        #version 330 core
        in vec2 coord;
        in vec3 vertexColor;
        out vec3 color;
        void main() {
            gl_Position = vec4(coord, 0.0, 1.0);
            color = vertexColor;
        }
    ";

    private const string FragmentSource = @"
        #version 330 core
        in vec3 color;
        uniform int colorMode;
        uniform vec4 flatColor;
        out vec4 result;
        void main() {
            if (colorMode == 0)
                result = vec4(0.2, 0.8, 0.3, 1.0);
            else if (colorMode == 1)
                result = flatColor;
            else
                result = vec4(color, 1.0);
        }
    ";

    private void InitShader()
    {
        vertexShader = GL.CreateShader(ShaderType.VertexShader);
        CompileShader(vertexShader, VertexSource);

        fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        CompileShader(fragmentShader, FragmentSource);

        program = GL.CreateProgram();
        GL.AttachShader(program, vertexShader);
        GL.AttachShader(program, fragmentShader);
        GL.LinkProgram(program);

        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0)
            throw new Exception("Ошибка линковки программы: " + GL.GetProgramInfoLog(program));

        coord = GL.GetAttribLocation(program, "coord");
        vertexColor = GL.GetAttribLocation(program, "vertexColor");
        colorMode = GL.GetUniformLocation(program, "colorMode");
        flatColor = GL.GetUniformLocation(program, "flatColor");
    }
}
