using Opal.Managers;
#nullable disable

using Opal.Hierarchy;
using Opal.Tools;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Opal.Params
{
  public readonly record struct Material : IProperty<Material>
  {
    public Effect Shader { get; init; }
    public SpriteEffects SpriteEffects { get; init; }

    public bool Visible { get; init; }

    public Color Modulate { get; init; }
    public Color SelfModulate { get; init; }

    public bool Separated { get; init; }
    public bool Post { get; init; }

    public static readonly Material Identity =
        new(true, Color.White, Color.White, null, SpriteEffects.None, false, false);

    public Material(bool visible, Color modulate, Color selfModulate, Effect shader, SpriteEffects spriteEffects, bool separated, bool post)
    {
      Visible = visible;
      SelfModulate = selfModulate;
      Modulate = modulate;
      Shader = shader;
      SpriteEffects = spriteEffects;
      Separated = separated;
      Post = post;
    }

    public static Material Combine(in Material parent, in Material child)
    {
      return new Material(
          parent.Visible && child.Visible,
          child.Modulate,
          ColorExtension.Multiply(parent.SelfModulate, child.SelfModulate),
          child.Shader ?? parent.Shader,
          child.SpriteEffects,
          child.Separated,
          child.Post
      );
    }
  }
}
