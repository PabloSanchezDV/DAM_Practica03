
using System;

namespace UndirLaFlota.Juego
{
    /// <summary>
    /// Clase que gestiona de forma autónoma el tablero.
    /// </summary>
    public class TableroIA : Tablero
    {
        /// <summary>
        /// Lista de puntos de impacto detectados no hundidos.
        /// </summary>
        private List<(int x, int y)> impactosActivos;

        /// <summary>
        /// Posibles posiciones de barco.
        /// </summary>
        private List<(int x, int y)> posibilidades;

        /// <summary>
        /// Orientación del barco detectado.
        /// </summary>
        private Orientacion orientacion;

        public TableroIA() : base() 
        {
            impactosActivos = new List<(int x, int y)>();
            posibilidades = new List<(int x, int y)>();
        }

        /// <summary>
        /// Reinicia el tablero y las listas.
        /// </summary>
        public override void TableroLimpio()
        {
            impactosActivos = new List<(int x, int y)>();
            posibilidades = new List<(int x, int y)>();

            base.TableroLimpio();
        }

        /// <summary>
        /// Selecciona una casilla no jugada de forma autónoma en función de la información que tiene en ese momento.
        /// </summary>
        /// <returns>Posición de la casilla seleccionada.</returns>
        /// <remarks>
        /// El sistema tiene tres opciones disponibles:
        ///     - Escoge una casilla aleatoria cuando no tiene información.
        ///     - Escoge una casilla adyacente cuando solo tiene un único impacto activo.
        ///     - Escoge una casilla de la lista de posibilidades cuando sabe la posición de los impactos y la orientación del barco.
        /// </remarks>
        public (int x, int y) SeleccionarCasilla()
        {
            (int x, int y) posicion;
            do
            {
                if (impactosActivos.Count > 1)
                    posicion = SeleccionarCasillaPosible();
                else if (impactosActivos.Count == 1 && AdyacenteDisponible(impactosActivos[0]))
                    posicion = SeleccionarCasillaAdyacente();
                else
                    posicion = SeleccionarCasillaAleatoria();
            } while (casillasJugadas.Contains(posicion));

            if (TableroList[posicion.x][posicion.y] == 2)
            {
                impactosActivos.Add(posicion);
                CalcularPosibilidades();
            }
            else
                ComprobarPosibilidades((posicion.x, posicion.y));

            return posicion;
        }

        /// <summary>
        /// Selecciona una casilla aleatoria no jugada dentro del tablero.
        /// </summary>
        /// <returns>Posición de la casilla seleccionada.</returns>
        private (int x, int y) SeleccionarCasillaAleatoria()
        {
            Random rnd = new Random();
            int x, y;

            do
            {
                x = rnd.Next(0, Dim);
                y = rnd.Next(0, Dim);
            } while (casillasJugadas.Contains((x, y)));

            return (x, y);
        }

        /// <summary>
        /// Selecciona una casilla adyacente al único impacto registrado.
        /// </summary>
        /// <returns>Posición de la casilla seleccionada.</returns>
        private (int x, int y) SeleccionarCasillaAdyacente()
        {
            (int x, int y) casilla = impactosActivos[0];
            Random random = new Random();
            int direccion = random.Next(0, 4);

            switch (direccion)
            {
                case 0:
                    casilla.x++;
                    break;
                case 1:
                    casilla.x--;
                    break;
                case 2:
                    casilla.y++;
                    break;
                case 3:
                    casilla.y--;
                    break;
            }

            if(FueraDelArea(casilla) || casillasJugadas.Contains(casilla))
                return SeleccionarCasillaAdyacente();
            else
                return casilla;        
        }

        /// <summary>
        /// Selecciona una casilla de la lista de casillas posibles y actualiza el registro.
        /// </summary>
        /// <returns>Posición de la casilla seleccionada.</returns>
        private (int x, int y) SeleccionarCasillaPosible()
        {
            var casilla = posibilidades[0];
            posibilidades.RemoveAt(0);
            return casilla;
        }

        /// <summary>
        /// Comprueba si hay alguna casilla adyacente disponible.
        /// </summary>
        /// <param name="casilla">Casilla sobre la que se comprueba la disponibilidad de casillas adyacentes.</param>
        /// <returns>Verdadero si hay al menos una casilla adyacente disponible.</returns>
        private bool AdyacenteDisponible((int x, int y) casilla)
        {
            (int x, int y) arriba = (casilla.x, casilla.y - 1);
            (int x, int y) abajo = (casilla.x, casilla.y + 1);
            (int x, int y) izquierda = (casilla.x - 1, casilla.y);
            (int x, int y) derecha = (casilla.x + 1, casilla.y);

            if (!FueraDelArea(arriba) && !casillasJugadas.Contains(arriba))
                return true;

            if (!FueraDelArea(abajo) && !casillasJugadas.Contains(abajo))
                return true;

            if (!FueraDelArea(izquierda) && !casillasJugadas.Contains(izquierda))
                return true;

            if (!FueraDelArea(derecha) && !casillasJugadas.Contains(derecha))
                return true;

            return false;

        }

        /// <summary>
        /// Calcula la posición de las casillas que pueden contener un barco en base a la información que tiene en el momento de su ejecución.
        /// </summary>
        /// <remarks>
        /// Al tener dos o más puntos, se calcula la orientación del barco y obtiene los extremos. Añade a la lista siguiente a los extremos. Si están dentro del tablero y no han sido jugados los registra como posibilidad.
        /// </remarks>
        private void CalcularPosibilidades()
        {
            if(impactosActivos.Count < 2) 
                return;

            if (impactosActivos[0].y == impactosActivos[1].y)
                orientacion = Orientacion.Horizontal;
            else if (impactosActivos[0].x == impactosActivos[1].x)
                orientacion = Orientacion.Vertical;
            else
                return;

            if(orientacion == Orientacion.Horizontal)
            {
                int y = impactosActivos[0].y;

                int min = impactosActivos[0].x;
                int max = impactosActivos[0].x;

                foreach(var impacto in impactosActivos)
                {
                    min = Math.Min(min, impacto.x);
                    max = Math.Max(max, impacto.x);
                }

                if (min > 0)
                {
                    int x = min - 1;
                    if(!casillasJugadas.Contains((x, y)))
                        posibilidades.Add((x, y));
                }

                if (max < Dim - 1)
                {
                    int x = max + 1;
                    if (!casillasJugadas.Contains((x, y)))
                        posibilidades.Add((x, y));
                }
            }
            else
            {
                int x = impactosActivos[0].x;

                int min = impactosActivos[0].y;
                int max = impactosActivos[0].y;

                foreach (var impacto in impactosActivos)
                {
                    min = Math.Min(min, impacto.y);
                    max = Math.Max(max, impacto.y);
                }

                if (min > 0)
                {
                    int y = min - 1;
                    if (!casillasJugadas.Contains((x, y)) && !posibilidades.Contains((x, y)))
                        posibilidades.Add((x, y));
                }

                if (max < Dim - 1)
                {
                    int y = max + 1;
                    if (!casillasJugadas.Contains((x, y)) && !posibilidades.Contains((x, y)))
                        posibilidades.Add((x, y));
                }
            }

            if (posibilidades.Count == 0)
                impactosActivos.Clear();
        }

        /// <summary>
        /// Si la posición dada está contenida en la lista de posibilidades, la elimina.
        /// Si quedan posibilidades, da por hundido el barco.
        /// </summary>
        /// <param name="posicion">Posición a comprobar.</param>
        /// <remarks>Utilizado cuando se impacta en agua.</remarks>
        private void ComprobarPosibilidades((int x, int y) posicion)
        {
            if (impactosActivos.Count < 2)
                return;

            if (posibilidades.Contains(posicion))
                posibilidades.Remove(posicion);

            if (posibilidades.Count == 0)
                impactosActivos.Clear();
        }

        /// <summary>
        /// Comprueba si la casilla dada forma parte del tablero de juego.
        /// </summary>
        /// <param name="casilla">Casilla a comprobar.</param>
        /// <returns>Verdadero si la casilla está fuera del área de juego.</returns>
        private bool FueraDelArea((int x, int y) casilla)
        {
            if (casilla.x < 0 || casilla.x >= Dim || casilla.y < 0 || casilla.y >= Dim)
                return true;
            return false;
        }

        private enum Orientacion { Horizontal, Vertical }
    }
}
