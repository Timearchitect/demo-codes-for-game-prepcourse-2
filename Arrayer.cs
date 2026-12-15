class Arrayer
{

  public static void Main()
  {






    int x = 5;
    int y;
    y = 5;

    // index           0 1 2
    int[] arrayInt = new int[3]; // 3 tomma slots för ints //default 0 int
    int[] arrayInt2;
    arrayInt2 = new int[5];

    // index                 0      1        2
    string[] namnLista = { "Alrik", "2Mira", "a@Johnny" }; // 2 populerade index
                                                           // skriver över namnet ALRIK MED JOHNNY
    string temp = namnLista[0];
    namnLista[0] = namnLista[2];
    namnLista[2] = temp;

    char[] namn1 = { 'M', 'I', 'R', 'A' };
    Console.WriteLine(namn1.Length);

    string namn2 = "Julia";
    Console.WriteLine(namn2.Length);

    string[,] checkerBoard = { //multi dimentionell 3X3
        { "Alrik", "Mira", "Johnny" },
        { "Alrik", "Mira", "Johnny" },
        { "Alrik", "Mira", "Johnny" }
        }; // 2 populerade index

    string[][] checkerBoard2 = { //jagged 3 X 2
        new[]{ "Alrik", "Mira", "Johnny" },
        new[]{ "Alrik", "Mira" },
        new[]{ "Alrik", "Mira", "Johnny" , "julia"}
        }; // 2 populerade index
    Array.Resize(ref namnLista, 4);
    namnLista[3] = "Julia";
    Array.Sort(namnLista);
    Array.Reverse(namnLista);
    if (namnLista.Contains("Alrik"))
    {
      Console.WriteLine("yes alrik finns i namnlistan");
    }
    Console.Clear();

    int i = 0;
    Console.WriteLine(i + "  " + namnLista[i]);
    i = i + 1;
    Console.WriteLine(i + "  " + namnLista[i]);
    i = i + 1;
    Console.WriteLine(i + "  " + namnLista[i]);
    i = i + 1;
    Console.WriteLine(i + "  " + namnLista[i]);














  }

}