using ExamenBEntronos3evalucion;
using Albun = ExamenBEntronos3evalucion.Albun;

List<Albun> albumes = new List<Albun>();
albumes.Add(new Albun("locura", "Metallica", 1234, false));
albumes.Add(new Albun("juan", "Michael Jackson", 1982, false));
albumes.Add(new Albun("Meercedes", "Metallica", 1988, true));


Console.WriteLine("Todos los albunes: ");
foreach (Albun a in albumes)
{
    Console.WriteLine(a.ToString());
}

Console.WriteLine("ÁLBUMES DE METALLICA: ");
foreach (Albun a in albumes)
{
    
    if (a.Artista.Contains("Metallica"))
    {
        Console.WriteLine(a.ToString());
    }
}

Console.WriteLine("FECHA DE REGISTRO: ");
Console.WriteLine("Fecha actual: " + DateTime.Now.ToShortDateString());

string ruta = "albumes.txt";
GuardarAlbuns(albumes, ruta);

void GuardarAlbuns(List<Albun> albunes, string ruta)
{
  
        using (StreamWriter escritor = new StreamWriter(ruta))
        {
            foreach (Albun a in albunes)
            {
                escritor.WriteLine(a.ToString());
            }
        }
    }


Console.WriteLine($"nÁlbumes guardados en '{ruta}'");

Console.WriteLine("albunes insertados: ");



   

  