using JugadoresNugetKBS.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace JugadoresNugetKBS.Repostories
{
    public class RepositoryJugadores
    {
        private XDocument document;

        public RepositoryJugadores()
        {
            //PARA LEER UN RECURSO INCRUSTADO(EN ESTE CASO XML)
            //NECESITAMOS EL NAMESPACE DEL PROYECTO Y SI ESTUVIERA EN UNA CARPETA TAMBIÉN EL NOMBRE DE LA CARPETA 
            string resourceName = "JugadoresNugetKBS.jugadores.xml";
            //LOS DATOS SE RECUPERAN MEDIANTE STREAM
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            //EL FICHERO XML SE ALMACENA EN DOCUMENT MEDIANTE LOAD
            this.document = XDocument.Load(stream);
        }
        public List<Jugador> GetJugadores()
        {
            var consulta = from datos in this.document.Descendants("jugador")//lo que devuelve son nodos
                           select datos;
            List<Jugador> players = new List<Jugador>();
            foreach (var tag in consulta)//cada etiqueta
            {
                Jugador j = new Jugador();
                j.Numero = int.Parse(tag.Element("numero").Value);
                j.Nombre = tag.Element("nombre").Value;//como es xml diferencia mayusculas,siempre la misma etiqueta
                j.Posicion = tag.Element("posicion").Value;
                j.Edad = int.Parse(tag.Element("edad").Value);
                j.Imagen = tag.Element("imagen").Value;
                players.Add(j);
            }
            return players;
        }

    }
}
