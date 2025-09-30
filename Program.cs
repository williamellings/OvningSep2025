namespace OvningSep2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ÖVNING 1
            Console.WriteLine("Vad heter du?"); //Det första som output

            string Name = Console.ReadLine(); // den kommer nu vilja ha input som är du ReadLine, där man skriver sitt namn

            Console.WriteLine("Hej " + Name ); //visar vad du heter
            
            //ÖVNING 2


            const int YEAR = 2025; //året det kommer att gå efter så 2025 

            Console.WriteLine("Hur gammal är du?");

            string AgeText = Console.ReadLine(); // metod för hur gammal du är

            int Age = int.Parse(AgeText); //en konverter så det blir heltal

            int BirthYear = YEAR - Age; //beräknar år du föddes som tar minus som är 2025 där uppe på const int

            Console.WriteLine("Du föddes år " + BirthYear); //outputen

           
            
            //ÖVNING 3
            Console.WriteLine("Nästa uppgift är att skriva heltal, decimaltal, och true eller false ");

            Console.WriteLine("Skriv nu in ett heltal");

            int Heltal = int.Parse(Console.ReadLine()); //int med heltal 

            Console.WriteLine("Skriv nu in ett decimaltal");

            double decimaltal = double.Parse(Console.ReadLine()); //Double med decimal

            Console.WriteLine("Skriv nu True eller False");

            bool boolVal = bool.Parse(Console.ReadLine()); //bool är true eller false

            Console.WriteLine("Du skre heltalet " + Heltal);

            Console.WriteLine("Du skrev decimaltalet " + decimaltal);

            Console.WriteLine("Du tog boolvalet " + boolVal);


            //ÖVNING 4 + EXTRA UPPGIFT
            Console.WriteLine("\nDu ska nu göra lide matte där du ska skriva in två tal");
            Console.WriteLine("Börja med att skriva in ett heltal");

            int Tal1 = Convert.ToInt32(Console.ReadLine()); // ToInt32 konverteras texten till heltal

            Console.WriteLine("Nästa tal");

            int Tal2 = Convert.ToInt32(Console.ReadLine()); //tar om användarens input

            int summa = Tal1 + Tal2; //adderar dem båda talen
            int produkt = Tal1 * Tal2; // gånger varandra 
            Console.WriteLine("Ditt tal blev " + summa);
            Console.WriteLine("Produkten av talen blev " + produkt);






            //ÖVNING 5
            Console.ForegroundColor = ConsoleColor.Green; //ändrar det till grön text när vi kommer till det här steget i konsolen
            Console.WriteLine("Nu blev det allt grönt");

            Console.ReadLine(); //enter så att man klkickar istället när man går till nästa färg

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nu blev det rött");

            Console.ReadLine(); 


            Console.ForegroundColor = ConsoleColor.Yellow; //Text färg 
            Console.BackgroundColor = ConsoleColor.Red; //backgrunds färg bakom texten då
            Console.WriteLine("GULT med röd bakgrund");

            Console.ReadLine();


            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine("Väldigt blått");

            Console.ReadLine();


            Console.ResetColor();
            Console.WriteLine("Nu har färgerna återställts");

            //ÖVNING 6

            Console.WriteLine("Tryck på en tangent som inte är STRÖMKNAPPEN eller testa vet inte, men programmet kommet att avsluta");
            Console.ReadLine();
            Console.WriteLine("Sätt dig inte och spela nu");







            





        }
    }
}
