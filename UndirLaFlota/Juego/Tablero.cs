

using System.Collections.Generic;

namespace UndirLaFlota.Juego;

public class Tablero
{
    protected List<(int x, int y)> casillasJugadas;
    public List<List<int>> TableroList { get; set; }
    protected List<int> Puntos;
    protected List<List<(int x, int y)>> Barcos;
    protected int aciertos = 0;
    protected int TotalPuntos;
    public int Dim;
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

    public void GenerarTablero()
    {
        foreach (int i in Puntos)
        {
            GenerarBarco(i);
        }
    }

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