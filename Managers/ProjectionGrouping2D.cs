using System.Collections.Generic;
using Opal.Graphics;

namespace Opal.Managers
{
  public class ProjectionGrouping : BaseObject
  {
    public List<IHasProjection> Projections { get; private set; }

    public void Add(IHasProjection projection)
    {
      if (!Projections.Contains(projection))
        Projections.Add(projection);
    }
  }
}
