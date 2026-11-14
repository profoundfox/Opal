using Opal.Managers;
#nullable disable

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Params;
using Opal.Tools;

namespace Opal.Graphics
{
  public sealed class FontRenderUnit : Layered, IRenderUnit, IPoolable
  {
    public int Index { get; set; }

    public IFont Font { get; set; }
    public string Text { get; set; }

    public Effect Effect { get; set; }

    public RenderUnitParams Params { get; set; } = RenderUnitParams.Identity;

    public BatchKey Key { get; set; } = BatchKey.Default;

    public void Draw(SpriteBatch sb)
    {
      if (Font == null || string.IsNullOrEmpty(Text))
        return;

      Font.DrawString(
          sb,
          Text,
          Params.Position,
          Params.Color,
          Params.Rotation,
          Params.Origin,
          Params.Scale,
          Params.Effects,
          InternalDepth
      );
    }

    public void Reset()
    {
      Font = null;
      Text = null;
      Effect = null;
      Params = RenderUnitParams.Identity;
      Key = BatchKey.Default;
      Depth = 0;

      ObjectPool<FontRenderUnit>.Return(this);
    }

  }
}
