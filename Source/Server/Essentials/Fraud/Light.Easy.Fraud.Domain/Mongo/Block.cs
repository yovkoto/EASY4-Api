namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Domain.Common.Context;
    using System;

    /// <summary>
    /// Will hold information if any of the processes is blocked by some reason.
    /// </summary>
    public class Block
    {
        private static int BlockMinutes = 10;

        private static int BlockTry = 3;

        public static readonly bool AutoBlock = true;

        public Block()
        {
            if (ContainerContext.Current.Configuration.Fraud != null)
            {
                if (ContainerContext.Current.Configuration.Fraud.MsisdnBlockTime != 0)
                {
                    Block.BlockMinutes = ContainerContext.Current.Configuration.Fraud.MsisdnBlockTime;
                }

                if (ContainerContext.Current.Configuration.Fraud.BlockTreshold != 0)
                {
                    Block.BlockTry = ContainerContext.Current.Configuration.Fraud.BlockTreshold;
                }
            }
        }

        public int TryCounter { get; set; }

        public DateTime? Unitil { get; set; }

        public DateTime? ResetCounterOn { get; set; }

        /// <summary>
        /// Will increment the counter and if suitable (AutoBlock = true) will block the item.
        /// </summary>
        public void Increment()
        {
            if (this.ResetCounterOn != null && DateTime.UtcNow > this.ResetCounterOn)
            {
                this.TryCounter = 0;
            }

            this.TryCounter++;

            this.ResetCounterOn = DateTime.UtcNow.AddMinutes(10);

            if (this.TryCounter >= Block.BlockTry && Block.AutoBlock)
            {
                this.Start();
            }
        }

        /// <summary>
        /// Will add the default minutes to the Unitl property.
        /// </summary>
        public void Start()
        {
            this.Unitil = DateTime.UtcNow.AddMinutes(Block.BlockMinutes);
        }

        public static int GetMaxTries() => Block.BlockTry;
    }
}
