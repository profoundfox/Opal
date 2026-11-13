#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Geometry;
using Opal.Managers;

namespace Opal.Graphics
{
  public class MainCanvasLayer
  {
    public RenderTarget2D RenderTarget { get; set; }
    public RenderTarget2D LightRenderTarget { get; set; }

    public List<IDrawCall> Calls { get; set; }
    public List<IDrawCall> LightCalls { get; set; }

    public Effect? LightingShader { get; set; }

    public Color CanvasColor { get; set; }
    public Color AmbientColor { get; set; }

    public Extent Size { get; set; }

    public Rectangle Destination { get; set; }

    public MainCanvasLayer(Extent size)
    {
      Calls = new List<IDrawCall>();
      LightCalls = new List<IDrawCall>();

      RenderTarget = new RenderTarget2D(
          Core.Instance.GraphicsDevice,
          size.Width,
          size.Height,
          false,
          SurfaceFormat.Color,
          DepthFormat.None,
          0,
          RenderTargetUsage.PreserveContents);

      LightRenderTarget = new RenderTarget2D(
          Core.Instance.GraphicsDevice,
          size.Width,
          size.Height,
          false,
          SurfaceFormat.Color,
          DepthFormat.None,
          0,
          RenderTargetUsage.PreserveContents);

      Core.Instance.Window.ClientSizeChanged += (_, _) => UpdateTransform();
      UpdateTransform();
    }

    public void Draw(SpriteBatch sb, Canvas2D canvas)
    {
      if (LightingShader == null) throw new Exception("LightingShader is null.");

      Core.Instance.GraphicsDevice.SetRenderTarget(RenderTarget);
      Core.Instance.GraphicsDevice.Clear(CanvasColor);
      canvas.Flush(sb, Calls);

      Core.Instance.GraphicsDevice.SetRenderTarget(LightRenderTarget);
      Core.Instance.GraphicsDevice.Clear(AmbientColor);
      canvas.Flush(sb, LightCalls);

      Core.Instance.GraphicsDevice.SetRenderTarget(RenderTarget);

      LightingShader.Parameters["MaskTexture"].SetValue(LightRenderTarget);
      sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, effect: LightingShader);
      sb.Draw(RenderTarget, Vector2.Zero, Color.White);
      sb.End();

      Core.Instance.GraphicsDevice.SetRenderTarget(null);
      Core.Instance.GraphicsDevice.Clear(Color.Black);

      sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);
      sb.Draw(RenderTarget, Destination, Color.White);
      sb.End();
    }

    internal void UpdateTransform()
    {
      var pp = Core.Instance.GraphicsDevice.PresentationParameters;

      float scale = Math.Min(
          pp.BackBufferWidth / (float)Size.Width,
          pp.BackBufferHeight / (float)Size.Height);

      scale = Math.Max(1, MathF.Floor(scale));

      int w = (int)(Size.Width * scale);
      int h = (int)(Size.Height * scale);

      int x = (pp.BackBufferWidth - w) / 2;
      int y = (pp.BackBufferHeight - h) / 2;

      Destination = new Rectangle(x, y, w, h);
    }
  }
}
