using Microsoft.VisualStudio.TestTools.UnitTesting;
using juego;
using System;

namespace UnitTestProject1
{
    [TestClass]
    public class TestJugador
    {
        [TestMethod]
        public void CrearJugador_NombreCorrecto()
        {
            Jugador j = new Jugador("Ash");

            Assert.AreEqual("Ash", j.GetNombre());
        }
        [TestMethod]
        public void AnyadirOro_Aumentarcorrectamente()
        {
            Jugador j = new Jugador("Ash");
            j.anyadirOro(50);
            Assert.AreEqual(50, j.GetOro());
        }
        [TestMethod]
        public void NPC_InicialEsFalse()
        {
            Jugador j = new Jugador("Ash");
            Assert.IsFalse(j.GetNpc());
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarOro_MasDelDisponible_LanzarExcepción()
        {
            Jugador j = new Jugador("Ash");
            j.quitarOro(10);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void CambiarNombre_Null_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");

            j.cambiarNombre(null);
        }
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void AnyadirResistencia_SiendoNPC_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");

            j.asignarNPC();
            j.anyadirResistencia();
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarResistencia_SinResistencia_LanzaExcepcion()
        {
            Jugador j = new Jugador();

            j.quitarResistencia();
        }
        [TestMethod]
        public void AsignarNPC_CambiaATrue()
        {
            Jugador j = new Jugador("Ash");

            j.asignarNPC();

            Assert.IsTrue(j.GetNpc());
        }
        [TestMethod]
        public void AsignarYDesasignarNPC_Correcto()
        {
            Jugador j = new Jugador("Ash");

            j.asignarNPC();
            j.desasignarNPC();

            Assert.IsFalse(j.GetNpc());
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Constructor_NombreNull_LanzaExcepcion()
        {
            Jugador j = new Jugador(null);
        }
        [TestMethod]
        public void QuitarVida_ReduceCorrectamente()
        {
            Jugador j = new Jugador("Ash");

            j.quitarVida(20);

            Assert.AreEqual(80, j.GetVida());
        }
    }
}