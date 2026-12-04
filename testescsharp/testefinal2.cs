using System;
using System.Collections.Generic;
using System.Linq;

class Notas
{
    private List<double> _notas;
    
    private int _data

    private string _nome;
    
    private string _materia;

    private double _media;

    public Notas(List<double> notas, int data, string nome, string materia)
    {
        _notas = notas;

        _data = data;

        _nome = nome;

        _materia = materia;

        _media = media;
    }
    public string obterNome()
    {
        return _nome;
    }

    public string obterMateria()
    {
        return _materia;
    }

    public int data()
    {
        return _data;
    }

    // fazer media
    public double media()
    {
        double soma = 0;

        foreach (double nota in _notas)

        {

            soma += nota;

        }


        if (_notas.Count == 0)
        {

            return 0;

        }

        return soma / _notas.Count;

    }

    // mostrar boletim
    public void exibirBoletim()
    {
        Console.WriteLine($"Aluno: {_nome}");

        Console.WriteLine($"Materia: {_materia}");

        Console.WriteLine($"Data: {_data}");


        for (int i = 0; i < _notas.Count; i++)

        {

            Console.WriteLine($"Nota {i + 1}: {_notas[i]}");

        }

        if (_notas.Count == 0)

        {

            Console.WriteLine("Sem notas cadastradas.");

            return;

        }

        double media = Media();

        Console.WriteLine($"Media: {media:F2}");

        if (media >= 6)

        {

            Console.WriteLine("Aluno aprovado!");

        }

        else if (media >= 4)
        
        {

            Console.WriteLine("Aluno em recuperacao!");

        } else {

            Console.WriteLine("Aluno reprovado!");
        }


    }


    // apagar nota 
    public void ApagarNotas()
    {
        if (_notas.Count == 0)

        {

            Console.WriteLine("não existem notas cadastradas.");

            return;

        }

        for (int i = 0; i < _notas.Count; i++)

        {

            Console.WriteLine($"{i + 1} - Nota: {_notas[i]}");

        }

        Console.Write("qual nota deseja apagar?: ");

        int opcao = int.Parse(Console.ReadLine());

        if (opcao >= 1 && opcao <= _notas.Count)

        {

            _notas.RemoveAt(opcao - 1);

            Console.WriteLine("nota removida com sucesso");

            Console.WriteLine($"nova media: {Media():F2}");

        } else {

            Console.WriteLine("opção invalida");
        }

    }

    // apagar TUDO
    public void ApagarTodasNotas()
    {
        _notas.Clear();

        Console.WriteLine("todas as notas foram apagadas.");
    }

    // escolher nota
    public static int EscolherQntsNotas()
    {
        int quantidade;

        Console.Write("quantas notas deseja registrar?: ");
        quantidade = int.Parse(Console.ReadLine());    
        
        while (quantidade <= 0) 
        {
            Console.WriteLine("Quantidade de notas invalidas, digite um numero maior que 1: ");
            quantidade = int.Parse(Console.ReadLine());
        }

        return quantidade;
        
    }

    // juntar notas e strings
    public static Notas IntegrarNotas()
    {
        Console.Write("Digite o seu nome: ");
        string nome = Console.Readline();

        Console.Write("Coloque a data: ");
        int data = int.Parse(Console.ReadLine());

        Console.Write("Coloque a materia: ");
        int data = int.Parse(Console.ReadLine());

        
    
        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine();

        Console.Write("Coloque a data: ");
        int data = int.Parse(Console.ReadLine());

        Console.Write("Coloque a materia: ");
        string materia = Console.ReadLine();

        int quantidade = EscolherQntsNotas();

        List<double> notas = new List<double>();

        for (int i = 0; i < quantidade; i++)
        {
            Console.Write($"Digite a nota {i + 1}: ");
            double nota = double.Parse(Console.ReadLine());

            while (nota < 0 || nota > 10)
            {
                Console.Write("Nota invalida. Digite novamente: ");
                nota = double.Parse(Console.ReadLine());
            }

            notas.Add(nota);
        }

        Console.WriteLine("Notas registradas com sucesso!");

        return new Notas(notas, data, nome, materia);
    }

}

class Program
{
    static void Cabecalho()
    {
        Console.WriteLine("****************************");
        Console.WriteLine("*    SISTEMA DE NOTAS      *");
        Console.WriteLine("****************************");
    }

    static void Main()
    {
        bool continuar = true;

        List<Notas> listaBoletins = new List<Notas>();

        while (continuar)
        {
            Console.Clear();
            Cabecalho();

            Console.WriteLine("1 - Registrar notas");
            Console.WriteLine("2 - Ver boletins");
            Console.WriteLine("3 - Apagar notas");
            Console.WriteLine("0 - Sair");

            Console.Write("Digite a opcao: ");

            int opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:

                    Notas boletim = Notas.IntegrarNotas();

                    listaBoletins.Add(boletim);

                    break;

                case 2:

                    foreach (Notas registro in listaBoletins)
                    {
                        registro.exibirBoletim();

                        Console.WriteLine("----------------");
                    }

                    break;

                case 3:

                    for (int i = 0; i < listaBoletins.Count; i++)
                    {
                        Console.WriteLine($"Boletim {i + 1}:");

                        listaBoletins[i].exibirBoletim();
                    }

                    Console.Write("Escolha o boletim: ");
                    int escolha = int.Parse(Console.ReadLine());

                    if (escolha >= 1 && escolha <= listaBoletins.Count)
                    {
                        listaBoletins[escolha - 1].ApagarNotas();
                    }
                    else
                    {
                        Console.WriteLine("boletim invalido.");
                    }

                    break;

                case 0:

                    continuar = false;

                    break;

                default:

                    Console.WriteLine("opção invalida");

                    break;
            }

            if (continuar)
            {
                Console.WriteLine("\nPressione *enter* para continuar.");
                Console.ReadLine();
            }
        }
    }
}