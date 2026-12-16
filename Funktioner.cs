using System.Numerics;

class Funktioner
{

    public static void Main(string[] args)
    {
        Console.WriteLine(args.Length);
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine(args[i]);
        }


  
        //Funktioner är grupper med instruktioner som har ett namn
        //Deklarera/definera en metod/funktion som heter Test
        int foo = 5;
        string[] bag = { "Voodoo docka", "apple", "flashlight", "knife", "money", "key" };
        string[] sideBag = { "map", "dagger" };

        void Test()
        {
            int x = 10;

            Console.WriteLine("TEST" + x);
            Console.WriteLine(foo);

        }

        void CheckBag()
        {
            for (int i = 0; i < bag.Length; i++)
                Console.Write(bag[i] + " : ");
            Console.WriteLine();
        }

        CheckBag();

        /*         Console.WriteLine("TEST" + x);
                Console.WriteLine(foo); */

        //kalla / anropa / invokera funktionen Test()
        Test();



        //parameter
        void AddToBag(string addedItem, int amount, bool isBackpack)
        {

            string[] inventory;
            if (isBackpack)
                inventory = bag;
            else
                inventory = sideBag;


            string aOrAn = "";
            char f = addedItem[0]; //första bokstaven
            if (amount > 1) //plural
            {
                Console.WriteLine(amount + " " + addedItem + "s" + " was added into your " + GetBagType(isBackpack) + "!!!");
                for (int i = 0; i < amount; i++)
                {
                    Array.Resize(ref inventory, inventory.Length + 1); // ökar index/length med 1 mer
                    inventory[inventory.Length - 1] = addedItem; // lägger in det nya item
                }
            }
            else //singular
            {
                if (f == 'o' || f == 'a' || f == 'i' || f == 'e' || f == 'u') // är det en vokal
                    aOrAn = "an";
                else
                    aOrAn = "a";  // konsonat
                Console.WriteLine(aOrAn + " " + addedItem + " was added into your " + GetBagType(isBackpack) + "!!!");
                Array.Resize(ref inventory, inventory.Length + 1); // ökar index/length med 1 mer
                inventory[inventory.Length - 1] = addedItem; // lägger in det nya item
            }
        }

        AddToBag("chain", 1, true); // argument   "chain"   &   1
        AddToBag("apple", 5, false);
        Console.WriteLine(bag.Length);



        foreach (var item in bag) // över
        {
            Console.WriteLine(item);
        }




        //retunerings värden
        int GetNumberOfItemsInMyBag(bool inBackpack)
        {
            if (inBackpack)
            {
                return bag.Length;
            }
            else
            {
                return sideBag.Length;
            }

        }

        string GetBagType(bool inBackpack)
        {
            // return inBackpack ? "bag" : "sidebag"; //tenerary operator 
            if (inBackpack)
                return "bag";
            else
                return "sidebag";

        }

        Console.WriteLine($"{GetNumberOfItemsInMyBag(false)} items is inside my {GetBagType(false)} ");
        Console.WriteLine($"{GetNumberOfItemsInMyBag(true)} items is inside my {GetBagType(true)} ");

        // vanliga Metoder som ni ska kunna Random.Next()
        int z = 10;
        Random rng = new Random();
        z = rng.Next(100); // 0 till 100
        double chance = rng.NextDouble() * 100;
        if (z < 10)   //0,1,2,3,4,5,6,7,8,9  10% chance att vinna
        {
            Console.WriteLine("you win!!! Big money GULD GUYS :) !!!");
            AddToBag("Guld", rng.Next(3), true);
        }
        else if (10 <= z && z < 30)
        {
            Console.WriteLine("you win!!! silver GUYS :/ !!!");
            AddToBag("Silver", rng.Next(10), true);
        }
        else if (30 <= z && z < 70)
        {
            Console.WriteLine("you win! rocks GUYS :(  VA?");
            AddToBag("rocks", rng.Next(20), true);
        }
        else
        {
            Console.WriteLine("I lost T_T owww my bag got stolen");
            bag = new string[0]; // tommer er bag , blev stulen
            Console.WriteLine(GetNumberOfItemsInMyBag(true) );
        }
        Console.WriteLine(z);
        Console.WriteLine(chance);
        

        // metoder (funktioner i ett object)



    }
}