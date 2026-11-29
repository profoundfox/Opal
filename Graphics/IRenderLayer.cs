using Microsoft.Xna.Framework.Graphics;
using Opal.Managers;

namespace Opal.Graphics
{
  public interface IRenderLayer
  {
    int Depth { get; set; }

    void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, BaseRenderer2D renderer);
  }
}
