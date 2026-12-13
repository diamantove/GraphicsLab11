using OpenTK.Graphics.OpenGL4;

partial class Lab11Window
{
    private const int QuadFirst = 0;
    private const int QuadCount = 6;
    private const int FanFirst = 6;
    private const int FanCount = 7;
    private const int PentagonFirst = 13;
    private const int PentagonCount = 15;

    private void InitVbo()
    {
        float[] vertices =
        {
            // Четырехугольник: два треугольника.
            -0.88f, 0.22f, 1f, 0f, 0f,  -0.48f, 0.22f, 1f, 0f, 0f,  -0.48f, -0.22f, 1f, 0f, 0f,
            -0.88f, 0.22f, 1f, 0f, 0f,  -0.48f, -0.22f, 1f, 0f, 0f,  -0.88f, -0.22f, 1f, 0f, 0f,

            // Веер: центральная точка, лучи к дуге и повтор первой точки дуги.
            -0.20f, 0f, 0f, 1f, 0f,   0.18f, 0.28f, 0f, 1f, 0f,   0.28f, 0.14f, 0f, 1f, 0f,
             0.32f, 0.00f, 0f, 1f, 0f,   0.28f, -0.14f, 0f, 1f, 0f,   0.18f, -0.28f, 0f, 1f, 0f,
             0.18f, 0.28f, 0f, 1f, 0f,

            // Правильный пятиугольник: пять треугольников вокруг центра.
             0.65f, 0f, 0f, 0f, 1f,  0.65f, 0.25f, 1f, 0.5f, 0f,  0.89f, 0.08f, 1f, 0.5f, 0f,
             0.65f, 0f, 0f, 0f, 1f,  0.89f, 0.08f, 1f, 0.5f, 0f,  0.80f, -0.20f, 1f, 0.5f, 0f,
             0.65f, 0f, 0f, 0f, 1f,  0.80f, -0.20f, 1f, 0.5f, 0f,  0.50f, -0.20f, 1f, 0.5f, 0f,
             0.65f, 0f, 0f, 0f, 1f,  0.50f, -0.20f, 1f, 0.5f, 0f,  0.41f, 0.08f, 1f, 0.5f, 0f,
             0.65f, 0f, 0f, 0f, 1f,  0.41f, 0.08f, 1f, 0.5f, 0f,  0.65f, 0.25f, 1f, 0.5f, 0f
        };

        vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }
}
