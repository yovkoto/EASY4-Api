namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Epos.Domain.Model;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class EposFileMG : EntityMG<EposFileMG, EposFile>, IMongoBase, IHasId
    {
        public EposFile Model { get { return (EposFile)this.Data; } }

        public override void Apply<TSource, TTarget>(TSource wrapper, TTarget target)
        {
            if (wrapper is IHasVoid && target is IHasCreator)
            {
            }
        }
    }
}
