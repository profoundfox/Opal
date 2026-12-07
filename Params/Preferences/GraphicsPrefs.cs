using Opal.Managers;
using Opal.Geometry;
using Opal.Prefs;
using Microsoft.Xna.Framework;
using System;

namespace Opal
{

  public class GraphicsPrefs : IPrefSection
  {
    private readonly DirtyTracker tracker = new();

    private bool fullscreen;
    public bool Fullscreen
    {
      get => fullscreen;
      set => tracker.Set(ref fullscreen, value);
    }

    private Extent renderSize = new Extent(640, 360);
    public Extent RenderSize
    {
      get => renderSize;
      set => tracker.Set(ref renderSize, value);
    }

    private Color layerColor = Color.CornflowerBlue;
    public Color CanvasColor
    {
      get => layerColor;
      set => tracker.Set(ref layerColor, value);
    }

    private bool mouseVisible = true;
    public bool MouseVisible
    {
      get => mouseVisible;
      set => tracker.Set(ref mouseVisible, value);
    }

    private bool hardwareModeSwitch;
    public bool HardwareModeSwitch
    {
      get => hardwareModeSwitch;
      set => tracker.Set(ref hardwareModeSwitch, value);
    }

    public bool IsDirty => tracker.IsDirty;

    public void Apply()
    {
      Core.Instance.Graphics.IsFullScreen = Fullscreen;

      Core.ProcessedBatch.Projection.Size = RenderSize;
      //Core.ProcessedBatch.CanvasColor = CanvasColor;
      
      Core.Instance.Graphics.HardwareModeSwitch = HardwareModeSwitch;

      Core.Instance.IsMouseVisible = MouseVisible;

      Core.ProcessedBatch.Projection.Transform();
      Core.Instance.Graphics.ApplyChanges();
    }
  }
}
