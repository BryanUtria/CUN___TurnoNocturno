using System;

class Bicho
{
    public int X;
    public int Y;
    public string Tipo;
    public int Hp;

    public Bicho(int x, int y, string tipo)
    {
        X = x;
        Y = y;
        Tipo = tipo;
        Hp = (tipo == "tanque") ? 3 : 1;
    }

    public void Actualizar(int frame, Random rnd)
    {
        if (Tipo == "lento")
        {
            if (frame % 6 == 0) Y++;
        }
        else if (Tipo == "rapido")
        {
            if (frame % 3 == 0)
            {
                Y++;
                X += rnd.Next(-1, 2);
                if (X < 1) X = 1;
                if (X > 38) X = 38;
            }
        }
        else if (Tipo == "tanque")
        {
            if (frame % 9 == 0) Y++;
        }
    }

    public bool RecibirDano()
    {
        Hp--;
        return Hp <= 0;
    }

    public int Puntos()
    {
        if (Tipo == "lento") return 10;
        if (Tipo == "rapido") return 20;
        if (Tipo == "tanque") return 50;
        return 0;
    }

    public char Simbolo()
    {
        if (Tipo == "lento") return 'b';
        if (Tipo == "rapido") return 'B';
        if (Tipo == "tanque") return 'M';
        return '?';
    }
}