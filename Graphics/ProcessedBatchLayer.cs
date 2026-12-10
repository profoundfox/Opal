#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal.Geometry;
using Opal.Managers;
using Opal.Runtime;

namespace Opal.Graphics
{
  /// <summary>
  /// A render layer which groups <see cref="SpriteBatch"/> calls together based on shared parameters.
  /// This allows for a more streamlined process; removing the hassle of having to call Start and End.
  /// </summary>
  public class ProcessedBatchLayer : IRenderLayer, IHasProjection 
  {
    private List<IRenderUnit> _calls = new();
    private List<IRenderUnit> _postCalls = new();

    private List<RenderBucket> _bucketPool = new();
    private List<RenderBucket> _activeBuckets = new();
  
    private ProjectionScaling _sizedTarget;

    private BloomFilter _bloomFilter;
    
    private event Action<SpriteBatch, GraphicsDevice, BaseRenderer2D>? _preDraw;
    private event Action<SpriteBatch, GraphicsDevice, BaseRenderer2D>? _onDraw;
    private event Action<SpriteBatch, GraphicsDevice, BaseRenderer2D>? _onPost;

    private Texture2D? _bloom;
    
    private int _depth;

    /// <summary>
    /// Gets the internal <see cref="RenderTarget2D"> that <see cref="IRenderUnit"> are projected to.
    /// </summary>
    public ProjectionScaling Projection { get => _sizedTarget; }

    public int Depth { get => _depth; set => _depth = value; }
    
    /// <summary>
    /// Called before the calls are flushed.
    /// </summary>
    public event Action<SpriteBatch, GraphicsDevice, BaseRenderer2D>? PreDraw
    {
      add => _preDraw += value;
      remove => _onDraw -= value;
    }

    /// <summary>
    /// Called after the calls are flushed.
    /// </summary>
    public event Action<SpriteBatch, GraphicsDevice, BaseRenderer2D>? OnDraw
    {
      add => _onDraw += value;
      remove => _onDraw -= value;
    }
    
    /// <summary>
    /// Called after the calls are post-processed.
    /// </summary>
    public event Action<SpriteBatch, GraphicsDevice, BaseRenderer2D>? OnPost
    {
      add => _onPost += value;
      remove => _onPost -= value;
    }

    /// <summary>
    /// Creates a new <see cref="ProcessedBatchLayer"/> with all parameters inputed.
    /// </summary>
    /// <param name="size"> The size which will be set to the internal <see cref="RenderTarget2D"/>.</param>
    /// <param name="clearColor"> The color which will be used to wipe the screen.</param>
    /// <param name="preciseScaling"> Whether precise pixel-scaling should be used.</param>
    /// <param name="finalPassEffect"> The effect which will be used when drawing the internal <see cref="RenderTarget2D"/>.</param>
    public ProcessedBatchLayer(Extent size, Color clearColor, bool preciseScaling, Effect? finalPassEffect, GraphicsDevice graphicsDevice)
    {
      _sizedTarget = new ProjectionScaling(size, clearColor, preciseScaling);

      _bloomFilter = new BloomFilter();
      _bloomFilter.Load(graphicsDevice, _sizedTarget.Size.Width, _sizedTarget.Size.Height);

      _bloomFilter.BloomThreshold = 0.5f;
      _bloomFilter.BloomStrengthMultiplier = 1f;

      _bloomFilter.BloomPreset = BloomFilter.BloomPresets.Focussed;
    }
    
    /// <summary>
    /// Submits a <see cref="IRenderUnit"> to be drawn.
    /// </summary>
    /// <remarks>
    /// Should be used within a <see cref="IProcess.Process(float)"/>, or the specialised <see cref="ICall.Submit(ProcessedBatchLayer)"/>.
    /// Both of which are called in the exact same way, but split up for organizational purposes.
    /// </remarks>
    public void Submit(IRenderUnit call)
    {
      if (call == null) throw new ArgumentNullException(nameof(call));

      _calls.Add(call);
    }

    /// <summary>
    /// Draws, or more precisely flushes, the <see cref="IRenderUnit"/>.
    /// </summary>
    public void Draw(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, BaseRenderer2D renderer)
    {
      _preDraw?.Invoke(spriteBatch, graphicsDevice, renderer);
      Flush(spriteBatch, _calls);
      _onDraw?.Invoke(spriteBatch, graphicsDevice, renderer);

      //_bloom = _bloomFilter.Draw(_sizedTarget.Internal, _sizedTarget.Size.Width, _sizedTarget.Size.Height);
      Flush(spriteBatch, _postCalls);
      _onPost?.Invoke(spriteBatch, graphicsDevice, renderer);
    }
    
    public void Post(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, BaseRenderer2D renderer)
    {
      //spriteBatch.Draw(_bloom, _sizedTarget.Destination, Color.White);
    }

    /// <summary>
    /// <para>
    ///   Goes through the submitted <see cref="IRenderUnit"/>, and groups them into <see cref="RenderBucket"/>s with identical properties. 
    ///   Afterwards, it goes through the sorted <see cref="IRenderUnit"/> and draws them.
    /// </para>
    /// <para>
    ///   The batches are sorted based on their depth. I was not satisfied with <see cref="SpriteBatch"/>'s default sorting (which is floating values from 0--1). 
    ///   This allows for more flexible formats.
    /// <para>
    /// <para>
    ///   Pools this batch's <see cref="RenderBucket">s, so that if an identical <see cref="RenderBucket"/> appears the next frame, it will be reused. 
    /// </para>
    /// </summary>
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
    
    /// <summary>
    /// Sorts the render buckets based on their depth. I do not have much information on the type of sort, as I did not write this.
    /// </summary>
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
    
    /// <summary>
    /// Draws the <see cref=RenderBucket/>s. 
    /// </summary>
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
