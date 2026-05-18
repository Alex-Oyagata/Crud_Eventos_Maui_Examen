using SQLite;
using System;

namespace Crud_Eventos_Maui_Prueba.Models
{
    [Table("Eventos")]
    public class Evento
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string Ubicacion { get; set; }
    }
}
