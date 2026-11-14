#nullable enable 

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Opal;
using Opal.Geometry;
using Opal.Graphics;
using Opal.Hierarchy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Opal.Managers
{
  public class Canvas2D : BaseObject
  {
    private class RenderBucket
    {
      public int Depth;
      public BatchKey Key;
      public Effect? Effect;
      public List<IRenderUnit> Calls = new List<IRenderUnit>();
    }

    private List<IRenderUnit> _calls = new();

    private List<RenderBucket> _bucketPool = new();
    private List<RenderBucket> _activeBuckets = new();

    internal Extent RenderSize { get; set; } = new Extent(640, 360);
    internal bool IntScaling { get; set; } = true;
    internal Rectangle Destination { get; set; }

    internal Color AmbientColor { get; set; } = Color.White;

    internal Color CanvasColor { get; set; } = Color.CornflowerBlue;

    internal Effect? LightingShader { get; set; }

    internal Effect? PostProcessingShader { get; set; }

    public RenderTarget2D? RenderTarget { get; internal set; }

    public void Initialize()
    {
      var assembly = typeof(Core).Assembly;

      string resourceName = $"Opal.Compiled.Lighting.mgfxo";

      using (Stream? stream = assembly.GetManifestResourceStream(resourceName))
      {
        if (stream == null)
          throw new Exception($"Could not find embedded shader resource: {resourceName}");

        using (MemoryStream ms = new MemoryStream())
        {
          stream.CopyTo(ms);
          byte[] shaderCode = ms.ToArray();

          LightingShader = new Effect(Core.Instance.GraphicsDevice, shaderCode);
        }
      }

      RenderTarget?.Dispose();

      RenderTarget = new RenderTarget2D(
          Core.Instance.GraphicsDevice,
          RenderSize.Width,
          RenderSize.Height,
          false,
          SurfaceFormat.Color,
          DepthFormat.None,
          0,
          RenderTargetUsage.PreserveContents);

      Core.Instance.Window.ClientSizeChanged += (_, _) => UpdateTransform();
      UpdateTransform();
    }

    public void Submit(IRenderUnit call)
    {
      if (call == null) throw new ArgumentNullException(nameof(call));

      _calls.Add(call);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
      var graphicsDevice = Core.Instance.GraphicsDevice;

      graphicsDevice.SetRenderTarget(RenderTarget);
      graphicsDevice.Clear(CanvasColor);
      Flush(spriteBatch, _calls);
      
      graphicsDevice.SetRenderTarget(null);
      graphicsDevice.Clear(Color.Black);

      spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);
      spriteBatch.Draw(RenderTarget, Destination, Color.White);
      spriteBatch.End();
    }

    public void Flush(SpriteBatch spriteBatch, List<IRenderUnit> source)
    {
      if (source.Count == 0)
        return;

      for (int i = 0; i < source.Count; i++)
      {
        var call = source[i];

        RenderBucket? targetBucket = null;

        for (int j = 0; j < _activeBuckets.Count; j++)
        {
          var bucket = _activeBuckets[j];
          if (bucket.Depth == call.Depth &&
              bucket.Key.Equals(call.Key) &&
              ReferenceEquals(bucket.Effect, call.Effect))
          {
            targetBucket = bucket;
            break;
          }
        }

        if (targetBucket == null)
        {
          if (_bucketPool.Count > 0)
          {
            int lastIndex = _bucketPool.Count - 1;
            targetBucket = _bucketPool[lastIndex];
            _bucketPool.RemoveAt(lastIndex);
          }
          else
          {
            targetBucket = new RenderBucket();
          }

          targetBucket.Depth = call.Depth;
          targetBucket.Key = call.Key;
          targetBucket.Effect = call.Effect;
          targetBucket.Calls.Clear();

          _activeBuckets.Add(targetBucket);
        }

        targetBucket.Calls.Add(call);
      }

      _activeBuckets.Sort((a, b) => a.Depth.CompareTo(b.Depth));

      source.Clear();

      for (int b = 0; b < _activeBuckets.Count; b++)
      {
        var bucket = _activeBuckets[b];
        for (int c = 0; c < bucket.Calls.Count; c++)
        {
          source.Add(bucket.Calls[c]);
        }
      }

      Sort(_activeBuckets);

      HandleBuckets(spriteBatch, _activeBuckets);

      for (int i = 0; i < source.Count; i++)
      {
        source[i].Reset();
      }
      source.Clear();

      for (int b = 0; b < _activeBuckets.Count; b++)
      {
        _activeBuckets[b].Calls.Clear();
        _bucketPool.Add(_activeBuckets[b]);
      }
      _activeBuckets.Clear();
    }

    private void Sort(List<RenderBucket> list)
    {
      int count = list.Count;
      for (int i = 1; i < count; i++)
      {
        RenderBucket keyRenderUnit = list[i];
        int j = i - 1;

        while (j >= 0 && list[j].Depth > keyRenderUnit.Depth)
        {
          list[j + 1] = list[j];
          j--;
        }
        list[j + 1] = keyRenderUnit;
      }
    }

    private void HandleBuckets(SpriteBatch spriteBatch, List<RenderBucket> buckets)
    {
      for (int b = 0; b < _activeBuckets.Count; b++)
      {
        var bucket = _activeBuckets[b];
        var key = bucket.Key;

        spriteBatch.Begin(
            key.SortMode,
            key.BlendState,
            key.SamplerState,
            key.DepthStencilState,
            key.RasterizerState,
            bucket.Effect,
            key.Matrix);

        for (int c = 0; c < bucket.Calls.Count; c++)
        {
          bucket.Calls[c].Draw(spriteBatch);
        }

        spriteBatch.End();
      }
    }

    internal void UpdateTransform()
    {
      var pp = Core.Instance.GraphicsDevice.PresentationParameters;

      float scale = Math.Min(
          pp.BackBufferWidth / (float)RenderSize.Width,
          pp.BackBufferHeight / (float)RenderSize.Height);

      if (IntScaling)
        scale = Math.Max(1, MathF.Floor(scale));

      int w = (int)(RenderSize.Width * scale);
      int h = (int)(RenderSize.Height * scale);

      int x = (pp.BackBufferWidth - w) / 2;
      int y = (pp.BackBufferHeight - h) / 2;

      Destination = new Rectangle(x, y, w, h);
    }
  }
}
