namespace Light.Easy.Fraud.Domain.Mongo
{
    using System;

    /// <summary>
    /// Will hold information if any of the processes is blocked by some reason.
    /// </summary>
    public class Block
    {
        private static readonly int BlockMinutes = 10;

        private static readonly int BlockTry = 3;

        public static readonly bool AutoBlock = true;

        public int TryCounter { get; set; }

        public DateTime? Unitil { get; set; }

        /// <summary>
        /// Will increment the counter and if suitable (AutoBlock = true) will block the item.
        /// </summary>
        public void Increment()
        {
            this.TryCounter++;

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
            this.Unitil = DateTime.Now.AddMinutes(Block.BlockMinutes);
        }
    }
}
