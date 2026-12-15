// TEST SPEL I TERMINALEN
// by: ALRIK HE
// date: 2026-12-10 

//shift + alt a block comment
/* Console.WriteLine("Hello, World!");
Console.WriteLine("Hello, World!");
Console.WriteLine("Hello, World!");
Console.WriteLine("Hello, World!");
Console.WriteLine("Hello, World!");
string inmatning = Console.ReadLine();
if(inmatning == "attack")
{
    System.Console.WriteLine("ATTACKING!!!");
}
System.Console.WriteLine(inmatning + "SVAR");
 */


// a loop taht displays these numbers:

/* 
if (false)
   System.Console.WriteLine("YES");
else
   System.Console.WriteLine("NO");



while (false)
{
    System.Console.WriteLine("YES");
}

continue;
break;

foreach
 */

///  ( init variable ; condition ; update code  )
/* for( int i = 1;  i <=9;  i+=2)
   Console.WriteLine(i); */
/*
1
3
5
7
9 
*/


int i = 1;
while(i < 16)
{
    Console.WriteLine(i *= 2);
}
 

int x = 2; // displaying only

int j = 0; //keeping track of loops
// 0 1 2 3 true
// 4+ false
/* while(j < 4)
{ 
   System.Console.WriteLine(x);
   x *= 2;
   j++;  // increase j by 1 
} */
x = 5;  //assignments
x += 5;   x = x + 1; 
x -= 5;   x = x - 1;
x *= 2;   x = x * 2;
x /= 2;   x = x / 2;
x ++;
x --;
//x **;
//x //;
//while loop
/*
2
4
8
16
*/

//




//Parameter
// x

//Argument  declares 
// 2
//       |
//       v
string  text ;
//                                           |
//                                           v
// string svar = "hello parameters "+ siffra + text;

// vad är skillnaden mellan en parameter och en variabel?


/* MyFunction( 2 , "hej"); 

MyFunction( 12 , "tjenare");  */

//                                     |
//                                     v


int z      =    5;

Console.WriteLine( z );

Weapon gun =    new Weapon();

 gun.MyFunction(2,"hej");


//new.Object= new Weapon;


class Weapon
{
    
    public string price = "5 gold";
    //int price = 5;
      public  void MyFunction( int siffra , string text )
        {
        //                                           |
        //                                           v
        string svar = "hello parameters "+ siffra + text;

        System.Console.WriteLine(svar);
        }

}