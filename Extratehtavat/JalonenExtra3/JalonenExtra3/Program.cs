namespace JalonenExtra3;
//Tee "kivi,paperi, sakset"-peli, jossa toinen pelaaja on tietokone.
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Kivi, Paperi, Sakset -peli");
        Console.WriteLine("Pelaat tietokonetta vastaan.");
        
        //Luodaan lista sanoista
        string[] kps = { "kivi", "paperi", "sakset" };
        //luodann random
        Random kone = new Random();

        //pyydetään sanaa
        String pelaaja;
        while (true)
        {
            Console.WriteLine("Valitse kivi, paperi tai sakset kirjoittamalla: ");
            pelaaja = Console.ReadLine().ToLower();
            //Tarkistetaan, että sana kelpaa
            if (Array.Exists(kps, y => y == pelaaja))
                break;
            else
            {
                Console.WriteLine("Kirjoitit ehkä väärin, yritä uudelleen.");
            }

        }
        
        
        //arvotaan
        String arvottu = kps[kone.Next(kps.Length)];
        
        //Tulostetaan valittu ja arvottu sana
        Console.WriteLine($"Sinun valintasi oli: {pelaaja} tietokone arpoi sanan: {arvottu}");
        
        //lasketaan voittaja ja tulostetaan
        string voittaja = Voittaja(pelaaja, arvottu);
        Console.WriteLine($"voittaja: {voittaja}");
        //voittajan laskeminen
        static String Voittaja(string s1, String s2)
        {
            if(s1 == s2)
                return "Tasapeli";

            if ((s1 == "kivi" && s2 == "sakset") ||
                (s1 == "sakset" && s2 == "paperi") ||
                (s1 == "paperi" && s2 == "kivi"))
                return s1;
            else
            {
                return s2;
            }
        }

            
    }
}