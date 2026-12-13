using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;

partial class Lab11Window
{
    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        GL.UseProgram(program);
        GL.Uniform1(colorMode, currentColorMode);
        GL.Uniform4(flatColor, new Vector4(1f, 0.65f, 0.1f, 1f));

        GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
        GL.EnableVertexAttribArray(coord);
        GL.EnableVertexAttribArray(vertexColor);
        GL.VertexAttribPointer(coord, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
        GL.VertexAttribPointer(vertexColor, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 2 * sizeof(float));

        GL.DrawArrays(PrimitiveType.Triangles, QuadFirst, QuadCount);
        GL.DrawArrays(PrimitiveType.TriangleFan, FanFirst, FanCount);
        GL.DrawArrays(PrimitiveType.Triangles, PentagonFirst, PentagonCount);

        GL.DisableVertexAttribArray(coord);
        GL.DisableVertexAttribArray(vertexColor);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        GL.UseProgram(0);
        SwapBuffers();
    }
}
