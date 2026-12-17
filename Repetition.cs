using System.Collections; //till för ArrayList

class Repetition
{
    public static void Main()
    {

        // arrayer 
        string[] bag = { "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "flashlight", "knife", "money", "lighter", "lighter", "flashlight", "knife", "money", "lighter" };
        bag[0] = "KEY!!!";
        int[] favoritnummer = { 5, 7, 8888, -42 };
        Console.WriteLine(favoritnummer);
        string[] namnList = new string[5];
        Console.WriteLine(namnList);
        float[] decimalLista = new float[5];
        Console.WriteLine(decimalLista);

        char[] ord = { 'h', 'e', 'j' }; //!!!
        Console.WriteLine(ord.Length);  // hur många element det finns (3)
        Console.WriteLine(ord);
        Console.WriteLine(ord[0]);

        string ord2 = "hejsan";
        Console.WriteLine(ord2.Length); // hur många element det finns (3)
        Console.WriteLine(ord2);
        Console.WriteLine(ord2[0]);
        //ord2.ToCharArray() ; //converterar till char[] Array

        //if( ord.Contains('f') )

        // Array.Sort(ord);
        // Array.Reverse(ord);
        // Array.Resize(ref ord, 6); // ArrayList


        ArrayList arrayList = new ArrayList(); //auto resize  ** över
        arrayList.Add("hejsan1");
        arrayList.Add("hejsan2");
        arrayList.Add("hejsan3");
        arrayList.Add("hejsan4");
        arrayList.Sort();
        arrayList.Reverse();
        Console.WriteLine(arrayList[0]); //
        Console.WriteLine(arrayList[1]); //
        Console.WriteLine(arrayList[2]); //
        Console.WriteLine(arrayList[3]); //

        // loopar
        bool inQuestion = true;
        while (inQuestion)
        {
            Console.WriteLine("---");
            int foo = 5;
            Weapon sword = new Weapon(55, 120, 2); // skapar en ny instans

            // ändra arrayen första index "Alrik" till "Norbe"?
            // fält string[]  prevousOwners = {"Alrik","Sara"} 

            // ändra swords price?
            int price = 50;
            int damage = 50;
            string[] prevousOwners = { "Alrik", "Sara" };



            prevousOwners[0] = "Norbe";
            sword.prevousOwners[0] = "Norbe";
            price = 200;
            sword.price = 200;
            damage = 300;
            sword.damage = 300;
            Random r = new Random();
            r.Next(100);
            r.Shuffle(bag);

            Console.WriteLine(" Owners: " + prevousOwners[0] + "  " + prevousOwners[1]);
            sword.GetInfo();
            Weapon sword2 = new Weapon(55, 120, 1); // skapar en ny instans
            //sword.price = 120;
            sword2.GetInfo();
            Weapon gun = new Weapon(500, 300, 3); // skapar en ny instans
            gun.GetInfo();
            //gun.price = 300;

            int favNummer = GetFavoriteNumber();
            Console.WriteLine(favNummer);
            Console.WriteLine(Greetings());

            Console.WriteLine("\nskriv \"check\" för att kolla ryggsäcken \nskriv \"ask\" för att fråga om en butik:  \nskriv \"exit\" för att avsluta: ");

            string svar = Console.ReadLine();
            switch (svar)
            {
                case "check":
                    CheckBag();
                    break;
                case "ask":
                    AskForDirectionsToStores();
                    break;
                case "exit":
                    Console.WriteLine("exit");
                    inQuestion = false;
                    break;
                case "die":
                    Console.WriteLine("YOU jumped out of a cliff XD");
                    return; //avslutar metoder (MAIN)
                    break;
            }
        }
        //        012345
        //ord2 = "hejsan"
        //ord = {'h','e','j'}
        // Console.WriteLine(ord2[2]);

        /*
                Console.WriteLine($"  whileloop:{0}  : {ord2[0]} ");
                Console.WriteLine($"  whileloop:{1}  : {ord2[1]} ");
                Console.WriteLine($"  whileloop:{2}  : {ord2[2]} ");
                Console.WriteLine($"  whileloop:{3}  : {ord2[3]} ");
                Console.WriteLine($"  whileloop:{4}  : {ord2[4]} ");
                Console.WriteLine($"  whileloop:{5}  : {ord2[5]} ");

                Console.WriteLine();
                int i = 0;
                while (i < 6)
                {
                    Console.WriteLine($"  whileloop:{i}  : {ord2[i]} " );
                    i ++;
                } */



        Console.WriteLine(bag[0]);
        Console.WriteLine(bag[1]);
        Console.WriteLine(bag[2]);
        Console.WriteLine(bag[3]);

        Console.WriteLine();

        // variabel  

        // 3 repetitioner hur gör man det ?

        // deklaration av counter variabel
        // condition , vilkor / regel:  vänster vs höger sida blir bara sant/falskt
        // < less then ,   mindre än   
        // > greater then , större än
        //    false den avslutar , sant fortsätter loopa
        //  0 1 2 3 sant | falskt  4 5 

        //index                0              1        2          3
        //string[] bag = { "flashlight" , "knife" , "money" , "lighter" };
        // for (int i = 0; i < bag.Length; i++)
        // {
        //     Console.WriteLine(i + "  " + bag[i]);
        // }
        // 0 flashlight  bag[0]
        // 1 knife       bag[1]
        // 2 money       bag[2]
        // 3 lighter     bag[3] 

        // loopar???

        //  Console.WriteLine(bag[0] +" "+ bag[1] +" "+ bag[2] +" "+bag[3]); //RÄTT

        /* 
                Console.WriteLine( bag[0]+[1]+[2]+[3]  );// SYNTAX ERROR!!!!
                Console.WriteLine( bag[0,1,2,3]   ); // SYNTAX ERROR!!!!
                Console.WriteLine( bag[0+1+2+3]   ); // OUT OF RANGE!!!!
                Console.WriteLine( bag[4]   ); // OUT OF RANGE!!!! */



        /*         
                for (int j = 0;  j < ord2.Length;  j ++)
                {
                       Console.WriteLine($" forloop:{j}  : {ord2[j]} " );
                }  */


        // funktioner/ metoder

        void CheckBag() // kan återanvändas
        {
            Console.WriteLine("===== CHECKING BACKPACK =====");
            for (int i = 0; i < bag.Length; i++)
            {
                Console.WriteLine(i + "  " + bag[i]);
            }
        }

        void AskForDirectionsToStores() // definera/deklarera en funktion  som heter AskForDirectionsToStores
        {
            bool inQuestion2 = true;
            while (inQuestion2)
            {
                //Console.Clear();
                Console.WriteLine("----");
                Console.WriteLine("-WHERE IS the STORE TO BUY EQUIPMENTS IN THIS TOWN??");
                Console.WriteLine("-WHAT store ? , we have : \n1. the helmet/smith guy store \n 2. the armourer");
                int svar3 = AnswerInNumbers("[write nummbers only]");
                switch (svar3)
                {
                    case 1:
                        Console.WriteLine("its on the right side of town :)");
                        inQuestion2 = false;
                        break;
                    case 2:
                        Console.WriteLine("its on the plaza besides the tavern :)");
                        inQuestion2 = false;
                        break;
                    default:
                        Console.WriteLine("invalid answer , write(1,2)");
                        break;
                }
                /*         string svar2 = Console.ReadLine();
                        switch (svar2)
                        {
                            case "1":
                                Console.WriteLine("its on the right side of town :)");
                                inQuestion2 = false;
                                break;
                            case "2":
                                Console.WriteLine("its on int the plaza besides the tavern :)");
                                inQuestion2 = false;
                                break;
                            default:
                                Console.WriteLine("invalid answer , write(1,2)");
                                break;
                        } */
            }
        }


        int AnswerInNumbers(string instructions)
        {
            Console.WriteLine(instructions);
            int answerInNummer = int.Parse(Console.ReadLine() ?? "0");
            if (answerInNummer < 0)
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("dont input negative nummbers!!!!!");
                Console.ResetColor();
                return 0;
            }
            return answerInNummer;
        }

        int GetFavoriteNumber()
        {
            return 5;
        }
        string Greetings()
        {
            return "tjenare mannen!!";
        }
        // object






        {
            const float PI = 3.1514f;
            //PI= 4.0f;
        }
        Console.WriteLine(PI);
        //scope , const , terminalen , skriva ett program


    }



    class Weapon
    {
        public int damage = 10;
        public int quality = 1;
        private float multipyer;
        public int price = 100;
        public string name = "default Name";

        public string[] prevousOwners = { "Alrik", "Sara" };

        public Weapon(int dmg, int pr, int qu) //konstruktor
        {
            quality = qu;
            multipyer = qu * 1.1f;
            damage = (int)(dmg * multipyer * 0.75f);
            price = (int)(pr * multipyer);
        }

        public void GetInfo()
        {

            Console.WriteLine("price:" + price);
            Console.WriteLine("damage:" + damage);
        }
    }



}

