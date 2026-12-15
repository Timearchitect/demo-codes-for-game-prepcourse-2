class Ifsatser
{

    public static void Main(string[] args)
    {


        Console.WriteLine();
        //vilkor/condtions   (bool) true/false
        // ==  lika med
        // > 
        // <
        // >=
        // <=
        // !=

        // &&
        // ||
        //      är du vuxen & har körkort     så får du jobbet
        //       age >= 18  &&  hasDriversLicense == true
        //         true     &&     true
        //                true
        Console.WriteLine(true && true);

        bool isFun = true;
        // har du kul eller va det intressant ?
        //  isFun == true || isIntressting == true 
        //  isFun || isIntressting
        //
        Console.WriteLine(isFun);
        Console.WriteLine(true || false);
        Console.Clear();

        // krullparentess ej nödvändig om det är en statement
        // ctrl + '
        // if satser
        if (false)
        {
            // sann koder
            Console.WriteLine("\n YESS !!!!!");
            Console.WriteLine("\n YESS !!!!!");
        }
        else // falsk koder
        {
            Console.WriteLine("\n NOOOO!!!!");
            Console.WriteLine("\n NOOOO!!!!");
            Console.WriteLine("\n NOOOO!!!!");
            Console.WriteLine("\n NOOOO!!!!");
        }




        int age = 12;

        bool hasDriversLicense = false;
        //nästade if satser
        if (age >= 18)
        {
            Console.WriteLine("vuxen");
        }
        else
        {
            Console.WriteLine("barn");

            if (hasDriversLicense)
            {
                Console.WriteLine("KAn köra bil");
            }
            else
            {
                Console.WriteLine("Kan ej köra bil");
            }
        }



        string stone = "granit";
        // förenklig
        if (stone == "kristal")
        {
            Console.WriteLine("bra med pengar");
        }
        else if (stone == "guld")
        {
            Console.WriteLine("nice WOW vi har guld!!!!");
        }
        else // övrigt
        {
            Console.WriteLine("bara skräp & grus");
        }

        int guld = 50;
        if (true)
        {
            Console.WriteLine(guld);
        }
        Console.WriteLine(guld);


        if (age == 18)
        {
            Console.WriteLine("DU BLIR VUXEN HÄR");
        }
        else if (age == 20)
        {
            Console.WriteLine("DU får handla på systemet");
        }
        else if (age == 68)
        {
            Console.WriteLine("DU får förtidspenssionera dig");
        }

        // exata värden   span större än eller mindre än funkar ej
        // alternativ
        switch (age)
        {
            case 18:
                Console.WriteLine("DU BLIR VUXEN HÄR");
                break;
            case 20:
                Console.WriteLine("DU får handla på systemet");
                break;
            case 68:
                Console.WriteLine("DU får förtidspenssionera dig");
                break;
        }




        Console.Clear();
        string input;
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine(@"choose you alternative , write (sten, sax or påse):

        
        sten   sax    påse"
            );

            input = Console.ReadLine();
            if (input == "sten" || input == "sax" || input == "påse") break;
            else
            {
                Console.WriteLine("invalid Choice!!! try again");
            }
        }
        Console.Clear();
        Console.WriteLine();
        switch (input)
        {
            case "sten":
                Console.WriteLine(@"You choose:
   |
   v
  sten   sax    påse"
                 ); break;
            case "sax":
                Console.WriteLine(@"You choose:
          |
          v
  sten   sax    påse"
                 ); break;
            case "påse":
                Console.WriteLine(@"You choose:
                 |
                 v
  sten   sax    påse"
                 ); break;




        }


        // prov muntligt
        // 3    lvl pick level system
        // 1&2  -> 3
        //ReadLine()
        int clearedFloors = 0; //  
        Console.WriteLine($"vilken lvl or floor (you need the previous stage unlocked) \n you have cleared level {clearedFloors}?");

        bool[] levelCleared = { true, true, false, true, false };

        int choosenFloor = int.Parse(Console.ReadLine());
        // om du väljer 2 men inte har 1, du måste göra den först
        if (choosenFloor <= clearedFloors + 1)
        {
            Console.WriteLine($"YOu choose lvl {choosenFloor} ...LETS GO PLAY");

            bool cleared = true;
            if (cleared)
            {
                clearedFloors = choosenFloor; //sätter 
                Console.WriteLine("YOU WIN!!!");
            }

        }
        else
        {
            Console.WriteLine("You cant go there because you havn't cleared the previous lvl");
        }





        System.Console.WriteLine("what´s your name?");
        string name = Console.ReadLine();

        System.Console.WriteLine($"\nhi, {name}");
        Next();
        System.Console.WriteLine($"\n???\nWe need your help {name}");
        Next();
        System.Console.WriteLine("\n???\n ENEMYS ARE APPROCHING!!!");
        Next();
        System.Console.WriteLine($"\n you got an sword!");
        Next();
        static void Next()
        {
            while (Console.ReadKey(true).Key != ConsoleKey.Spacebar) ;
            {

            }
        }




}





}