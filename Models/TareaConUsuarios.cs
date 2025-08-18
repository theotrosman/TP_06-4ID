using System.Collections.Generic;

namespace TP06.Models
{
    public class TareaConUsuarios
    {
        public Tareas Tarea { get; set; }
        public List<Users> UsuariosCompartidos { get; set; }
        
        public TareaConUsuarios()
        {
            UsuariosCompartidos = new List<Users>();
        }
    }
} 