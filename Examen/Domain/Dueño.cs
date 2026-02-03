using System.Collections.Generic;

namespace Examen.Domain;

public class Dueño
{
    public string Nombre { get; set; }
    public string Direccion { get; set; }
    public string Telefono { get; set; }
    public List<Mascota> Mascotas { get; set; }

    public Dueño()
    {
        Mascotas = new List<Mascota>();
    }
}
