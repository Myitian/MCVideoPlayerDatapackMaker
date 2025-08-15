using System.Runtime.CompilerServices;

namespace MCVideoPlayerDatapackTemplate;
#pragma warning disable IDE0060 // 删除未使用的参数

/// <summary>
/// TextWriter 扩展方法，提供字符串内插支持
/// </summary>
public static class TextWriterExtension
{
    /// <summary>
    /// 使用字符串内插写入到 TextWriter
    /// </summary>
    /// <param name="writer">TextWriter 实例</param>
    /// <param name="handler">字符串内插处理程序</param>
    public static void Write(this TextWriter writer, [InterpolatedStringHandlerArgument("writer")] ref TextWriterInterpolatedStringHandler handler)
    {
        // 处理程序已经在构造和方法调用过程中完成了所有写入操作
    }

    /// <summary>
    /// 使用字符串内插写入行到 TextWriter
    /// </summary>
    /// <param name="writer">TextWriter 实例</param>
    /// <param name="handler">字符串内插处理程序</param>
    public static void WriteLine(this TextWriter writer, [InterpolatedStringHandlerArgument("writer")] ref TextWriterInterpolatedStringHandler handler)
    {
        // 处理程序已经在构造和方法调用过程中完成了所有写入操作
        writer.WriteLine();
    }
}