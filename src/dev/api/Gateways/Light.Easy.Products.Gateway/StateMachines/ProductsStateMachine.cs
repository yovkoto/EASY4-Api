namespace Light.Easy.Products.Gateway.StateMachines
{
    using Automatonymous;
    using System;

    public class ProductsStateMachine :
        MassTransitStateMachine<Products>
    {
        public Event<IAddBrandProducts> AddProducts { get; }

        public State Available { get; private set; }
        public State Finished { get; private set; }

        public ProductsStateMachine()
        {
            Event(
                () => this.AddProducts,
                x => x.CorrelateById(i => i.Message.ProductsId));

            InstanceState(x => x.CurrentState, this.Available);

            Initially(
                When(this.AddProducts)
                    .Then(x =>
                    {
                        x.Instance.BrandProducts.Add(x.Data.BrandProducts);

                        Console.BackgroundColor = ConsoleColor.Cyan;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine(x.Data.BrandProducts.Name + " was received");

                        Console.WriteLine(x.Instance.BrandProducts.Count);
                    })
                    .If(x => x.Instance.BrandProducts.Count == 5, 
                            x => x.Finalize()
                                .Then(x => Console.WriteLine("FINISHED")))
                );

            SetCompletedWhenFinalized();
        }
    }
}
