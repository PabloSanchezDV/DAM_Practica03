using System.Collections.Generic;
using Microsoft.Maui.Controls;
using UndirLaFlota.Juego;

namespace UndirLaFlota
{
    public partial class MainPage : ContentPage
    {
        private TableroIA jugadorTab;
        private Tablero iaTab;

        private int victoriasJugador = 0;
        private int victoriasIA = 0;

        private Color waterColor = new Color(30, 227, 220);
        private Color shipColor = new Color(91, 120, 119);
        private Color sunkenShipColor = new Color(39, 52, 59);
        private Color undiscoveredColor = new Color(173, 172, 165);
        private Color redText = new Color(255, 17, 0);
        private Color blackText = new Color(6, 54, 52);

        private Dictionary<(int x, int y), Button> botonesIA;
        private Dictionary<(int x, int y), Button> botonesJugador;

        Grid finGrid;

        public MainPage()
        {
            botonesIA = new Dictionary<(int x, int y), Button>();
            botonesJugador = new Dictionary<(int x, int y), Button>();

            jugadorTab = new TableroIA();
            iaTab = new Tablero();

            InitializeComponent();

            InicializarTablero(jugadorTab, false);
            InicializarTablero(iaTab, true);
        }

        /// <summary>
        /// Crea los botones de cada tablero.
        /// </summary>
        /// <param name="tab">Tablero sobre el que crear los botones.</param>
        /// <param name="interactivo">Si se configura como falso, el tablero muestra los barcos y el agua.</param>
        private void InicializarTablero(Tablero tab, bool interactivo)
        {
            for (int i = 0; i < tab.Dim; i++)
            {
                for (int j = 0; j < tab.Dim; j++)
                {
                    String Txt = tab.TableroList[i][j].ToString();
                    
                    if (!interactivo)
                    {
                        Color bgColor;
                        if (Txt.Equals("2"))
                            bgColor = shipColor;
                        else
                            bgColor = waterColor;

                        var button = new Button
                        {
                            BackgroundColor = bgColor
                        };
                        botonesIA.Add((i, j), button);

                        JugadorTableroGrid.Add(button, i + 1, j + 1);
                    }
                    else
                    {
                        var button = new Button
                        {
                            BackgroundColor = undiscoveredColor,
                            CommandParameter = new Tuple<int, int>(i, j)
                        };

                        button.Clicked += (sender, e) =>
                        {

                            var btn = sender as Button;
                            var position = (Tuple<int, int>)btn.CommandParameter;
                            int row = position.Item1;
                            int column = position.Item2;

                            // Función que deseas ejecutar
                            Seleccion(btn, row, column);
                        };
                        botonesJugador.Add((i, j), button);

                        IATableroGrid.Add(button, i + 1, j + 1);
                    }
                }
            }

            ActualizarPuntos();
        }

        /// <summary>
        /// Maneja la selección de una casilla del tablero.
        /// </summary>
        /// <param name="btn">Botón pulsado.</param>
        /// <param name="row">Fila del botón.</param>
        /// <param name="column">Columna del botón.</param>
        public void Seleccion(Button btn, int row, int column)
        {
            string str = iaTab.Jugada(row, column, out List < (int x, int y) > barcoHundido);

            if (str == null)
            {

            }
            else if (str.Equals("Agua"))
            {
                btn.BackgroundColor = waterColor;
                btn.Text = "X";
                btn.TextColor = blackText;
                TurnoIA();
            }
            else if (str.Equals("Tocado"))
            {
                btn.BackgroundColor = shipColor;
                btn.Text = "O";
                btn.TextColor = redText;
                if (barcoHundido != null)
                    MarcarBarcoHundido(barcoHundido, true);
                TurnoIA();
            }
            else if (str.Equals("Partida finalizada"))
            {
                if (barcoHundido != null)
                    MarcarBarcoHundido(barcoHundido, true);
                FinDePartida(true);
                DisplayAlert("Partida", "Partida Finalizada!!", "OK");
            }
        }

        /// <summary>
        /// Juega un turno completo de la IA. Selecciona una casilla y revela el resultado en interfaz.
        /// </summary>
        private void TurnoIA()
        {
            (int x, int y) casillaSeleccionada = jugadorTab.SeleccionarCasilla();
            string str = jugadorTab.Jugada(casillaSeleccionada.x, casillaSeleccionada.y, out List<(int x, int y)> barcoHundido);

            if (barcoHundido != null)
                MarcarBarcoHundido(barcoHundido, false);

            if (str.Equals("Agua"))
            {
                botonesIA[(casillaSeleccionada.x, casillaSeleccionada.y)].Text = "X";
                botonesIA[(casillaSeleccionada.x, casillaSeleccionada.y)].TextColor = blackText;
            }
            else if (str.Equals("Tocado"))
            {
                botonesIA[(casillaSeleccionada.x, casillaSeleccionada.y)].Text = "O";
                botonesIA[(casillaSeleccionada.x, casillaSeleccionada.y)].TextColor = redText;
            }
            else if (str.Equals("Partida finalizada"))
            {
                botonesIA[(casillaSeleccionada.x, casillaSeleccionada.y)].Text = "O";
                botonesIA[(casillaSeleccionada.x, casillaSeleccionada.y)].TextColor = redText;
                FinDePartida(false);
                DisplayAlert("Partida", "Partida Finalizada!!", "OK");
            }
            ActualizarPuntos();
        }

        /// <summary>
        /// Actualiza el número de puntos restantes de cada jugador.
        /// </summary>
        private void ActualizarPuntos()
        {
            FlotaJugador.Text = "Puntos restantes: " + jugadorTab.PuntosRestantes;
            FlotaIA.Text = "Puntos restantes: " + iaTab.PuntosRestantes;
        }

        /// <summary>
        /// Cambia el color de los botones de un barco para mostrarlo como hundido.
        /// </summary>
        /// <param name="puntosBarco">Lista de posiciones de los botones que conforman el barco.</param>
        /// <param name="tableroJugador">Debe marcarse como verdadero cuando el barco está en el tablero del jugador.</param>
        private void MarcarBarcoHundido(List<(int x, int y)> puntosBarco, bool tableroJugador)
        {
            foreach (var punto in puntosBarco) 
            {
                if(tableroJugador)
                    botonesJugador[punto].BackgroundColor = sunkenShipColor;
                else
                    botonesIA[punto].BackgroundColor = sunkenShipColor;
            }
        }

        /// <summary>
        /// Aumenta el contador de victorias del ganador y muestra los elementos de final de partida.
        /// </summary>
        /// <param name="victoriaJugador">Debe marcarse como verdadero cuando gana el jugador.</param>
        private void FinDePartida(bool victoriaJugador)
        {
            if (victoriaJugador)
                victoriasJugador++;
            else
                victoriasIA++;

            MostrarFin();
        }

        /// <summary>
        /// Crea y muestra los elementos de final de partida.
        /// </summary>
        private void MostrarFin()
        {
            var button = new Button
            {
                Text = "Jugar otra vez",
            };

            button.Clicked += NuevaPartida;

            var jugadorText = new Label
            {
                Text = "Victorias jugador: " + victoriasJugador,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            var iaText = new Label
            {
                Text = "Victorias IA: " + victoriasIA,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            finGrid = new Grid
            {
                Padding = new Thickness(30, 0),

                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Star },
                    new RowDefinition { Height = GridLength.Star },
                    new RowDefinition { Height = GridLength.Star }
                },

                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };

            finGrid.Add(button, 0, 0);
            finGrid.Add(jugadorText, 0, 1);
            finGrid.Add(iaText, 0, 2);

            FlexLayout.SetOrder((IView)finGrid, 0);
            FlexLayout.Children.Add(finGrid);
        }

        /// <summary>
        /// Reinicia los tableros y genera una nueva partida.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NuevaPartida(object? sender, EventArgs e)
        {
            FlexLayout.Remove(finGrid);

            botonesIA.Clear();
            botonesJugador.Clear();

            jugadorTab.TableroLimpio();
            iaTab.TableroLimpio();

            jugadorTab.GenerarTablero();
            iaTab.GenerarTablero();

            InicializarTablero(jugadorTab, false);
            InicializarTablero(iaTab, true);
        }
    }
}