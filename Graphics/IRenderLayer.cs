using Microsoft.Xna.Framework.Graphics;
using Opal.Managers;

namespace Opal.Graphics
{
  public interface IRenderLayer
  {
    void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, BaseRenderer2D renderer);
  }
}
