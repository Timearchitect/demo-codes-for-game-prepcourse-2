class Loopar
{



    public static void Main()
    {




        /*        int count = 0;

               count = count + 1;
               count += 1;
               count++;                    // funkar ej på strings

               count = count - 1;          // funkar ej på strings
               count -= 1;                 // funkar ej på strings
               count--;                    // funkar ej på strings

               count = count * 2;           // funkar ej på strings
               count *= 2;                 // funkar ej på strings

               count = count / 2;           // funkar ej på strings
               count /= 2;                  // funkar ej på strings */

        /*         int count = 10;
                while (count > 0) // 1 < 3  ->  true
                {
                    Console.WriteLine("while loop: " + count);
                    // count++ ; // bara med 1
                    // count +=2 ; //öka med 2
                    count -- ; //minska med bara 1
                } */


        int count = 0;
        while (count < 3)
        {
            Console.WriteLine("while loop: " + count);
            count++; // bara med 1
        }

        int count2 = 0;
        do
        {
            Console.WriteLine("do while loop: " + count2);
            count2++; // bara med 1
        }
        while (count2 < 3);

        //  (init kod ;  condition;  uppdatering kod )

        for (int index = 0; index < 3; index++)
        {
            Console.WriteLine("for loop: " + index);
        }

        string[] bag = { "Voodoo docka", "apple", "flashlight", "knife", "money", "key" };
        Console.WriteLine(bag.Contains("orange"));
        Console.WriteLine(bag.Length);

        int i = 0;
        Console.WriteLine("Your WHILEbag contains:");
        while (i < bag.Length)
        {
            Console.Write(bag[i] + " | ");
            i++;
        }
        Console.WriteLine("\nYour FORbag contains:");

        for (int j = 0; j < bag.Length; j++)
        {
            Console.Write(bag[j] + " | ");
        }

        foreach (string item in bag) // ** överkurs
        {
            Console.WriteLine(item);
        }

    char[] namn1 = { 'M', 'I', 'R', 'A' };

    for (int k = 0; k < namn1.Length; k++)
    {
        Console.Write(namn1[k]+ " ");
    }
    Console.WriteLine(namn1.Length);


    string namn2 = "Julia";

    for (int l = 0; l < namn2.Length; l++)
    {
        Console.Write(namn2[l]+ " ");
    }
        Console.WriteLine(namn2.Length);

        /*         Console.WriteLine(bag[0]);
                Console.WriteLine(bag[1]);
                Console.WriteLine(bag[2]);
                Console.WriteLine(bag[3]); */

        /*         while
                for
                do while
                foreach //* */





    }


}