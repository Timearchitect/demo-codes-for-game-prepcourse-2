class Objects
{
    public static void Main()
    {


        // potions , keyitems , consumables , collectables
        Random rng = new();
        int age = 34;

        float intresst = 0.5f;

        string[] bag = { "pots", "knife", "lanturn" };
        string knifeImage = @"⡅⢢⢄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠃⠈⠀⠁⠢⢀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠘⡀⠡⠀⠀⠀⠉⠢⢄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠑⡄⠠⠠⡀⠀⠀⠀⠉⠢⢄⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠈⠢⡈⠢⣀⠀⠀⠀⠀⠀⠈⠑⠤⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠈⠳⢤⡑⠠⡀⠀⠀⠀⠀⠀⠈⠓⢤⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠈⠒⢄⠑⠢⣀⠀⠀⠀⠀⢀⡬⠓⠠⢄⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠢⢄⡁⠢⣀⢰⣏⠀⠀⢀⣤⠉⠂⢄⡀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠒⠴⠛⠳⣕⠢⡈⠉⠀⠀⠀⠉⠲⣄⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠙⠮⡂⢄⠀⠀⠰⠶⠀⠙⣦
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠳⣅⡂⢄⡀⡴⠉⢸
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⠶⢬⣡⡴⠉";


        Item hppot = new Item("Large health potion", 50, 0);
        Item mppot = new Item("Large Mana potion", 80, 0);
        Item dagger = new Item("Fruitknife", 45, 30, knifeImage);
        //datatyp/class  namn    =   instansiera ett object
        Item genericItem = new Item();
        Item[] inventory = { hppot, mppot, dagger, genericItem }; // 2 items

        /* hppot.name = "Large health potion";
        hppot.price = 50;
        mppot.name = "Large Mana potion";
        mppot.price = 80;
        dagger.name ="Fruitknife";
        dagger.price = 45;
        dagger.damage = 30; */


        hppot.SetKeyItem();  // denna är en key Item ? kanske?
        Console.WriteLine(age);
        for (int i = 0; i < inventory.Length; i++)
            inventory[i].GetInfo();

        Console.WriteLine(dagger.GetSoldValue() + "g is the " + dagger.name + "s selling price !!");
        /* hppot.GetInfo(); // Large health potion : 50g
        mppot.GetInfo(); // Large health potion : 50g */



        Weapon gun = new Weapon(); // samma som förkortningen new();
        gun.damage = 100; //ändrar damage i efterhand till 100 i gun

        Console.WriteLine(gun.damage);


        GetInfo();       //funktion
        gun.GetType();   //metoden har punkt .

        void GetInfo()
        {

        }
    }

    public class Weapon //mallen för ett WQeapon object
    {
        public int damage = 20; //default damage nummber  // fält / field variabel för objectet


        public Weapon() // method som är speciell den skapar objectet / insansiera
        {

        }
        public void GetInfo() //method = funktion i ett object/class
        {

        }
    }

    public class Item // template /mall på ett object den existerar inte i programmet än
    { // TODO fix this item soon programmers
        public string name = "[genericItem]";
        public string img =
     @",==.
|--|
|__|
    ";
        public int price = 0;

        public int wornLvl = 50;
        public int damage = 0;

        bool isWIP = true;
        private bool iskeyItem = false;

        public Item() // Konstruktor
        {
        }
        public Item(string _name, int _price, int _damage) // Konstruktor
        {
            name = _name;
            price = _price;
            damage = _damage;
        }
        public Item(string _name, int _price, int _damage, string _img) // Konstruktor  OVERLOADED !!!
        {
            name = _name;
            price = _price;
            damage = _damage;
            img = _img;
        }

        public void SetKeyItem()
        {
            // guards clauses / så att man inte förstör saker / anti buggar
            // checkar för dubbletter
            if (true)  // kriterier och checkar om det är ok att vara en keyItem
                iskeyItem = true;
        }

        public void GetInfo()
        {
            Console.Write($"{name} and has ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"{damage}⇲");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  : {price}g");
            Console.ResetColor();

            Console.WriteLine(img);
        }

        public int GetSoldValue()
        {
            if (price - wornLvl < 0)
                return 0;

            return price - wornLvl;
        }
    }




    /* Random rng = new();

    Console.WriteLine(  rng.Next() );
    Console.WriteLine( ReturneraEttNummer() );

    int nr = ReturneraEttNummer(); //rng.Next(100);
    Console.WriteLine(nr);

    int ReturneraEttNummer()
    {
        return 5;
    }

    string Greetings()
    {
        return "TJENARE mannen!!!";
    }
    Console.WriteLine(Greetings());
    Console.WriteLine(true  && false);

    bool bo  =true; // 2 värden true/false

    byte b = 255;   // 0-255  (unsigned)

    short s = 23232; // dubbelt så liten som int (signed kan ha negativ)
    ushort us =55566;  // bara vara posivit
    int x = 234565646;  //integer  heltal  [vanligast] (signed kan ha negativ)
    uint x2 =435546546;
    long l = 9042442342342334234; // long dubbel så stor som int (signed kan ha negativ)
    ulong l2= 18342442342342334234;

    float f;  //decimaltal (signed kan ha negativ)
    double d;  // dubbele så stor som float [vanligast] (signed kan ha negativ)
    decimal des;  // dubbele så double (signed kan ha negativ)

    string s2 = "hello"; 
    char c = '#';



    string first = "Hello";
    string last = " World";
    first += last;
    Console.WriteLine( first);

    void AddToBag(string item)
    {
      string x = "hejsan";
      Console.WriteLine( x + item);
    }



    Console.WriteLine(rng.Next(3));
    Console.WriteLine(rng.Next(3));
    Console.WriteLine(rng.Next(3));
    Console.WriteLine(rng.Next(3));
    Console.WriteLine(rng.Next(3));
    Console.WriteLine(rng.Next(3));
    Console.WriteLine(rng.Next(3));
    Console.WriteLine(rng.Next(3));

     */

}
}

