using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Opal.Managers;

namespace Opal.Graphics
{
  public interface IHasProjection
  {
    ProjectionScaling Projection { get; }

    void Post(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, BaseRenderer2D renderer);
  }
}
