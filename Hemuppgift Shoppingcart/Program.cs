
class Product
    {
        public string Name;
        public double Price;
        public int Quantity;

        public Product(string name, double price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

class Shoppingcart
{
    private Product[] products;
    private int plats;

    public Shoppingcart()
    {
        products = new Product[0];
        plats = 0;
    }


    public void AddProduct(Product p)
    {


        Product[] newProducts = new Product[plats + 1];
        for (int i = 0; i < plats; i++)
        {
            newProducts[i] = products[i];
        }
        newProducts[plats] = p;
        products = newProducts;
        plats++;
    }

    public double GetTotalPrice()
    {
        double sum = 0;
        for (int i = 0; i < plats; i++)
        {
            for (int x = 0; x < products[i].Quantity; x++)
            {
                sum += products[i].Price;
            }
        }
        return sum;

    }

    public double Rabatt(int rabbat)
    {
        double change = (100.0 - rabbat)/100.0;
        return change * GetTotalPrice();
    }

    public int GetTotalQuantity()
    {
        int n = 0;
        for (int i = 0; i < products.Length; i++)
        {
            n += products[i].Quantity;
        }
        return n;
    }

    public void ClearCart()
    {
        products = new Product[0];
        plats = 0;
    }

    public void FindProduct(string name)
    {
        bool found = false;

        for (int i = 0; i < products.Length; i++)
        {


            if (products[i].Name == name)
            {
                Console.WriteLine($"Found {name}");
                found = true;
                break;
            }
        }

        if (found == false)
        {
            Console.WriteLine($"Did not find {name}");
        }

    }


    class Program
    {
        static void Main(string[] args)
        {
            Shoppingcart cart = new Shoppingcart();

            cart.AddProduct(new Product("Apple", 1, 1));
            cart.AddProduct(new Product("Banan", 1, 2));
            cart.AddProduct(new Product("Appelsin", 1, 3));


            cart.FindProduct("Apple");

            Console.WriteLine("Antal produkter i Shoppingcart: " + cart.GetTotalQuantity());
            Console.WriteLine("Total priset är: " + cart.GetTotalPrice());

            

            Console.Write("Rabbaterat pris: " + cart.Rabatt(50));


            cart.ClearCart();

            Console.WriteLine("\nEfter ClearCart:");
            Console.WriteLine("Antal produkter i Shoppingcart: " + cart.GetTotalQuantity());
            Console.WriteLine("Total priset är: " + cart.GetTotalPrice());

        }
    }
}




