using Opal.Managers;
#nullable disable

using Opal.Tools;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Graphics;
using Opal.Params;

namespace Opal.Hierarchy
{
  public class AnimatedSprite2D : Node2D
  {
    private int _currentFrame = 0;
    private TimeSpan _elapsed = TimeSpan.Zero;
    private bool _finished = false;

    [Export]
    public Dictionary<string, FrameAnimation> Atlas { get; set; } = new Dictionary<string, FrameAnimation>();
    [Export]
    public FrameAnimation CurrentAnimation { get; private set; }
    [Export]
    public bool IsLooping { get; set; } = false;

    [Export]
    public bool IsFinished => _finished;

    [Export]
    public TextureRegion CurrentFrame => CurrentAnimation?.Frames[_currentFrame];

    public Vector2? Origin = null;

    public AnimatedSprite2D() { }

    public void PlayAnimation(string name, bool isLooping = false)
    {
      if (!Atlas.TryGetValue(name, out FrameAnimation target))
        return;

      if (CurrentAnimation != target || _finished)
      {
        CurrentAnimation = target;
        _currentFrame = 0;
        _elapsed = TimeSpan.Zero;
        _finished = false;
        IsLooping = isLooping;
      }
    }

    public void PlayAnimation(FrameAnimation animation, bool isLooping = false)
    {
      if (animation == null)
        return;

      if (CurrentAnimation != animation || _finished)
      {
        CurrentAnimation = animation;
        _currentFrame = 0;
        _elapsed = TimeSpan.Zero;
        _finished = false;
        IsLooping = isLooping;
      }
    }

    public void StopAnimation()
    {
      _finished = true;
    }

    public void ResetAnimation()
    {
      _finished = false;
      _currentFrame = 0;
      _elapsed = TimeSpan.Zero;
    }

    public override void _Process(float delta)
    {
      base._Process(delta);

      if (_finished || CurrentAnimation == null)
        return;

      _elapsed += Core.Time.GetContext().FrameDelta;

      while (_elapsed >= CurrentAnimation.Delay)
      {
        _elapsed -= CurrentAnimation.Delay;
        _currentFrame++;

        if (_currentFrame >= CurrentAnimation.Frames.Count)
        {
          if (IsLooping)
          {
            _currentFrame = 0;
          }
          else
          {
            _currentFrame = CurrentAnimation.Frames.Count - 1;
            _finished = true;
            break;
          }
        }
      }
    }

    public override void _Submit(ProcessedBatchLayer layer)
    {
      base._Submit(layer);

      if (CurrentAnimation == null || Material.Global.Visible == false)
        return;

      Vector2 pos = Rounded ? Vector2.Floor(Transform.Global.Position) : Transform.Global.Position;
      Vector2 scale = Rounded ? Vector2.Floor(Transform.Global.Scale) : Transform.Global.Scale;
      
      var call = ObjectPool<TextureRenderUnit>.Get();

      call.Texture = CurrentFrame;

      call.Params = RenderUnitParams.Identity with
      {
        Position = pos,
        Color = Material.Global.Modulate,
        Rotation = Transform.Global.Rotation,
        Origin = this.Origin == null ? new Vector2(CurrentFrame.Width / 2, CurrentFrame.Height / 2) : (Vector2)this.Origin,
        Scale = scale,
        Effects = Material.Global.SpriteEffects,
      };

      call.Key = BatchKey.Default with
      {
        Matrix = Seperated ? null : Core.Token.Get<Camera2D>()?.GetTransform()
      };

      call.Depth = Ordering.Global.Depth;
      call.Effect = Material.Global.Shader;

      Core.ProcessedBatch.Submit(call);
    }
  }
}
