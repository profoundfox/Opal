using Opal.Managers;
using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Graphics;
using Opal.Params;
using Opal.Hierarchy;

namespace Opal.Tools
{
  public static class GraphicsE
  {
    public static TextureRegion CreateCircle(int radius)
    {
      int diameter = radius * 2;
      Texture2D texture = new Texture2D(Core.Instance.GraphicsDevice, diameter, diameter);
      Color[] data = new Color[diameter * diameter];

      for (int y = 0; y < diameter; y++)
      {
        for (int x = 0; x < diameter; x++)
        {
          int index = x + y * diameter;
          Vector2 pos = new Vector2(x - radius, y - radius);

          if (pos.Length() <= radius)
            data[index] = Color.White;
          else
            data[index] = Color.Transparent;
        }
      }

      texture.SetData(data);
      return new TextureRegion(texture, 0, 0, diameter, diameter);
    }

    public static TextureRenderUnit Line(Vector2 start, Vector2 end, int thickness)
    {
      Vector2 edge = end - start;

      float angle = MathF.Atan2(edge.Y, edge.X);
      float length = edge.Length();

      var call = new TextureRenderUnit
      {
        Texture = Core.Resources.Pixel,
        Params = RenderUnitParams.Identity with
        {
          Position = start,
          Rotation = angle,
          Scale = new Vector2(length, thickness),
        },
      };

      return call;
    }
  }
}
