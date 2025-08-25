using DESAFIO_ANALISE_VENDAS1.Entities;
using System.Globalization;
using System.Linq;

namespace DESAFIO_ANALISE_VENDAS1 {
    internal class Program {
        static void Main(string[] args) {
            CultureInfo CI = CultureInfo.InvariantCulture;
            try {
                // COLOQUEI COMO UMA VAR PARA FACILITAR, MAS NORMALMENTE O PROGRAMA PEDE PARA QUE O USUÁRIO INSIRA O CAMINHO A SER LIDO
                // string sourcePath = @"C:\Users\vinib\OneDrive\Área de Trabalho\base_de_dados.csv";

                Console.Write("Entre o caminho do arquivo: ");
                string sourcePath = Console.ReadLine();

                PulaLinha();

                List<Sale> list = new List<Sale>();

                using(StreamReader sr = File.OpenText(sourcePath)) {
                    while(!sr.EndOfStream) {
                        string[] dados = sr.ReadLine().Split(',');

                        int month = int.Parse(dados[0]);
                        int year = int.Parse(dados[1]);
                        string seller = dados[2];
                        int items = int.Parse(dados[3]);
                        double total = double.Parse(dados[4], CI);

                        list.Add(new Sale(month, year, seller, items, total));
                    }
                }

                PulaLinha();

                var primeirasVendas = list
                    .Where(p => p.Year == 2016)
                    .OrderByDescending(p => p.AveragePrice())
                    .Take(5);

                Console.WriteLine("Cinco primeiras vendas de 2016 de maior preço médio: ");
                foreach(Sale obj in primeirasVendas) {
                    Console.WriteLine(obj);
                }

                PulaLinha();

                var vendasLogan = list
                    .Where(p => p.Seller == "Logan" && (p.Month == 1 || p.Month == 7))
                    .Sum(p => p.Total);

                Console.WriteLine($"Valor total vendido pelo vendedor Logan nos meses 1 e 7 = {vendasLogan.ToString("F2", CI)}");



            }catch(Exception ex) {
                Console.WriteLine("--------------------------------------------------------");
                Console.WriteLine($"Erro ocorrido: {ex.Message}");
            }
        }

        static void PulaLinha() {
            Console.WriteLine();
        }
    }
}
