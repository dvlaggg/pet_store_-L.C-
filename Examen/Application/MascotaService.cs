using System.Collections.Generic;
using System.Linq;
using Examen.Domain;

namespace Examen.Application;

public class MascotaService
{
    private readonly List<Dueño> _dueños;

    public MascotaService(List<Dueño> dueños)
    {
        _dueños = dueños;
    }

    public List<Dueño> ConsultarTodosLosDueños()
    {
        return _dueños;
    }

    public List<Mascota> ConsultarTodasLasMascotas()
    {
        return _dueños.SelectMany(d => d.Mascotas).ToList();
    }

    public List<Mascota> ConsultarMascotasGatos()
    {
        return ConsultarTodasLasMascotas()
            .Where(m => m.Tipo == TipoMascota.Gato)
            .ToList();
    }

    public List<Dueño> ConsultarDueñosConSoloPerros()
    {
        return _dueños
            .Where(d => d.Mascotas.Any() && d.Mascotas.All(m => m.Tipo == TipoMascota.Perro))
            .ToList();
    }
}
