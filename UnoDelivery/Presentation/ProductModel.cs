namespace UnoDelivery.Presentation;

public partial record ProductModel
{
    private readonly INavigator _navigator;

    public ProductModel(INavigator navigator, Product? product = null)
    {
        _navigator = navigator;

        CurrentProduct = product ?? new Product
        {
            Id = 7,
            Name = "Hamburger",
            Image = "ms-appx:///Assets/hamburguer.jpg",
            Description = "Enjoy a delicious hamburger made with fresh, ground beef and topped with your choice of condiments.",
            Price = 20
        };

        LoadOptions();
    }

    public Product CurrentProduct { get; }
    public List<OptionsGroup> Options { get; private set; } = new();

    public IState<int> Quantity => State<int>.Value(this, () => 1);

    public string TotalPrice
    {
        get
        {
            var basePrice = CurrentProduct.Price;
            var optionsPrice = AllOptions.Where(o => o.IsSelected).Sum(o => o.Price);
            var total = (basePrice + optionsPrice) * _quantity;
            return $"${total:F2}";
        }
    }

    private int _quantity = 1;
    private List<BaseOptionsItem> AllOptions { get; set; } = new();
    private List<Ingredient> Ingredients { get; set; } = new();
    private List<Extra> Extras { get; set; } = new();

    private void LoadOptions()
    {
        LoadIngredients();
        LoadExtras();

        // Group all options by GroupName using OptionsGroup
        var grouped = from o in AllOptions
                      group o by o.GroupName into groups
                      select new OptionsGroup(groups.Key, groups.ToList());

        Options = new List<OptionsGroup>(grouped);
    }

    private void LoadIngredients()
    {
        Ingredients = new List<Ingredient>
        {
            new Ingredient { Name = "Pickles", IsSelected = true },
            new Ingredient { Name = "Onion", IsSelected = true },
            new Ingredient { Name = "Lettuce", IsSelected = true },
            new Ingredient { Name = "Ketchup", IsSelected = true },
            new Ingredient { Name = "Mustard", IsSelected = true },
        };

        foreach (var ingredient in Ingredients)
        {
            ingredient.GroupName = "Ingredients";
            ingredient.Rule = EnumRule.None;
            AllOptions.Add(ingredient);
        }
    }

    private void LoadExtras()
    {
        Extras = new List<Extra>
        {
            new Extra
            {
                Options = new List<Models.Option>
                {
                    new Models.Option
                    {
                        Name = "Extras",
                        Suboptions = new List<Suboption>
                        {
                            new Suboption { Name = "French fries", Rule = EnumRule.Min0_Max1, Price = 3.50 }
                        }
                    },
                    new Models.Option
                    {
                        Name = "Sodas",
                        Suboptions = new List<Suboption>
                        {
                            new Suboption { Name = "Coke", Rule = EnumRule.Min0_Max1, Price = 2.00 },
                            new Suboption { Name = "Fanta", Rule = EnumRule.Min0_Max1, Price = 2.00 },
                        }
                    },
                    new Models.Option
                    {
                        Name = "Dressing",
                        Suboptions = new List<Suboption>
                        {
                            new Suboption { Name = "Ranch", Rule = EnumRule.Max, Price = 0.50 },
                            new Suboption { Name = "Italian", Rule = EnumRule.Max, Price = 0.50 },
                        }
                    },
                }
            }
        };

        foreach (var extra in Extras)
        {
            foreach (var option in extra.Options)
            {
                foreach (var suboption in option.Suboptions)
                {
                    suboption.GroupName = option.Name;
                    if (option.Min == 0 && option.Max == 1)
                    {
                        suboption.Rule = EnumRule.Min0_Max1;
                    }
                    else if (option.Min == 1 && option.Max == 1)
                    {
                        suboption.Rule = EnumRule.Min1_Max1;
                    }
                    else if (option.Max > 1)
                    {
                        suboption.Rule = EnumRule.Max;
                    }
                    AllOptions.Add(suboption);
                }
            }
        }
    }

    public void DecreaseQuantityCommand()
    {
        if (_quantity > 1)
        {
            _quantity--;
        }
    }

    public void IncreaseQuantityCommand()
    {
        _quantity++;
    }

    public async Task AddToCartCommand()
    {
        // Navigate back after adding to cart
        await _navigator.NavigateBackAsync(this);
    }
}
