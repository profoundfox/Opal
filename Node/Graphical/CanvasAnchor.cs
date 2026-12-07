using Opal.Managers;
using Opal.Params;
using Microsoft.Xna.Framework;
using Opal.Graphics;

namespace Opal.Hierarchy
{
  ///<summary>
  /// A node that acts as an 'anchor' for <see cref="ProcessedBatchLayer"/>, this is not in an orientation sense – more so configuration of it.
  ///</summary>
  ///<remarks>
  /// Acts as an interface for the layer' parameters, such as the ambient color, sky-box, etc.
  ///</remarks>
  public class CanvasAnchor : Node
  {
    ///<summary>
    ///
    ///</summary>
    public ProcessedBatchLayer Layer { get; private set; }

    ///<summary>
    /// The color of the 'background', in the sense that where there is nothingness, this color appears.
    ///</summary>
    [Export]
    public Color BackBufferColor { get; set; }

    public override void _EnterTree()
    {
      base._EnterTree();
    }

    public override void _Submit(ProcessedBatchLayer layer)
    {
      Layer = layer;
      Layer.Projection.ClearColor = BackBufferColor;
    }

    public override void _ExitTree()
    {
      BackBufferColor = Color.CornflowerBlue;
      Layer = null;

      base._ExitTree();
    }
  }
}
