class Datatypes
{

    public static void Main(string[] args)
    {

        int y = 5;

        Console.WriteLine(y + "hello " + y + " :)  4/5");
        Console.WriteLine($"{y}hello {y} :)");
        //escape character \
        Console.WriteLine(" han\n\n ä\tr \"cool\"  \\ /  "); //C:\Users\Alrik\Documents\GitHub\Mobilt_java25_Farid_Akbar_API_integration_v5
        Console.WriteLine(""" han är "cool"  \ /   """); // adress är bra på """
        Console.WriteLine(@"sdfsdfs 
_o_
 |
 /\
 dsdfdsf");



        Console.Write("hej");
        Console.Write("san\n");
        Console.WriteLine("san");
        Console.Write("san\n");
        Console.WriteLine("san");
        Console.Write("san\n");
        Console.WriteLine("san");
        Console.Write("san\n");
        Console.WriteLine("san");
        Console.WriteLine(@"
    _______
   /      /,
  /      //
 /______//
(______(/
            Jussi Roine
");



        //Casting (converter datatyper)

        int x = 25;
        string siffra = 25.ToString();
        siffra = 25 + "";
        //P arentess

        //E xponent

        //M ultiplikation
        //D ivition

        //A ddition
        //S ubtraktion
        Console.WriteLine(1 + 2 * 2);
        Console.WriteLine((1 + 2) * 2);

        Console.WriteLine(1 + 1 + "hej");
        Console.WriteLine("hej" + (1 + 1));



        Console.WriteLine(x + "");   // konkatinerar
        Console.WriteLine(25.ToString()); // en metod som converterar

        // casting
        int i;
        i = int.Parse("  999999999  ");
        Console.WriteLine(i);
        float flyt = 4.999f + 3.5f;
        double doub = 56.99999d;
        i = (int)doub;

        doub = i;

        Console.WriteLine(i);
        Console.WriteLine(doub);

        //har en inbyggd method
        //          012
        string s = "hej";
        char a;
        a = s.ToCharArray()[2]; // första bokstaven
        Console.WriteLine(a + " !!!!!!");

        // Boolean
        bool isCool = false;   // true / false
        Console.WriteLine(isCool);
        isCool = bool.Parse("true");
        Console.WriteLine(isCool);
        //int amountOfOranges = 5;


        string adress = "yxgatan 5";
        int spacePos = adress.IndexOf(' ');
        Console.WriteLine(spacePos);
        string[] adressArray = adress.Split(' ');

        int nr = int.Parse(adressArray[1]);

        Console.WriteLine(adress);
        Console.WriteLine(adressArray[0]);
        Console.WriteLine(nr);

        // villkor / conditions
        // regler som ger true / false

        // == likamed jämn för vänster sida / högersida
        Console.WriteLine(1 == 2);
        Console.WriteLine("hej" == "Hej");
        Console.WriteLine(2 == 1 + 1);

        //   >  större än     < mindre än
        Console.WriteLine(2 > 5);

        //   >=  större än eller lika med    <= mindre än eller lika med  
        Console.WriteLine(5 >= 5);

        // !=   inte likamed
        Console.WriteLine("Alrik" != "eric");



        // string svar = Console.ReadLine();
        /*         Console.WriteLine("Hur många äpplen vill du köpa?");
                try
                {
                    int antal = int.Parse(Console.ReadLine());
                    Console.WriteLine("Jag vill ha " + antal + "  äpplen!!");
                }
                catch (Exception)
                {
                    System.Console.WriteLine("Jag förstår ej hur många du ville ha :/ ");
                } */













    }


}


