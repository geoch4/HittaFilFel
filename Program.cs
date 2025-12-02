namespace HittaFilFel
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Filnamnet vi försöker läsa
            string filePath = "does_not_exist.txt"; // Den här filen finns inte

            try
            {
                // Försöker läsa filen
                string content = File.ReadAllText(filePath);
                Console.WriteLine("Filens innehåll:");
                Console.WriteLine(content);
            }
            catch (FileNotFoundException)
            {
                // Fångar felet om filen inte finns
                Console.WriteLine("⚠️ Filen kunde inte hittas. Kontrollera filnamnet!");
            }
            catch (Exception ex)
            {
                // Fångar alla andra fel som kan finnas
                Console.WriteLine("Ett oväntat fel inträffade: " + ex.Message);
            }
        }
    }
}
    

//4.Fångar Filfel
//Försök läsa från en fil som inte finns och hantera felet utan att programmet kraschar.
// 💡 Tips: Fånga FileNotFoundException.
