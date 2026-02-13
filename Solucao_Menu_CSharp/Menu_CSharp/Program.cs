using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Console;

namespace Menu_C_Sharp
{
    internal class Program
    {
        static void Janela(int linhaInicio, int colunaInicio, int linhaFim, int colunaFim, char estilo, ConsoleColor cor)
        {
            BackgroundColor = cor;

            string cantoSuperiorEsquerdo = "", cantoSuperiorDireito = "", cantoInferiorEsquerdo = "", cantoInferiorDireito = "";
            string linhaVertical = "", linhaHorizontal = "", linhaVerticalDupla = "", linhaHorizontalDupla = "";

            switch (estilo)
            {
                case 'b':
                    cantoSuperiorEsquerdo = "█";
                    cantoSuperiorDireito = "█";
                    linhaVertical = "█";
                    linhaHorizontal = "▀";
                    cantoInferiorEsquerdo = "█";
                    cantoInferiorDireito = "█";
                    linhaVerticalDupla = "█";
                    linhaHorizontalDupla = "█";
                    break;
                case 's':
                    cantoSuperiorEsquerdo = "┌";
                    cantoSuperiorDireito = "┐";
                    linhaVertical = "│";
                    linhaHorizontal = "─";
                    cantoInferiorEsquerdo = "└";
                    cantoInferiorDireito = "┘";
                    linhaVerticalDupla = "├";
                    linhaHorizontalDupla = "┤";
                    break;
                default:
                    cantoSuperiorEsquerdo = "╔";
                    cantoSuperiorDireito = "╗";
                    cantoInferiorEsquerdo = "╚";
                    cantoInferiorDireito = "╝";
                    linhaVertical = "║";
                    linhaHorizontal = "═";
                    linhaVerticalDupla = "╠";
                    linhaHorizontalDupla = "╣";
                    break;
            }

            for (int coluna = colunaInicio; coluna <= colunaFim; coluna++)
            {
                for (int linha = linhaInicio; linha <= linhaFim; linha++)
                {
                    SetCursorPosition(linha, coluna);
                    Write(" ");
                }
            }

            for (int linha = linhaInicio; linha < linhaFim; linha++)
            {
                SetCursorPosition(linha, colunaInicio);
                Write(linhaHorizontal);

                SetCursorPosition(linha, colunaFim);
                Write(linhaHorizontal);
            }

            for (int coluna = colunaInicio; coluna < colunaFim; coluna++)
            {
                SetCursorPosition(linhaInicio, coluna);
                Write(linhaVertical);

                SetCursorPosition(linhaFim, coluna);
                Write(linhaVertical);
            }

            SetCursorPosition(linhaInicio, colunaInicio);
            Write(cantoSuperiorEsquerdo);

            SetCursorPosition(linhaFim, colunaInicio);
            Write(cantoSuperiorDireito);

            SetCursorPosition(linhaInicio, colunaFim);
            Write(cantoInferiorEsquerdo);

            SetCursorPosition(linhaFim, colunaFim);
            Write(cantoInferiorDireito);
        }

        static void Main(string[] args)
        {
            int opcao = 0;

            do
            {
                ForegroundColor = ConsoleColor.Yellow;
                BackgroundColor = ConsoleColor.DarkGray;
                Clear();

                Janela(20, 0, 60, 13, 'd', ConsoleColor.DarkGray);

                SetCursorPosition(25, 1);
                Write("M E N U  P R I N C I P A L");
                SetCursorPosition(0, 2);
                SetCursorPosition(25, 5); Write("[1] Menu de Vetores");
                SetCursorPosition(25, 6); Write("[2] Adivinhe o número");
                SetCursorPosition(25, 7); Write("[3] Tabuada");
                SetCursorPosition(25, 8); Write("[4] Média aritimética");
                SetCursorPosition(25, 9); Write("[5] Encerrar programa");
                SetCursorPosition(0, 11);
                SetCursorPosition(25, 12);
                Write("Digite sua opção: ");
                opcao = int.Parse(ReadLine());
                switch (opcao)
                {
                    case 1:
                        menuVetores();
                        break;

                    case 2:
                        adivinhaNumero();
                        break;

                    case 3:
                        tabuada();
                        break;

                    case 4:
                        mediaAritmetica();
                        break;

                    case 5:
                        break;

                    default:
                        SetCursorPosition(28, 15);
                        Write("OPÇÃO INVÁLIDA");
                        Thread.Sleep(1000);
                        break;

                }
            } while (opcao != 5);

            void menuVetores()
            {
                int opcaoVetores = 0;

                do
                {
                    ForegroundColor = ConsoleColor.Yellow;
                    BackgroundColor = ConsoleColor.DarkGray;
                    Clear();

                    Janela(20, 0, 60, 13, 'd', ConsoleColor.DarkGray);

                    SetCursorPosition(25, 1);
                    Write("M E N U  V E T O R E S");
                    SetCursorPosition(0, 2);
                    SetCursorPosition(25, 5); Write("[1] Consultar Dia/Mês");
                    SetCursorPosition(25, 6); Write("[2] Consultar Sigla/Estado");
                    SetCursorPosition(25, 7); Write("[3] Número extenso (0-1000)");
                    SetCursorPosition(25, 8); Write("[4] Ordena Vetor");
                    SetCursorPosition(25, 9); Write("[5] Voltar");
                    SetCursorPosition(0, 11);
                    SetCursorPosition(25, 12);
                    Write("Digite sua opção: ");
                    opcaoVetores = int.Parse(ReadLine());

                    switch (opcaoVetores)
                    {
                        case 1:
                            diaMes();
                            break;

                        case 2:
                            siglasEstados();
                            break;

                        case 3:
                            numeroExtenso();
                            break;

                        case 4:
                            bubbleSort();
                            break;

                        case 5:
                            break;

                        default:
                            SetCursorPosition(28, 15);
                            Write("OPÇÃO INVÁLIDA");
                            Thread.Sleep(1000);
                            break;

                    }
                } while (opcaoVetores != 5);
            }

            void adivinhaNumero()
            {
                Random random = new Random();
                string nivel = "", desejaContinuar = "";
                int tentativasMaximas = 0, numeroSorteado = 0, palpite = 0, tentativasRestantes = 0;
                int[] tentativas = new int[100];
                int contadorTentativas = 0;
                bool acertou = false;

                do
                {
                    Clear();
                    Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);

                    do
                    {
                        SetCursorPosition(25, 3); WriteLine("Escolha o nível:");
                        SetCursorPosition(25, 5); WriteLine("Nível 1");
                        SetCursorPosition(25, 6); WriteLine("Nível 2");
                        SetCursorPosition(25, 7); WriteLine("Nível 3");
                        SetCursorPosition(25, 9); Write("Opção: ");
                        nivel = ReadLine();

                        switch (nivel)
                        {
                            case "1":
                                tentativasMaximas = -1;
                                numeroSorteado = random.Next(1, 11);
                                break;
                            case "2":
                                tentativasMaximas = 15;
                                numeroSorteado = random.Next(1, 51);
                                break;
                            case "3":
                                tentativasMaximas = 10;
                                numeroSorteado = random.Next(1, 101);
                                break;
                            default:
                                SetCursorPosition(25, 12); WriteLine("Opção inválida. Digite 1, 2 ou 3.");
                                Thread.Sleep(2000);
                                Clear();
                                Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);
                                continue;
                        }
                        break;
                    } while (true);

                    tentativasRestantes = tentativasMaximas;
                    contadorTentativas = 0;
                    acertou = false;
                    Clear();
                    Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);

                    while ((tentativasRestantes > 0 || tentativasMaximas == -1) && !acertou)
                    {
                        SetCursorPosition(25, 3); Write($"Tentativa {contadorTentativas + 1}");
                        if (tentativasMaximas != -1)
                        {
                            Write($" de {tentativasMaximas}");
                        }
                        SetCursorPosition(25, 5); Write("Digite seu palpite: ");

                        if (int.TryParse(ReadLine(), out palpite))
                        {
                            tentativas[contadorTentativas] = palpite;
                            contadorTentativas++;

                            if (palpite == numeroSorteado)
                            {
                                acertou = true;
                                SetCursorPosition(25, 7); WriteLine($"Parabéns! Acertou em {contadorTentativas} tentativa(s)!");
                                Thread.Sleep(2000);
                            }
                            else
                            {
                                SetCursorPosition(25, 7); WriteLine(palpite < numeroSorteado ?
                                    $"Dica: É maior que {palpite}" :
                                    $"Dica: É menor que {palpite}");

                                if (tentativasMaximas != -1)
                                {
                                    tentativasRestantes--;
                                    SetCursorPosition(25, 9); WriteLine($"Tentativas restantes: {tentativasRestantes}");
                                }
                                Thread.Sleep(2000);
                                Clear();
                                Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);
                            }
                        }
                        else
                        {
                            SetCursorPosition(25, 7); WriteLine("Por favor, digite um número válido.");
                            Thread.Sleep(1000);
                        }
                    }

                    if (!acertou)
                    {
                        SetCursorPosition(25, 7); WriteLine($"Fim das tentativas! O número era: {numeroSorteado}");
                        Thread.Sleep(2000);
                    }

                    SetCursorPosition(25, 9); Write("Histórico de palpites: ");
                    for (int i = 0; i < contadorTentativas; i++)
                    {
                        Write($"{tentativas[i]} ");
                    }
                    WriteLine("\n");

                    do
                    {
                        SetCursorPosition(25, 11); Write("Deseja continuar? [Sim/Não]: ");
                        desejaContinuar = ReadLine()?.Trim() ?? "";
                    } while (string.IsNullOrEmpty(desejaContinuar));

                } while (desejaContinuar.Equals("sim", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("s", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("ss", StringComparison.OrdinalIgnoreCase));

                Clear();
                Janela(20, 7, 60, 10, 'd', ConsoleColor.DarkGray);
                SetCursorPosition(25, 8); WriteLine("Entendo.");
                SetCursorPosition(25, 9); WriteLine("Até a próxima! :)");
                Thread.Sleep(2000);
            }

            void tabuada()
            {
                string desejaContinuar = "";

                do
                {
                    Clear();
                    Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);

                    int numero = 0;
                    bool numeroValido = false;

                    do
                    {
                        SetCursorPosition(25, 5); Write("Digite um número para ver a sua tabuada até 10: ");
                        if (int.TryParse(ReadLine(), out numero))
                        {
                            numeroValido = true;
                        }
                        else
                        {
                            SetCursorPosition(25, 7); WriteLine("Por favor, digite um número válido.");
                            Thread.Sleep(1000);
                            Clear();
                            Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);
                        }
                    } while (!numeroValido);

                    Clear();
                    Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);
                    SetCursorPosition(25, 3); WriteLine($"Tabuada do {numero} até 10");
                    WriteLine();

                    for (int i = 1; i <= 10; i++)
                    {
                        SetCursorPosition(25, 5 + i); WriteLine($"{numero} x {i} = {numero * i}");
                        Thread.Sleep(200);
                    }

                    WriteLine();

                    do
                    {
                        SetCursorPosition(25, 17); Write("Deseja ver outra tabuada? [Sim/Não]: ");
                        desejaContinuar = ReadLine()?.Trim() ?? "";
                    } while (string.IsNullOrEmpty(desejaContinuar));

                } while (desejaContinuar.Equals("sim", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("s", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("ss", StringComparison.OrdinalIgnoreCase));

                Clear();
                Janela(20, 7, 60, 10, 'd', ConsoleColor.DarkGray);
                SetCursorPosition(25, 8); WriteLine("Entendo.");
                SetCursorPosition(25, 9); WriteLine("Até a próxima! :)");
                Thread.Sleep(2000);
            }

            void mediaAritmetica()
            {
                string desejaContinuar = "";

                do
                {
                    Clear();
                    Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);

                    double[] numeros = new double[4];
                    bool numerosValidos = false;

                    do
                    {
                        SetCursorPosition(25, 3); WriteLine("Digite 4 números:");

                        for (int i = 0; i < 4; i++)
                        {
                            SetCursorPosition(25, 5 + i); Write($"Número {i + 1}: ");
                            if (!double.TryParse(ReadLine(), out numeros[i]))
                            {
                                SetCursorPosition(25, 10); WriteLine("Por favor, digite um número válido.");
                                Thread.Sleep(1000);
                                Clear();
                                Janela(15, 0, 65, 20, 's', ConsoleColor.DarkGray);
                                numerosValidos = false;
                                break;
                            }
                            numerosValidos = true;
                        }

                    } while (!numerosValidos);

                    double soma = 0;
                    foreach (double numero in numeros)
                    {
                        soma += numero;
                    }

                    double media = soma / 4;

                    Clear();
                    Janela(15, 0, 65, 15, 's', ConsoleColor.DarkGray);
                    WriteLine();
                    SetCursorPosition(25, 3); WriteLine($"Números informados: {numeros[0]}, {numeros[1]}, {numeros[2]}, {numeros[3]}");
                    SetCursorPosition(25, 5); WriteLine($"Soma dos números: {soma}");
                    SetCursorPosition(25, 7); WriteLine($"Média aritmética: {media:F2}");
                    WriteLine();

                    do
                    {
                        SetCursorPosition(25, 9); Write("Deseja calcular outra média? [Sim/Não]: ");
                        desejaContinuar = ReadLine()?.Trim() ?? "";
                    } while (string.IsNullOrEmpty(desejaContinuar));

                } while (desejaContinuar.Equals("sim", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("s", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("ss", StringComparison.OrdinalIgnoreCase));

                Clear();
                Janela(20, 7, 60, 10, 'd', ConsoleColor.DarkGray);
                SetCursorPosition(25, 8); WriteLine("Entendo.");
                SetCursorPosition(25, 9); WriteLine("Até a próxima! :)");
                Thread.Sleep(2000);
            }

            void diaMes()
            {
                string[] dia = new string[] { "", "Domingo", "Segunda-Feira", "Terça-feira", "Quarta-feira", "Quinta-feira", "Sexta-feira", "Sábado" };
                string[] mes = new string[] { "", "Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho", "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro" };
                string desejaContinuar = "";

                do
                {
                    Clear();
                    Janela(15, 0, 65, 15, 's', ConsoleColor.DarkGray);

                    SetCursorPosition(25, 3); WriteLine("[1] Dias da Semana");
                    SetCursorPosition(25, 5); WriteLine("[2] Meses");
                    SetCursorPosition(25, 7); Write("Opção: ");

                    if (int.TryParse(ReadLine(), out int opcaoData))
                    {
                        switch (opcaoData)
                        {
                            case 1:
                                Clear();
                                Janela(15, 0, 65, 15, 's', ConsoleColor.DarkGray);
                                SetCursorPosition(25, 3); WriteLine("Ótimo agora informe um número de 1 a 7");
                                SetCursorPosition(25, 5); Write("Número: ");
                                if (int.TryParse(ReadLine(), out int n) && n >= 1 && n <= 7)
                                {
                                    SetCursorPosition(25, 7); WriteLine($"{n} corresponde a {dia[n]}");
                                }
                                else
                                {
                                    SetCursorPosition(25, 7); WriteLine("OPÇÃO INVÁLIDA");
                                    Thread.Sleep(2000);
                                }
                                break;

                            case 2:
                                Clear();
                                Janela(15, 0, 65, 15, 's', ConsoleColor.DarkGray);
                                SetCursorPosition(25, 3); WriteLine("Ótimo agora informe um número de 1 a 12");
                                SetCursorPosition(25, 5); Write("Número: ");
                                if (int.TryParse(ReadLine(), out int m) && m >= 1 && m <= 12)
                                {
                                    SetCursorPosition(25, 7); WriteLine($"{m} corresponde a {mes[m]}");
                                }
                                else
                                {
                                    SetCursorPosition(25, 7); WriteLine("OPÇÃO INVÁLIDA");
                                    Thread.Sleep(2000);
                                }
                                break;

                            default:
                                SetCursorPosition(25, 7); WriteLine("OPÇÃO INVÁLIDA");
                                Thread.Sleep(2000);
                                break;
                        }
                    }
                    else
                    {
                        SetCursorPosition(25, 7); WriteLine("OPÇÃO INVÁLIDA");
                        Thread.Sleep(2000);
                    }

                    SetCursorPosition(25, 9); Write("Deseja continuar? [Sim/Não]: ");
                    desejaContinuar = ReadLine()?.Trim() ?? "";

                } while (desejaContinuar.Equals("sim", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("s", StringComparison.OrdinalIgnoreCase));

                Clear();
                Janela(20, 7, 60, 10, 'd', ConsoleColor.DarkGray);
                SetCursorPosition(25, 8); WriteLine("Entendo.");
                SetCursorPosition(25, 9); WriteLine("Até a próxima! :)");
                Thread.Sleep(2000);
            }

            void siglasEstados()
            {
                string[] siglas = {
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA",
        "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN",
        "RS", "RO", "RR", "SC", "SP", "SE", "TO"
    };

                string[] estados = {
        "Acre", "Alagoas", "Amapá", "Amazonas", "Bahia", "Ceará",
        "Distrito Federal", "Espírito Santo", "Goiás", "Maranhão",
        "Mato Grosso", "Mato Grosso do Sul", "Minas Gerais", "Pará",
        "Paraíba", "Paraná", "Pernambuso", "Piauí", "Rio de Janeiro",
        "Rio Grande do Norte", "Rio Grande do Sul", "Rondônia", "Roraima",
        "Santa Catarina", "São Paulo", "Sergipe", "Tocantins"
    };

                string entrada = "", desejaContinuar = "";
                bool encontrado;

                do
                {
                    encontrado = false;
                    Clear();
                    Janela(15, 0, 65, 15, 's', ConsoleColor.DarkGray);

                    SetCursorPosition(25, 3); Write("Diga o nome do estado(inicial maiúscula)");
                    SetCursorPosition(25, 4); Write("ou a sigla (maiúscula)");
                    entrada = ReadLine()?.Trim() ?? "";

                    for (int i = 0; i < 27; i++)
                    {
                        if (entrada == siglas[i])
                        {
                            SetCursorPosition(25, 5); WriteLine($"{siglas[i]} corresponde a {estados[i]}.");
                            encontrado = true;
                            break;
                        }
                    }

                    if (!encontrado)
                    {
                        for (int i = 0; i < 27; i++)
                        {
                            if (entrada == estados[i])
                            {
                                SetCursorPosition(25, 5); WriteLine($"{estados[i]} tem a sigla {siglas[i]}.");
                                encontrado = true;
                                break;
                            }
                        }
                    }

                    if (!encontrado)
                    {
                        SetCursorPosition(25, 5); WriteLine("Estado ou sigla inválida.");
                    }

                    Thread.Sleep(2000);

                    SetCursorPosition(25, 7); WriteLine("Deseja continuar?");
                    SetCursorPosition(25, 8); WriteLine("[Sim/Não]");
                    SetCursorPosition(25, 9); Write("Opção: ");
                    desejaContinuar = ReadLine()?.Trim() ?? "";

                } while (desejaContinuar.Equals("sim", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("s", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("ss", StringComparison.OrdinalIgnoreCase));

                Clear();
                Janela(20, 7, 60, 10, 'd', ConsoleColor.DarkGray);
                SetCursorPosition(25, 8); WriteLine("Entendo.");
                SetCursorPosition(25, 9); WriteLine("Até a próxima! :)");
                Thread.Sleep(1500);
            }

            void numeroExtenso()
            {
                string[] unidade = {"Zero", "Um", "Dois", "Três", "Quatro", "Cinco", "Seis", "Sete", "Oito", "Nove",
           "Dez", "Onze", "Doze", "Treze", "Quatorze", "Quinze", "Dezesseis", "Dezessete",
           "Dezoito", "Dezenove"};
                string[] dezena = {"", "", "Vinte", "Trinta", "Quarenta", "Cinquenta", "Sessenta", "Setenta",
          "Oitenta", "Noventa"};
                string[] centena = {"", "Cento", "Duzentos", "Trezentos", "Quatrocentos", "Quinhentos",
           "Seiscentos", "Setecentos", "Oitocentos", "Novecentos"};

                string desejaContinuar = "";

                do
                {
                    Clear();
                    Janela(15, 0, 65, 15, 's', ConsoleColor.DarkGray);

                    SetCursorPosition(25, 3); Write("Digite um número de 0-1000: ");

                    if (int.TryParse(ReadLine(), out int num))
                    {
                        string extenso = "";

                        if (num < 0 || num > 1000)
                        {
                            SetCursorPosition(25, 5); WriteLine("Número inválido!");
                        }
                        else if (num < 20)
                        {
                            extenso = unidade[num];
                            SetCursorPosition(25, 5); WriteLine(extenso);
                        }
                        else if (num < 100)
                        {
                            int numeroEsquerda = num / 10;
                            int numeroDireita = num % 10;
                            extenso = dezena[numeroEsquerda];

                            if (numeroDireita > 0)
                            {
                                extenso += " e " + unidade[numeroDireita];
                            }
                            SetCursorPosition(25, 5); WriteLine(extenso);
                        }
                        else if (num == 100)
                        {
                            SetCursorPosition(25, 5); WriteLine("Cem");
                        }
                        else if (num < 1000)
                        {
                            int numeroEsquerda = num / 100;
                            int numeroMeio = (num / 10) % 10;
                            int numeroDireita = num % 10;

                            extenso = centena[numeroEsquerda];

                            if (numeroMeio == 0 && numeroDireita == 0)
                            {
                                SetCursorPosition(25, 5); WriteLine(extenso);
                            }
                            else if (numeroMeio > 1 && numeroDireita > 0)
                            {
                                extenso += " e " + dezena[numeroMeio] + " e " + unidade[numeroDireita];
                                SetCursorPosition(25, 5); WriteLine(extenso);
                            }
                            else if (numeroMeio > 1 && numeroDireita == 0)
                            {
                                extenso += " e " + dezena[numeroMeio];
                                SetCursorPosition(25, 5); WriteLine(extenso);
                            }
                            else if (numeroMeio < 2)
                            {
                                numeroDireita = num % 100;
                                extenso += " e " + unidade[numeroDireita];
                                SetCursorPosition(25, 5); WriteLine(extenso);
                            }
                        }
                        else
                        {
                            SetCursorPosition(25, 5); WriteLine("Mil");
                        }
                    }
                    else
                    {
                        SetCursorPosition(25, 5); WriteLine("Número inválido!");
                    }

                    SetCursorPosition(25, 7); Write("Deseja continuar? [Sim/Não]: ");
                    desejaContinuar = ReadLine()?.Trim() ?? "";

                } while (desejaContinuar.Equals("sim", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("s", StringComparison.OrdinalIgnoreCase));

                Clear();
                Janela(20, 7, 60, 10, 'd', ConsoleColor.DarkGray);
                SetCursorPosition(25, 8); WriteLine("Entendo.");
                SetCursorPosition(25, 9); WriteLine("Até a próxima! :)");
                Thread.Sleep(2000);
            }

            void bubbleSort()
            {
                int[] numeros = new int[10];
                int[] indicesSorteados = new int[10];
                string opcaoOrdena = "", desejaContinuar = "";

                Clear();
                Janela(15, 0, 75, 25, 's', ConsoleColor.DarkGray);

                SetCursorPosition(25, 3); WriteLine("Digite 10 números:\n");
                for (int i = 0; i < 10; i++)
                {
                    bool numeroValido = false;
                    do
                    {
                        SetCursorPosition(25, 5 + i); Write($"Número {i + 1}: ");
                        if (int.TryParse(ReadLine(), out numeros[i]))
                        {
                            numeroValido = true;
                        }
                        else
                        {
                            SetCursorPosition(25, 16); WriteLine("Por favor, digite um número válido.");
                            Thread.Sleep(1000);
                            SetCursorPosition(25, 16); Write(new string(' ', 40));
                            SetCursorPosition(25, 5 + i); Write(new string(' ', 20));
                            SetCursorPosition(25, 5 + i); Write($"Número {i + 1}: ");
                        }
                    } while (!numeroValido);

                    indicesSorteados[i] = 0;
                }

                Clear();
                Janela(15, 0, 75, 25, 's', ConsoleColor.DarkGray);
                SetCursorPosition(25, 3); WriteLine("Números informados:");
                for (int i = 0; i < 10; i++)
                {
                    SetCursorPosition(25, 5 + i); Write($"{numeros[i]} ");
                }
                SetCursorPosition(25, 16); WriteLine("Pressione qualquer tecla para continuar...");
                ReadKey();

                do
                {
                    Clear();
                    Janela(15, 0, 75, 25, 's', ConsoleColor.DarkGray);

                    do
                    {
                        SetCursorPosition(25, 3); WriteLine("Escolha a ordem de exibição:");
                        SetCursorPosition(25, 5); WriteLine("1 - Crescente");
                        SetCursorPosition(25, 6); WriteLine("2 - Decrescente");
                        SetCursorPosition(25, 8); Write("Opção: ");
                        opcaoOrdena = ReadLine();
                        if (opcaoOrdena != "1" && opcaoOrdena != "2")
                        {
                            SetCursorPosition(25, 10); WriteLine("Opção inválida. Digite 1 ou 2.");
                            Thread.Sleep(1000);
                            Clear();
                            Janela(15, 0, 75, 25, 's', ConsoleColor.DarkGray);
                        }
                    } while (opcaoOrdena != "1" && opcaoOrdena != "2");

                    int[] numerosOrdenados = new int[10];
                    Array.Copy(numeros, numerosOrdenados, 10);

                    if (opcaoOrdena == "1")
                    {
                        Array.Sort(numerosOrdenados);
                        SetCursorPosition(25, 10); WriteLine("Números em ordem crescente:\n");
                    }
                    else
                    {
                        Array.Sort(numerosOrdenados);
                        Array.Reverse(numerosOrdenados);
                        SetCursorPosition(25, 10); WriteLine("Números em ordem decrescente:\n");
                    }

                    for (int i = 0; i < 10; i++)
                    {
                        SetCursorPosition(25, 12 + i); WriteLine($"{i + 1}º: {numerosOrdenados[i]}");
                    }

                    SetCursorPosition(25, 23); Write("Deseja ver em outra ordem? [Sim/Não]: ");
                    desejaContinuar = ReadLine()?.Trim() ?? "";

                } while (desejaContinuar.Equals("sim", StringComparison.OrdinalIgnoreCase) ||
                        desejaContinuar.Equals("s", StringComparison.OrdinalIgnoreCase));

                Clear();
                Janela(20, 7, 60, 10, 'd', ConsoleColor.DarkGray);
                SetCursorPosition(25, 8); WriteLine("Entendo.");
                SetCursorPosition(25, 9); WriteLine("Até a próxima! :)");
                Thread.Sleep(2000);
            }
        }
    }
}