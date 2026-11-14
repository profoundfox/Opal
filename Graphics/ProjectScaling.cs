#nullable enable

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Geometry;

namespace Opal.Graphics
{
  public class ProjectionScaling : BaseObject
  {
    private RenderTarget2D _renderTarget;
    private Rectangle _destination;

    private Extent _size;
    private bool _preciseScaling;
    private Color _clearColor;
    private Effect? _finalPassEffect;

    public Extent Size
    { 
      get => _size; 
      set => _size = value; 
    }

    public bool PreciseScaling
    { 
      get => _preciseScaling; 
      set => _preciseScaling = value; 
    }

    public Color ClearColor
    { 
      get => _clearColor; 
      set => _clearColor = value;
    }

    public Effect? FinalPassEffect
    {
      get => _finalPassEffect;
      set => _finalPassEffect = value;
    }

    public ProjectionScaling(Extent size, Color clearColor, bool preciseScaling, Effect? finalPassEffect)
    {
      _size = size;
      _clearColor = clearColor;
      _preciseScaling = preciseScaling;
      _finalPassEffect = finalPassEffect;

      _renderTarget?.Dispose();

      _renderTarget = new RenderTarget2D(
          Core.Instance.GraphicsDevice,
          _size.Width,
          _size.Height,
          false,
          SurfaceFormat.Color,
          DepthFormat.None,
          0,
          RenderTargetUsage.PreserveContents);

      Core.Instance.Window.ClientSizeChanged += (_, _) => Transform();
      Transform();
    }

    public ProjectionScaling(Extent size, Color clearColor, bool preciseScaling) 
      : this(size, clearColor, preciseScaling, null) { }

    public ProjectionScaling(Extent size, Color clearColor)
      : this(size, clearColor, true) { }

    public ProjectionScaling(Extent size)
      : this(size, Color.CornflowerBlue) { }

    public ProjectionScaling()
      : this(new Extent(640, 360)) { }


    public void Start(GraphicsDevice graphicsDevice)
    {
      graphicsDevice.SetRenderTarget(_renderTarget);
      graphicsDevice.Clear(_clearColor);
    }

    public void End(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
      graphicsDevice.SetRenderTarget(null);
      graphicsDevice.Clear(Color.Black);

      spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, effect: _finalPassEffect);
      spriteBatch.Draw(_renderTarget, _destination, Color.White);
      spriteBatch.End();
    }

    public void Transform()
    {
      var pp = Core.Instance.GraphicsDevice.PresentationParameters;

      float scale = Math.Min(
          pp.BackBufferWidth / (float)_size.Width,
          pp.BackBufferHeight / (float)_size.Height);

      if (_preciseScaling)
        scale = Math.Max(1, MathF.Floor(scale));

      int w = (int)(_size.Width * scale);
      int h = (int)(_size.Height * scale);

      int x = (pp.BackBufferWidth - w) / 2;
      int y = (pp.BackBufferHeight - h) / 2;

      _destination = new Rectangle(x, y, w, h);
    }

  }
}
