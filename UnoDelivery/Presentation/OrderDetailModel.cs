namespace UnoDelivery.Presentation;

public partial record OrderDetailModel
{
    private readonly INavigator _navigator;

    public OrderDetailModel(INavigator navigator, Order? order = null)
    {
        _navigator = navigator;

        // Use provided order or create sample data
        CurrentOrder = order ?? new Order
        {
            Products = new List<Product>
            {
                new Product { Id = 4, Name = "Waffles", Image = "ms-appx:///Assets/waffles.jpg", Description = "Warm and fluffy waffles topped with your choice of fruit, whipped cream, or maple syrup.", Price = 11, Quantity = 3 },
                new Product { Id = 1, Name = "Pepperoni Pizza", Image = "ms-appx:///Assets/pepperoni.jpg", Description = "A classic pepperoni pizza with a crispy crust and melty cheese.", Price = 12.72, Quantity = 1 },
                new Product { Id = 8, Name = "Soda", Image = "ms-appx:///Assets/soda.jpg", Description = "Drink up! Our delicious soda is the perfect thirst-quencher.", Price = 3, Quantity = 4 },
            }
        };
    }

    public Order CurrentOrder { get; }

    public string StoreName => "maugly";
    public string DeliveryTime => "25 - 30 min";

    public void IncreaseQuantityCommand(Product product)
    {
        if (product != null)
        {
            product.Quantity++;
        }
    }

    public void DecreaseQuantityCommand(Product product)
    {
        if (product != null && product.Quantity > 1)
        {
            product.Quantity--;
        }
    }

    public async Task CheckoutCommand()
    {
        // Navigate to payment page
        await _navigator.NavigateViewModelAsync<PaymentModel>(this);
    }
}
