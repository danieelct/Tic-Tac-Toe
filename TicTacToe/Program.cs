using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace TicTacToe
{
    internal class Program
    {
        static char[,] tabuleiro =
            {
                {'1', '2', '3'},
                {'4', '5', '6'},
                {'7', '8', '9'}
            };

        static char JogadorAtual = 'X';
        static Random random = new Random();
        static void Main(string[] args)
        {
            int jogadas = 0;
            bool jogoRodando = true;

            while (jogoRodando)
            {
                Console.Clear();
                ExibirTabuleiro();

                string escolha = "";

                if(JogadorAtual == 'X')
                {
                    Console.WriteLine($"\nSua vez, escolha uma posição (1-9): ");
                    escolha = Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("\nMagnus Carlsen ('O') está pensando...");
                    Thread.Sleep(1000); // Simula o tempo de pensamento do bot
                    escolha = ObterJogadaBot();
                }

                if(ProcessarJogada(escolha))
                {
                    jogadas++;

                    if(VerificarVitoria())
                    {
                        Console.Clear();
                        ExibirTabuleiro();
                        if (JogadorAtual == 'X')
                            Console.WriteLine($"\nVocê é o maioral!");
                        else
                            Console.WriteLine($"\nVocê foi destruido, quer um lencinho para enxugar seu choro?");

                        jogoRodando = false;
                    }
                    else if(jogadas == 9)
                    {
                        Console.Clear();
                        ExibirTabuleiro();
                        Console.WriteLine("\nDeu velha! O jogo empatou. Tirem as velinhas da sala.");

                        jogoRodando = false;
                    }
                    else
                    {
                        JogadorAtual = (JogadorAtual == 'X') ? 'O' : 'X';
                    }
                }
                else
                {
                    Console.WriteLine("Jogada inválida! Pressione qualquer tecla para tentar novamente... e escolha uma opção existente.");
                    Console.ReadKey();
                }
            }
        }

        static string ObterJogadaBot()
        {
            //Bot tenta ganhar
            string JogadaVitoria = ProcurarMelhorPosicao('O');
            if(!string.IsNullOrEmpty(JogadaVitoria))
            {
                return JogadaVitoria;
            }

            //Bot se defende das jogadas do jogador
            string JogadaDefensiva = ProcurarMelhorPosicao('X');
            if(!string.IsNullOrEmpty(JogadaDefensiva))
            {
                return JogadaDefensiva;
            }

            //Bot joga normalmente se não houver jogadas de vitória ou defesa
            while (true)
            {
                int numeroSorteado = random.Next(1, 10); // Gera um número aleatório entre 1 e 9
                string escolhaBot = numeroSorteado.ToString();

                // Verifica se esse número ainda está disponível no tabuleiro
                for (int i = 0; i < 3; i++ )
                {
                    for (int j = 0; j < 3; j++)
                    {

                        if (tabuleiro[i, j] == escolhaBot[0])
                        {
                            return escolhaBot; // Retorna a jogada válida do bot
                        }
                    }
                }
            }
        }
        //Função procurando casas iguais com espaços vazios no meio
        static string ProcurarMelhorPosicao(char alvo)
        {
            //Verifica linhas
            for (int i = 0; i < 3; i++)
            {
                string pos = AnalisarTresCasas(tabuleiro[i, 0], tabuleiro[i, 1], tabuleiro[i, 2], alvo);
                if (!string.IsNullOrEmpty(pos)) return pos;
            }
            //Verifica colunas
            for (int j = 0; j < 3; j++)
            {
                string pos = AnalisarTresCasas(tabuleiro[0, j], tabuleiro[1, j], tabuleiro[2, j], alvo);
            }

            //Verifica diagonal principal
            string diag1 = AnalisarTresCasas(tabuleiro[0, 0], tabuleiro[1, 1], tabuleiro[2, 2], alvo);
            if(!string.IsNullOrEmpty(diag1)) return diag1;

            //Verificiar diagonal secundária
            string diag2 = AnalisarTresCasas(tabuleiro[0, 2], tabuleiro[1, 1], tabuleiro[2, 0], alvo);
            if(!string.IsNullOrEmpty(diag2)) return diag2;

            return null; // Nenhuma jogada crucial encontrada
        }

        static string AnalisarTresCasas(char c1, char c2, char c3, char alvo)
        {
            int contagemAlvo = 0;
            char casaVazia = ' ';

            //Conta quantas peças do 'alvo' existem na linha/coluna/diagonal
            if (c1 == alvo) contagemAlvo++; else if (c1 != 'X' && c1 != 'O') casaVazia =c1;
            if (c2 == alvo) contagemAlvo++; else if (c2 != 'X' && c2 != 'O') casaVazia = c2;
            if (c3 == alvo) contagemAlvo++; else if (c3 != 'X' && c3 != 'O') casaVazia = c3;

            //Se tiver exatamente 2 peças do alvo e 1 casa vazia (identificada pelo número original)
            if(contagemAlvo == 2 && casaVazia != ' ')
            {
                return casaVazia.ToString(); // Retorna o numero da casa a ser marcada
            }

            return null;
        }

        static void ExibirTabuleiro()
        {
            Console.WriteLine("TicTacToe");
            Console.WriteLine("-----------------------");
            Console.WriteLine($"  {tabuleiro[0, 0]} | {tabuleiro[0, 1]} | {tabuleiro[0, 2]} ");
            Console.WriteLine(" ---+---+---");
            Console.WriteLine($"  {tabuleiro[1, 0]} | {tabuleiro[1, 1]} | {tabuleiro[1, 2]} ");
            Console.WriteLine(" ---+---+---");
            Console.WriteLine($"  {tabuleiro[2, 0]} | {tabuleiro[2, 1]} | {tabuleiro[2, 2]} ");
        }

        static bool ProcessarJogada(string escolha)
        {
            if(string.IsNullOrEmpty(escolha)) return false;

            for(int i = 0; i < 3; i++)
            {
                for(int j = 0; j < 3; j++)
                {
                    if(tabuleiro[i, j] == escolha[0] && escolha.Length == 1)
                    {
                        tabuleiro[i, j] = JogadorAtual;
                        return true;
                    }
                }
            }
            return false;
        }

        // Checa linhas, colunas e diagonais
        static bool VerificarVitoria()
        {
            for(int i = 0; i < 3; i++)
            {
                // Verificar Linhas e Colunas
                if (tabuleiro[i, 0] == tabuleiro[i, 1] && tabuleiro[i, 1] == tabuleiro[i, 2]) return true;
                if (tabuleiro[0, i] == tabuleiro[1, i] && tabuleiro[1, i] == tabuleiro[2, i]) return true;
            }

            // Verificar Diagonais
            if (tabuleiro[0, 0] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 2]) return true;
            if (tabuleiro[0, 2] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 0]) return true;

            return false;
        }
    }
}
