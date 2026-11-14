using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Opal.Graphics;

namespace Opal.Managers
{
  public class BaseRenderer2D : BaseObject
  {
    public List<IRenderLayer> Layers { get; private set; } 

    public void Add(IRenderLayer renderLayer)
    {
      if (!Layers.Contains(renderLayer))
        Layers.Add(renderLayer);
    }

    public void Remove(IRenderLayer renderLayer)
    {
      if (Layers.Contains(renderLayer))
        Layers.Remove(renderLayer);
    }

    public void Initialize()
    {
      for (int i = 0; i < Layers.Count; i++)
      {
        var layer = Layers[i];
        layer.Initialize();
      }
    }

    public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
      for (int i = 0; i < Layers.Count; i++)
      {
        var layer = Layers[i];
        layer.Draw(spriteBatch, graphicsDevice, this);
      }
    }

  }
  
}
