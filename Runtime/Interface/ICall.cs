using Opal.Graphics;
using Opal.Managers;

namespace Opal.Runtime
{
  public interface ICall
  {
    /// <summary>
    /// The 'production' function for submitting calls to the current layer.
    /// </summary>
    /// <remarks>
    /// For production functions you need to call <c>base._Submit(layer)</c>;
    /// a rule of thumb for production functions vs. regular ones is whether it will be inherited by others, if yes – use this.
    /// </remarks>
    /// <param name="layer">The current layer, it it is advised to use this rather than <see cref="Core.ProcessedBatch"/>.</param> 
    void _Submit(ProcessedBatchLayer layer);
    
    /// <summary>
    /// The 'regular' function for submitting calls to the current layer.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In opposition to production functions, you do not need to call <c>base.Submit(layer)</c> – it is intended for classes that do not have children (e.g a player).
    /// </para>
    /// <para>
    /// Note that if you plan to create a system of classes working together (with inheritance), use instead <see cref="_Submit(ProcessedBatchLayer)"/>.
    /// </para>
    /// </remarks>
    /// <param name="layer">The current layer, it it is advised to use this rather than <see cref="Core.ProcessedBatch"/>.</param> 
    void Submit(ProcessedBatchLayer layer);
  }
}
