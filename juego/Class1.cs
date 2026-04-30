using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace juego
{
    public class Jugador
    {
        private string nombre;
        private int vida;
        private double oro;
        private bool npc;
        private int resistencia;

        public Jugador(string nombre)
        {
            if (nombre == null)
            {
                throw new ArgumentNullException();
            }

            this.nombre = nombre;
            vida = 100;
            oro = 0;
            npc = false;
            resistencia = 50;
        }
        
        
        public Jugador()
        {
            nombre = "";
            vida = 0;
            oro = 0;
            npc = false;
            resistencia = 0;
        }
        public string GetNombre()
        {
            return nombre;
        }
        public int GetVida()
        {
            return vida;
        }
        public double GetOro()
        {
            return oro;
        }
        public bool GetNpc()
        {
            return npc;
        }
        public int GetResistencia()
        {
            return resistencia;
        }
        public void cambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
            {
                throw new ArgumentNullException();
            }
            nombre = nuevoNombre;
        }
        public void anyadirOro(int cantidad)
        {
            oro = oro + cantidad;
        }
        public void quitarOro(int cantidad)
        {
            if (cantidad > oro)
            {
                throw new ArgumentOutOfRangeException();
            }
            oro -= cantidad;
        }
        public void asignarNPC()
        {
            npc = true;
        }
        public void desasignarNPC()
        {
            npc = false;
        }
        public void anyadirResistencia()
        {
            if (npc == true)
            {
                throw new Exception("Error de resistencia, este personaje es un npc");
            }

            resistencia += 10;
        }
        public void quitarResistencia()
        {
            if (resistencia <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            resistencia -= 10;
        }
        public void quitarVida(int cantidad)
        {
            vida -= cantidad;
        }

    }
}


