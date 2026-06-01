using Microsoft.Maui.Controls;
using UndirLaFlota.Juego;

namespace UndirLaFlota
{
    public partial class MainPage : ContentPage
    {
        private TableroIA jugadorTab;
        private Tablero iaTab;

        private Color waterColor = new Color(30, 227, 220);
        private Color shipColor = new Color(91, 120, 119);
        private Color undiscoveredColor = new Color(173, 172, 165);
        private Color redText = new Color(255, 17, 0);
        private Color blackText = new Color(6, 54, 52);


        private Dictionary<(int x, int y), Button> botonesIA;

        public MainPage()
        {
            botonesIA = new Dictionary<(int x, int y), Button>();

            jugadorTab = new TableroIA();
            iaTab = new Tablero();

            InitializeComponent();

            InicializarTablero(jugadorTab, false);
            InicializarTablero(iaTab, true);
        }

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

                        IATableroGrid.Add(button, i + 1, j + 1);
                    }
                }
            }
        }

        public void Seleccion(Button btn, int row, int column)
        {
            string str = iaTab.Jugada(row, column);
            if (str == null)
            {

            }
            else if (str.Equals("Agua"))
            {
                btn.BackgroundColor = waterColor;
                TurnoIA();
            }
            else if (str.Equals("Tocado"))
            {
                btn.BackgroundColor = shipColor;
                TurnoIA();
            }
            
            else if (str.Equals("Partida finalizada"))
            {
                DisplayAlert("Partida", "Partida Finalizada!!", "OK");
            }
        }

        private void TurnoIA()
        {
            (int x, int y) casillaSeleccionada = jugadorTab.SeleccionarCasilla();
            string str = jugadorTab.Jugada(casillaSeleccionada.x, casillaSeleccionada.y);

            if (str.Equals("Agua"))
            {
                botonesIA[(casillaSeleccionada.x, casillaSeleccionada.y)].Text = "O";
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
                DisplayAlert("Partida", "Partida Finalizada!!", "OK");
            }
        }
    }
}