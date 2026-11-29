#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Graphics;

namespace Opal.Managers
{ 
  /// <summary>
  /// The container for <see cref="IRenderLayer"/>s; managing their drawing cycles.
  /// </summary>
  public class BaseRenderer2D : BaseObject 
  {
    private HashSet<int> _usedDepths;
    /// <summary>
    /// Gets the list of <see cref="IRenderLayer"/>s.
    /// </summary>
    public List<IRenderLayer> Layers { get; private set; } 

    /// <summary>
    /// Creates a new <see cref="BaseRenderer2D"/>.
    /// </summary>
    public BaseRenderer2D()
    {
      _usedDepths = new HashSet<int>();
      Layers = new List<IRenderLayer>();
    }
    
    /// <summary>
    /// Adds the inputed <see cref="IRenderLayer"/>, if it isn't already added, to <see cref="Layers"/>.
    /// </summary>
    /// <param name="renderLayer"> The <see cref="IRenderLayer"/> in question </param>.
    public void Add(IRenderLayer renderLayer, int depth)
    {
      if (!Layers.Contains(renderLayer))
      {
        correctDepth(depth, out depth);
        
        renderLayer.Depth = depth;
        Layers.Add(renderLayer);
      }
    }

    /// Removes the inputed <see cref="IRenderLayer"/> from <see cref="Layers">.
    /// </summary>
    /// <param name="renderLayer"> The <see cref="IRenderLayer"/> in question </param>.
    public void Remove(IRenderLayer renderLayer)
    {
      if (Layers.Contains(renderLayer))
      {
        Layers.Remove(renderLayer);
      }
    }
    
    private bool correctDepth(int depth, out int outDepth)
    {
      if (!_usedDepths.Contains(depth))
      {
        _usedDepths.Add(depth);
        outDepth = depth;
        return true;
      }

      depth += 1;
      return correctDepth(depth, out outDepth);
    }
    
    /// <summary>
    /// Loops through <see cref="Layers"/>, and calls their <see cref="IRenderLayer.Draw(SpriteBatch, GraphicsDevice, BaseRenderer2D)"/>.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
      List<IHasProjection> projections = new List<IHasProjection>();

      for (int i = 0; i < Layers.Count; i++)
      {
        var layer = Layers[i];
        if (layer is IHasProjection projectionLayer)
        {
          projectionLayer.Projection.Set(graphicsDevice);
          graphicsDevice.Clear(i == 0 ? Color.Black : Color.Transparent);
          layer.Draw(spriteBatch, graphicsDevice, this);
          projections.Add(projectionLayer);
        }
        else
          layer.Draw(spriteBatch, graphicsDevice, this);
      }

      if (projections.Count == 0)
        return;
      
      graphicsDevice.SetRenderTarget(null);
      graphicsDevice.Clear(Color.Black);

      spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp);
      for (int i = 0; i < projections.Count; i++)
      {
        var p = projections[i];
        p.Projection.Draw(spriteBatch);
        p.Post(spriteBatch, graphicsDevice, this);
      }
      spriteBatch.End();
    }
  }
}
