#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Geometry;
using Opal.Managers;

namespace Opal.Graphics
{
  public class BatchLayer : IRenderLayer
  {
    private List<IRenderUnit> _calls = new();

    private List<RenderBucket> _bucketPool = new();
    private List<RenderBucket> _activeBuckets = new();
  
    private ProjectionScaling _sizedTarget;
    private Rectangle _destination;

    public ProjectionScaling ProjectionScaling { get => _sizedTarget; }

    public BatchLayer(Extent size, Color clearColor, bool preciseScaling, Effect? finalPassEffect)
    {
      _sizedTarget = new ProjectionScaling(size, clearColor, preciseScaling, finalPassEffect);
    }

    public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, BaseRenderer2D renderer)
    {
      _sizedTarget.Start(graphicsDevice);

      Flush(spriteBatch, _calls);
      
      _sizedTarget.End(spriteBatch, graphicsDevice);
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
  }
}
