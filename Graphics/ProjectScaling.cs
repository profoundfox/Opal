#nullable enable

using System;
using System.Collections.Generic;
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
    private BloomFilter _bloomFilter;

    private event Action<GraphicsDevice>? _preDraw;
    private event Action<SpriteBatch, GraphicsDevice>? _onDraw;

    public event Action<GraphicsDevice>? PreDraw
    {
      add => _preDraw += value;
      remove => _preDraw -= value;
    }

    /// <summary>
    /// Gets or sets the size of the render target.
    /// </summary>
    public Extent Size
    { 
      get => _size; 
      set => _size = value; 
    }
    
    /// <summary>
    /// Gets or sets whether the scaling should be pixel-precise.
    /// </summary>
    public bool PreciseScaling
    { 
      get => _preciseScaling; 
      set => _preciseScaling = value; 
    }
    
    /// <summary>
    /// Gets or sets the color used for wiping the screen.
    /// </summary>
    public Color ClearColor
    { 
      get => _clearColor; 
      set => _clearColor = value;
    }

    /// <summary>
    /// Gets or sets the effect which will be used on top of the render target; affecting the entire projection; this can be null.
    /// </summary>
    public Effect? FinalPassEffect
    {
      get => _finalPassEffect;
      set => _finalPassEffect = value;
    }

    
    /// <summary>
    /// Creates a new <see cref="ProjectionScaling"/> with all parameters inputed.
    /// </summary>
    /// <param name="size"> The size which will be set to the internal <see cref="RenderTarget2D"/>.</param>
    /// <param name="clearColor"> The color which will be used to wipe the screen.</param>
    /// <param name="preciseScaling"> Whether precise pixel-scaling should be used.</param>
    /// <param name="finalPassEffect"> The effect which will be used when drawing the internal <see cref="RenderTarget2D"/>.</param>
    public ProjectionScaling(Extent size, Color clearColor, bool preciseScaling, Effect? finalPassEffect, GraphicsDevice graphicsDevice)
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

      _bloomFilter = new BloomFilter();
      _bloomFilter.Load(graphicsDevice, Size.Width, Size.Height);

      _bloomFilter.BloomPreset = BloomFilter.BloomPresets.SuperWide;
      _bloomFilter.BloomThreshold = 0.1f;
    }

    /// <summary>
    /// Creates a new <see cref="ProjectionScaling"/> without an effect shader.
    /// </summary>
    /// <param name="size"> The size which will be set to the internal <see cref="RenderTarget2D"/>.</param>
    /// <param name="clearColor"> The color which will be used to wipe the screen.</param>
    /// <param name="preciseScaling"> Whether precise pixel-scaling should be used.</param>
    public ProjectionScaling(Extent size, Color clearColor, bool preciseScaling, GraphicsDevice graphicsDevice) 
      : this(size, clearColor, preciseScaling, null, graphicsDevice) { }

    /// <summary>
    /// Creates a new <see cref="ProjectionScaling"/> without an effect shader nor pixel-precise scaling.
    /// </summary>
    /// <param name="size"> The size which will be set to the internal <see cref="RenderTarget2D"/>.</param>
    /// <param name="clearColor"> The color which will be used to wipe the screen.</param>
    public ProjectionScaling(Extent size, Color clearColor, GraphicsDevice graphicsDevice)
      : this(size, clearColor, true, graphicsDevice) { }

    /// <summary>
    /// Creates a new <see cref="ProjectionScaling"/> without an inputed effect shader, pixel-precise scaling nor a inputed clear color.
    /// </summary>
    /// <param name="size"> The size which will be set to the internal <see cref="RenderTarget2D"/>.</param>
    public ProjectionScaling(Extent size, GraphicsDevice graphicsDevice)
      : this(size, Color.CornflowerBlue, graphicsDevice) { }

    /// <summary>
    /// Creates a new <see cref="ProjectionScaling"/> without inputed parameters.
    /// </summary>
    public ProjectionScaling(GraphicsDevice graphicsDevice)
      : this(new Extent(640, 360), graphicsDevice) { }

    
    /// <summary>
    /// Sets the current <see cref="RenderTarget2D"/> to the internal one, and clears the screen with <see cref="ClearColor"/>.
    /// </summary>
    /// <remarks>
    ///   The sprites you wish to draw should come after this, and before calling <see cref="End(SpriteBatch, GraphicsDevice)"/>
    /// </remarks>
    public void Start(GraphicsDevice graphicsDevice)
    {
      graphicsDevice.SetRenderTarget(_renderTarget);
      graphicsDevice.Clear(_clearColor);
    }
      
    /// <summary>
    /// Draws the internal <see cref="RenderTarget2D"/> with the correct scaling from <see cref="Transform"/>.
    /// This ensures that the size of sprites remains consistent across different screen sizes.
    /// </summary>
    /// <remarks>
    /// If a <see cref="FinalPassEffect"/> has been chosen, it will be used here.
    /// </remarks>
    public void End(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
      Texture2D bloom = _bloomFilter.Draw(_renderTarget, Size.Width, Size.Height);

      graphicsDevice.SetRenderTarget(null);
      graphicsDevice.Clear(Color.Black);

      spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, effect: _finalPassEffect);
      spriteBatch.Draw(_renderTarget, _destination, Color.White);
      spriteBatch.Draw(bloom, _destination,Color.White);
      spriteBatch.End();
    }
    
    /// <summary>
    /// Called whenever the screen is resized to ensure that content remains in ratio.
    /// </summary>
    /// <remarks>
    /// If <see cref="PreciseScaling"/> is true, the size will remain as integer values.
    /// </remarks>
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
