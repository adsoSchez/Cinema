using System;
using System.Collections.Generic;

namespace Cinema.Models;

public partial class Peliculas
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Genero { get; set; } = null!;

    public int? Calificacion { get; set; }

    public DateOnly? DiaEstreno { get; set; }

    public int? Duracion { get; set; }

    public string? ImagenUrl { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}
