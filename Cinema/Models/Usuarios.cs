using System;
using System.Collections.Generic;

namespace Cinema.Models;

public partial class Usuarios
{
    public int Id { get; set; }
    public string CedulaIdentificacion { get; set; } = null!; 
    public string Nombre { get; set; } = null!;
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
    public string Roll { get; set; } = null!; 
    public string ClaveUsuario { get; set; } = null!; 
    public DateTime? FechaRegistro { get; set; }
    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
} 
