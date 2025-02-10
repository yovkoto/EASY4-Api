namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.ContractSummary.Domain;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using static Light.Easy.Domain.Common.Constants;

    public class ConditionMapper
    {
        private List<Condition> Conditions { get; set; }

        private CsOrder order;
        private IOsfBasketService basket;

        public ConditionMapper(
            IOsfBasketService basket,
            CsOrder order,
            HashSet<OsfPropertyMap> source)
        {
            this.order = order;
            this.basket = basket;

            var all = source.Where(x => x.IsCondition && !x.ParentId.HasValue).ToList();

            this.Conditions = new List<Condition>();

            foreach (var a in all)
            {
                var c = new Condition() { Main = a };

                this.PrepareCondition(c, source);

                this.Conditions.Add(c);
            }
        }

        public void Run(Action<OsfPropertyMap> apply)
        {
            foreach (var c in this.Conditions)
            {
                var next = this.GetActions(c);

                if (next != null && next is List<OsfPropertyMap>)
                {
                    var list = next as List<OsfPropertyMap>;

                    foreach (var l in list)
                    {
                        apply(l);
                    }
                }
            }
        }

        /// <summary>
        /// will deliver the children of the deepest condition in the condition tree
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        /// <exception cref="EasyException"></exception>
        private object GetActions(Condition condition)
        {
            if (condition == null || condition.Main == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(condition.Main.SourceId) && condition.Main.ContractSummaryType != EOsfContractSummaryType.ConditionGroup)
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfConditionalMapMissingSource);
            }

            System.Diagnostics.Trace.WriteLine("Condition path: " + (condition.Main != null ? condition.Main.Id.ToString() : "{null}"));

            if (condition.TruePart == null && condition.FalsePart == null)
            {
                System.Diagnostics.Trace.WriteLine("CM selected condition: " + (condition.Main != null ? condition.Main.Id.ToString() : "{null}"));
                return condition.Children;
            }

            var sa = condition.Main.SourceId.Split(Defaults.DefaultListSeparator[0]);

            if (condition.Main.ContractSummaryType == EOsfContractSummaryType.ConditionGroup)
            {
                return condition.Children;
            }
            else
            {
                if (this.CheckCondition(condition))
                {
                    if (condition.TruePart != null)
                    {
                        return this.GetActions(condition.TruePart);
                    }
                }
            }

            return this.GetActions(condition.FalsePart);
        }

        private bool CheckCondition(Condition condition)
        {
            var result = this.CheckConditionSimple(condition);

            // has linked conditions
            if (condition.Links != null)
            {
                foreach (var l in condition.Links)
                {
                    var temp = this.CheckConditionSimple(l);

                    // link type is OR so first true is master
                    if (l.Main.LogicalLinkType == ELogicalLinkType.Or && temp)
                    {
                        return true;
                    }

                    // link type is AND so first false is master
                    else if (l.Main.LogicalLinkType == ELogicalLinkType.And && !temp)
                    {
                        return false;
                    }
                }
            }

            // fallback default output from condition itself
            return result;
        }

        private bool CheckConditionSimple(Condition condition)
        {
            var sa = condition.Main.SourceId.Split(Defaults.DefaultListSeparator[0]);

            if (condition.Main.ContractSummaryType == EOsfContractSummaryType.ConditionActivationType)
            {
                if (sa.Contains(((int)this.order.ActivationType).ToString()))
                {
                    return true;
                }
            }
            else if (condition.Main.ContractSummaryType == EOsfContractSummaryType.ConditionBusinessCase)
            {
                if (sa.Contains(((int)this.order.BusinessCase).ToString()))
                {
                    return true;
                }
            }
            else if (condition.Main.ContractSummaryType == EOsfContractSummaryType.ConditionInBasket)
            {
                foreach (var s in sa)
                {
                    var p = this.order.Selection.HasItem(s);

                    // product is in order so condition=true
                    if (p != null)
                    {
                        return true;
                    }
                }
            }
            else if (condition.Main.ContractSummaryType == EOsfContractSummaryType.ConditionInInventory)
            {
                foreach (var s in sa)
                {
                    var p = this.basket.SearchInventory(s, true);

                    // product is in inventory of installedbase so condition=true
                    if (p != null)
                    {
                        return true;
                    }
                }
            }
            else if (condition.Main.ContractSummaryType == EOsfContractSummaryType.ConditionOrderTag)
            {
                if (this.order.Tags != null && this.order.Tags.ContainsAny(sa.ToList()))
                {
                    return true;
                }
            }

            return false;
        }

        private void PrepareCondition(Condition container, HashSet<OsfPropertyMap> source)
        {
            var mt = source.Where(x => x.IsCondition && !x.Linked && x.ParentId.HasValue && x.ParentId.Value == container.Main.Id && x.TargetBoolean).FirstOrDefault();

            if (mt != null)
            {
                container.TruePart = new Condition() { Main = mt };

                this.PrepareCondition(container.TruePart, source);
            }

            var mf = source.Where(x => x.IsCondition && !x.Linked && x.ParentId.HasValue && x.ParentId.Value == container.Main.Id && !x.TargetBoolean).FirstOrDefault();

            if (mf != null)
            {
                container.FalsePart = new Condition() { Main = mf };

                this.PrepareCondition(container.FalsePart, source);
            }

            container.Links = source.Where(x => x.IsCondition && x.Linked && x.ParentId.HasValue && x.ParentId.Value == container.Main.Id)
                .Select(x => new Condition() { Main = x })
                .ToList();

            container.Children = source.Where(x => !x.IsCondition && x.ParentId.HasValue && x.ParentId.Value == container.Main.Id).ToList();
        }

        public List<int> MapsWithConditions
        {
            get
            {
                List<int> res = new List<int>();

                foreach (var x in this.Conditions)
                {
                    this.GetIds(res, x);
                }

                return res;
            }
        }

        private void GetIds(List<int> target, Condition x)
        {
            target.Add(x.Main.Id);

            if (x.TruePart != null)
            {
                this.GetIds(target, x.TruePart);
            }

            if (x.FalsePart != null)
            {
                this.GetIds(target, x.FalsePart);
            }

            if (x.Children != null)
            {
                target.AddRange(x.Children.Select(x => x.Id).ToList());
            }
        }
    }

    public class Condition
    {
        public OsfPropertyMap Main { get; set; }

        public Condition TruePart { get; set; }

        public Condition FalsePart { get; set; }

        public List<OsfPropertyMap> Children { get; set; }

        public List<Condition> Links { get; set; }
    }
}
