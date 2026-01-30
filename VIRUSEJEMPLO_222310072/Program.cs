internal class Program
{
    private static void Main(string[] args)
    {
        string ruta = @"C:\Users\odm\Desktop\datos.txt";
        string rutafina = @"C:\Users\odm\Desktop";
        int n = 0;
        while (true)
        {
            string rutasfinales = Path.Combine(rutafina, "copia_" + n + ".txt");
            File.Copy(ruta, rutasfinales);
            Console.WriteLine("Copia creada exitosamente." + rutasfinales);
            n++;
        }
    }
}