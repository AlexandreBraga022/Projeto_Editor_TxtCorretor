using System;
using System.IO;

namespace TrieRealTime
{
    // =========================================================
    // 1. ESTRUTURA AUXILIAR (Lista Customizada)
    // =========================================================
    public class ListaStringsCustomizada
    {
        private string[] _itens;
        private int _contador;

        public ListaStringsCustomizada()
        {
            _itens = new string[4];
            _contador = 0;
        }

        public void Adicionar(string item)
        {
            if (_contador == _itens.Length)
            {
                string[] novosItens = new string[_itens.Length * 2];
                for (int i = 0; i < _itens.Length; i++)
                {
                    novosItens[i] = _itens[i];
                }
                _itens = novosItens;
            }
            _itens[_contador] = item;
            _contador++;
        }

        public int Tamanho => _contador;

        public string Obter(int indice)
        {
            if (indice < 0 || indice >= _contador)
                throw new IndexOutOfRangeException();
            return _itens[indice];
        }
    }

    // =========================================================
    // 2. COMPONENTES DA ÁRVORE TRIE
    // =========================================================
    public class TrieNode
    {
        public TrieNode[] Filhos;
        public bool FimDePalavra;

        public TrieNode()
        {
            Filhos = new TrieNode[256];
            FimDePalavra = false;
        }
    }

    public class Trie
    {
        private TrieNode _raiz;

        public Trie()
        {
            _raiz = new TrieNode();
        }

        public void Inserir(string palavra)
        {
            TrieNode atual = _raiz;
            for (int i = 0; i < palavra.Length; i++)
            {
                char c = palavra[i];
                if (c >= 256) continue;

                if (atual.Filhos[c] == null)
                {
                    atual.Filhos[c] = new TrieNode();
                }
                atual = atual.Filhos[c];
            }
            atual.FimDePalavra = true;
        }

        public bool VerificarOrtografia(string palavra)
        {
            if (string.IsNullOrEmpty(palavra)) return false;

            TrieNode atual = _raiz;
            for (int i = 0; i < palavra.Length; i++)
            {
                char c = palavra[i];
                if (c >= 256 || atual.Filhos[c] == null) return false;
                atual = atual.Filhos[c];
            }
            return atual.FimDePalavra;
        }

        public ListaStringsCustomizada Autocompletar(string prefixo)
        {
            ListaStringsCustomizada resultados = new ListaStringsCustomizada();
            if (string.IsNullOrEmpty(prefixo)) return resultados;

            TrieNode atual = _raiz;
            for (int i = 0; i < prefixo.Length; i++)
            {
                char c = prefixo[i];
                if (c >= 256 || atual.Filhos[c] == null) return resultados;
                atual = atual.Filhos[c];
            }

            BuscarPalavras(atual, prefixo, resultados);
            return resultados;
        }

        private void BuscarPalavras(TrieNode no, string palavraAtual, ListaStringsCustomizada resultados)
        {
            if (resultados.Tamanho >= 5) return;

            if (no.FimDePalavra)
            {
                resultados.Adicionar(palavraAtual);
            }

            for (int i = 0; i < 256; i++)
            {
                if (no.Filhos[i] != null)
                {
                    BuscarPalavras(no.Filhos[i], palavraAtual + (char)i, resultados);
                }
            }
        }
    }

    // =========================================================
    // 3. GERENCIADOR DE HISTÓRICO (Undo/Redo via Lista Duplamente Encadeada)
    // =========================================================
    public class EstadoEditor
    {
        public string TextoCompleto;
        public int PosCursor;
        public EstadoEditor Anterior;
        public EstadoEditor Proximo;

        public EstadoEditor(string texto, int pos)
        {
            TextoCompleto = texto;
            PosCursor = pos;
        }
    }

    public class HistoricoEditor
    {
        private EstadoEditor _atual;

        public HistoricoEditor(string textoInicial, int posInicial)
        {
            _atual = new EstadoEditor(textoInicial, posInicial);
        }

        public void RegistrarEstado(string texto, int pos)
        {
            if (_atual.TextoCompleto == texto && _atual.PosCursor == pos) return;

            EstadoEditor novo = new EstadoEditor(texto, pos);
            _atual.Proximo = novo;
            novo.Anterior = _atual;
            _atual = novo;
        }

        public EstadoEditor Desfazer()
        {
            if (_atual.Anterior != null)
            {
                _atual = _atual.Anterior;
            }
            return _atual;
        }

        public EstadoEditor Refazer()
        {
            if (_atual.Proximo != null)
            {
                _atual = _atual.Proximo;
            }
            return _atual;
        }
    }

    // =========================================================
    // 4. PROGRAMA PRINCIPAL E EDITOR DE TEXTO
    // =========================================================
    class Program
    {
        static void Main(string[] args)
        {
            Trie dicionario = new Trie();
            string caminhoArquivo = "dicionario_1000words.txt";
            int totalPalavras = 0;

            if (File.Exists(caminhoArquivo))
            {
                using (StreamReader sr = new StreamReader(caminhoArquivo))
                {
                    string linha;
                    while ((linha = sr.ReadLine()) != null)
                    {
                        linha = linha.Trim().ToLower();
                        if (linha.Length > 0)
                        {
                            dicionario.Inserir(linha);
                            totalPalavras++;
                        }
                    }
                }
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========================================================");
            Console.WriteLine("  MEU EDITOR COM CORRETOR E AUTOCOMPLETAR INTELIGENTE");
            Console.WriteLine("=========================================================");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($" Dicionário ativo com {totalPalavras} palavras.");
            Console.WriteLine(" Comandos do Editor:");
            Console.WriteLine("   -> Setas Esquerda/Direita para navegar pela frase.");
            Console.WriteLine("   -> [TAB] Autocompleta a palavra onde o cursor está.");
            Console.WriteLine("   -> [Ctrl + Z] Desfaz a última alteração.");
            Console.WriteLine("   -> [Ctrl + Y] Refaz a última alteração desfeita.");
            Console.WriteLine("   -> [ENTER] Pula para um novo parágrafo abaixo.");
            Console.WriteLine("   -> [ESC] Finaliza a edição e fecha o programa.");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========================================================");
            Console.ResetColor();

            Console.WriteLine("\nComece a digitar seu texto abaixo:\n");

            int linhaDigitacao = Console.CursorTop;
            string textoCompleto = "";
            int posCursor = 0;

            HistoricoEditor historico = new HistoricoEditor(textoCompleto, posCursor);

            while (true)
            {
                int espacoDisponivel = Console.WindowWidth - 10;
                int janelaInicio = 0;

                if (posCursor >= espacoDisponivel)
                {
                    janelaInicio = posCursor - espacoDisponivel + 1;
                }

                int qtdCaracteres = Math.Min(textoCompleto.Length - janelaInicio, espacoDisponivel + 5);
                string textoExibicao = textoCompleto.Substring(janelaInicio, qtdCaracteres);

                string prefixoUi = janelaInicio > 0 ? "... " : "> ";

                Console.SetCursorPosition(0, linhaDigitacao);
                Console.Write(new string(' ', Console.WindowWidth - 1));

                Console.SetCursorPosition(0, linhaDigitacao);
                Console.Write(prefixoUi + textoExibicao);

                string palavraNoCursor = ObterPalavraNoCursor(textoCompleto, posCursor);

                RenderizarFeedbacks(dicionario, palavraNoCursor, linhaDigitacao + 2);

                int posicaoVisualX = prefixoUi.Length + (posCursor - janelaInicio);
                Console.SetCursorPosition(posicaoVisualX, linhaDigitacao);

                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Escape)
                {
                    break;
                }
                else if ((tecla.Modifiers & ConsoleModifiers.Control) != 0 && tecla.Key == ConsoleKey.Z)
                {
                    EstadoEditor estado = historico.Desfazer();
                    textoCompleto = estado.TextoCompleto;
                    posCursor = estado.PosCursor;
                }
                else if ((tecla.Modifiers & ConsoleModifiers.Control) != 0 && tecla.Key == ConsoleKey.Y)
                {
                    EstadoEditor estado = historico.Refazer();
                    textoCompleto = estado.TextoCompleto;
                    posCursor = estado.PosCursor;
                }
                else if (tecla.Key == ConsoleKey.LeftArrow)
                {
                    if (posCursor > 0) posCursor--;
                }
                else if (tecla.Key == ConsoleKey.RightArrow)
                {
                    if (posCursor < textoCompleto.Length) posCursor++;
                }
                else if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (posCursor > 0)
                    {
                        textoCompleto = textoCompleto.Remove(posCursor - 1, 1);
                        posCursor--;
                        historico.RegistrarEstado(textoCompleto, posCursor);
                    }
                }
                else if (tecla.Key == ConsoleKey.Delete)
                {
                    if (posCursor < textoCompleto.Length)
                    {
                        textoCompleto = textoCompleto.Remove(posCursor, 1);
                        historico.RegistrarEstado(textoCompleto, posCursor);
                    }
                }
                else if (tecla.Key == ConsoleKey.Enter)
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Console.SetCursorPosition(0, linhaDigitacao + i);
                        Console.Write(new string(' ', Console.WindowWidth - 1));
                    }

                    Console.SetCursorPosition(0, linhaDigitacao);
                    Console.WriteLine(textoCompleto);
                    Console.WriteLine();

                    linhaDigitacao = Console.CursorTop;
                    textoCompleto = "";
                    posCursor = 0;

                    historico = new HistoricoEditor(textoCompleto, posCursor);
                }
                else if (tecla.Key == ConsoleKey.Tab)
                {
                    if (!string.IsNullOrEmpty(palavraNoCursor))
                    {
                        ListaStringsCustomizada sugestoes = dicionario.Autocompletar(palavraNoCursor);
                        if (sugestoes.Tamanho > 0)
                        {
                            string melhorSugestao = sugestoes.Obter(0);

                            int start = posCursor - 1;
                            while (start >= 0 && char.IsLetter(textoCompleto[start])) start--;
                            start++;

                            int end = posCursor;
                            while (end < textoCompleto.Length && char.IsLetter(textoCompleto[end])) end++;

                            textoCompleto = textoCompleto.Remove(start, end - start).Insert(start, melhorSugestao + " ");
                            posCursor = start + melhorSugestao.Length + 1;

                            historico.RegistrarEstado(textoCompleto, posCursor);
                        }
                    }
                }
                else if (tecla.KeyChar >= 32 && tecla.KeyChar < 256)
                {
                    if ((tecla.Modifiers & ConsoleModifiers.Control) == 0)
                    {
                        textoCompleto = textoCompleto.Insert(posCursor, tecla.KeyChar.ToString());
                        posCursor++;
                        historico.RegistrarEstado(textoCompleto, posCursor);
                    }
                }
            }

            Console.SetCursorPosition(0, linhaDigitacao + 12);
            Console.WriteLine("\nEditor encerrado.");
        }

        // =========================================================
        // 5. FUNÇÕES AUXILIARES DE RENDERIZAÇÃO E TEXTO
        // =========================================================
        static string ObterPalavraNoCursor(string texto, int pos)
        {
            if (string.IsNullOrEmpty(texto) || pos == 0) return "";

            int start = pos - 1;
            while (start >= 0 && char.IsLetter(texto[start])) start--;
            start++;

            int end = pos;
            while (end < texto.Length && char.IsLetter(texto[end])) end++;

            if (end > start)
            {
                return texto.Substring(start, end - start).ToLower();
            }
            return "";
        }

        static void RenderizarFeedbacks(Trie dicionario, string palavra, int linhaInicial)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.SetCursorPosition(0, linhaInicial + i);
                Console.Write(new string(' ', Console.WindowWidth - 1));
            }

            if (string.IsNullOrEmpty(palavra)) return;

            Console.SetCursorPosition(0, linhaInicial);
            Console.Write("Status da Palavra no Cursor: ");
            if (dicionario.VerificarOrtografia(palavra))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("[Correta]");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("[Incorreta / Não reconhecida]");
            }
            Console.ResetColor();

            Console.SetCursorPosition(0, linhaInicial + 2);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Sugestões de Autocompletar:");
            Console.ResetColor();

            ListaStringsCustomizada sugestoes = dicionario.Autocompletar(palavra);
            if (sugestoes.Tamanho > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < sugestoes.Tamanho; i++)
                {
                    Console.SetCursorPosition(2, linhaInicial + 3 + i);
                    Console.Write("--> " + sugestoes.Obter(i));
                }
                Console.ResetColor();
            }
            else
            {
                Console.SetCursorPosition(2, linhaInicial + 3);
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("(Nenhuma sugestão encontrada)");
                Console.ResetColor();
            }
        }
    }
}