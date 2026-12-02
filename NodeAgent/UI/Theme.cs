using Spectre.Console;

namespace NodeAgent.UI;

/// <summary>Central industrial console color palette.</summary>
public static class Theme
{
    public static readonly Color Background = new(11, 13, 16);
    public static readonly Color Surface = new(20, 24, 30);
    public static readonly Color Border = new(37, 43, 51);
    public static readonly Color Primary = new(255, 157, 66);
    public static readonly Color Success = new(57, 217, 138);
    public static readonly Color Warning = new(255, 200, 87);
    public static readonly Color Error = new(255, 92, 92);
    public static readonly Color Text = new(232, 237, 242);
    public static readonly Color Muted = new(119, 129, 142);
}
