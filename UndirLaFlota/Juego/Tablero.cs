

using System.Collections.Generic;

namespace UndirLaFlota.Juego;

public class Tablero
{

    /// <summary>
    /// Lista de casillas que ya han sido seleccionadas.
    /// </summary>
    protected List<(int x, int y)> casillasJugadas;
    /// <summary>
    /// Contiene todas las casillas del tablero.
    /// </summary>
    public List<List<int>> TableroList { get; set; }
    /// <summary>
    /// Contiene el registro de puntos de impacto (barcos) añadidos al tablero.
    /// </summary>
    protected List<int> Puntos;

    /// <summary>
    /// Contiene una lista de puntos por cada barco.
    /// </summary>
    protected List<List<(int x, int y)>> Barcos;
    protected int aciertos = 0;
    protected int TotalPuntos;
    public int Dim;
    /// <summary>
    /// Puntos de impacto restantes.
    /// </summary>
    public int PuntosRestantes {  get { return TotalPuntos - aciertos; } }

    public Tablero()
    {
        Dim = 10;
        casillasJugadas = new List<(int x, int y)>();
        TableroList = new List<List<int>>();
        Barcos = new List<List<(int x, int y)>>();
        Puntos= new List<int>();
        Puntos.Add(6);
        Puntos.Add(5);
        Puntos.Add(3);
        Puntos.Add(3);
        Puntos.Add(2);
        foreach (int i in Puntos)
        {
            TotalPuntos += i;
        }
        
        TableroLimpio();
        GenerarTablero();
    }

    /// <summary>
    /// Genera los barcos en el tablero.
    /// </summary>
    public void GenerarTablero()
    {
        foreach (int i in Puntos)
        {
            GenerarBarco(i);
        }
    }

    /// <summary>
    /// Genera un barco de forma aleatoria.
    /// </summary>
    /// <param name="tamano">Tamaño del barco.</param>
    private void GenerarBarco(int tamano)
    {
        Random random = new Random();
        int x=0; 
        int y=0; 
        int dir=0;
        int P_x=0;
        int P_y=0;
        bool entra = false;
        int pos;
        while (!entra)
        {
            entra = true;
            x = random.Next(0, Dim); 
            y = random.Next(0, Dim); 
            dir = random.Next(0, 3);
            P_x = x;
            P_y = y;
            pos = 0;
            while (pos<tamano)
            {
                if (P_x<0 || P_x>=Dim || P_y<0 || P_y>=Dim)
                {
                    entra = false;
                    break;
                }
                else if (TableroList[P_x][P_y] != 0)
                {
                    entra = false;
                    break;
                }

                switch (dir)
                {
                    case 0:
                        P_x++;
                        break;
                    case 1:
                        P_x--;
                        break;
                    case 2:
                        P_y++;
                        break;
                    case 3:
                        P_y--;
                        break;
                }
                pos++;
            }
        }
        P_x = x;
        P_y = y;
        if (entra)
        {
            pos = 0;

            List<(int x, int y)> puntosBarco = new List<(int x, int y)>();

            while (pos<tamano)
            {
                TableroList[P_x][P_y] = 2;
                puntosBarco.Add((P_x, P_y));
                switch (dir)
                {
                    case 0:
                        P_x++;
                        break;
                    case 1:
                        P_x--;
                        break;
                    case 2:
                        P_y++;
                        break;
                    case 3:
                        P_y--;
                        break;
                }
                
                pos++;
            }

            Barcos.Add(puntosBarco);
        }
    }

    /// <summary>
    /// Reinicia el tablero y las listas.
    /// </summary>
    public virtual void TableroLimpio()
    {
        aciertos = 0;
        casillasJugadas = new List<(int x, int y)>();
        TableroList = new List<List<int>>();
        Barcos = new List<List<(int x, int y)>>();
        for (int i = 0; i < Dim; i++)
        {
            TableroList.Add(new List<int>());
            for (int j = 0; j < Dim; j++)
            {
                TableroList[i].Add(0);
            }
        }
    }

    /// <summary>
    /// Realiza la jugada en la posición indicada.
    /// </summary>
    /// <param name="x">Columna de la jugada.</param>
    /// <param name="y">Fila de la jugada.</param>
    /// <param name="barcoHundido">Lista de puntos que componen el barco hundido en esta jugada. Devuelve null si no se hunde ningún barco.</param>
    /// <returns>"Agua" si no impacta. "Hundido" si impacta. "Partida finalizada" si se cumple la condición de victoria. null si la jugada es inválida.</returns>
    public virtual string Jugada(int x, int y, out List<(int x, int y)> barcoHundido)
    {
        barcoHundido = null;
        casillasJugadas.Add((x, y));

        if (TableroList[x][y] == 0)
        {
            TableroList[x][y] = 1;
            return "Agua";
        }else if (TableroList[x][y] == 1 || TableroList[x][y] == 3)
        {
            return null;
        }
        else if (TableroList[x][y] == 2)
        {
            barcoHundido = ComprobarBarco(x, y);
            aciertos ++;
            TableroList[x][y] = 3;
            if ( aciertos >= TotalPuntos )
            {
                return "Partida finalizada";
            }
            return "Tocado";
        }
        return null;
    }

    /// <summary>
    /// Comprueba si el barco ubicado en la posición dada está hundido.
    /// </summary>
    /// <param name="x">Columna del barco.</param>
    /// <param name="y">Fila del barco.</param>
    /// <returns>Lista de puntos que componen el barco. null si no hay barco o no está hundido.</returns>
    private List<(int x, int y)> ComprobarBarco(int x, int y)
    {
        foreach(var listaPuntos in Barcos)
        {
            if (listaPuntos.Contains((x, y)))
            {
                foreach (var punto in listaPuntos)
                {
                    if (!casillasJugadas.Contains(punto))
                        return null;
                } 
                return listaPuntos;
            }
        }

        return null;
    }
}