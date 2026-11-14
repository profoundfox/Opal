#nullable enable

using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Opal.Graphics
{
  public class RenderBucket
  {
    public int Depth;
    public BatchKey Key;
    public Effect? Effect;
    public List<IRenderUnit> Calls = new List<IRenderUnit>();
  }
}
