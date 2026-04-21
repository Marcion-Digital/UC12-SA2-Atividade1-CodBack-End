using System;

namespace Atividade {
    class Program {
        static void Main(string[] args) {
            string continuar = "S";

            Console.WriteLine("\n=============================================");
            Console.WriteLine("       SISTEMA DE CONTROLE DE CLIENTES       ");
            Console.WriteLine("                 BEM VINDO!                  ");
            Console.WriteLine("=============================================\n");

            while (continuar == "S") {
                // Console.Clear();

                Console.WriteLine("Informar Nome:");
                string var_nome = Console.ReadLine();
                
                Console.WriteLine("Informar Endereço:");
                string var_endereco = Console.ReadLine();
                
                Console.WriteLine("Pessoa Física (f) ou Jurídica (j)?");
                string var_tipo = Console.ReadLine().ToUpper();

                if (var_tipo == "F") {
                    Pessoa_Fisica pf = new Pessoa_Fisica() { nome = var_nome, endereco = var_endereco };
                    
                    Console.WriteLine("Informar CPF:");
                    pf.cpf = Console.ReadLine();

                    Console.WriteLine("Informar RG:");
                    pf.rg = Console.ReadLine();
                    
                    float val_pag = LerValor("Informar Valor de Compra:");
                    pf.Pagar_Imposto(val_pag);

                    ExibirDados(pf, "Pessoa Física", pf.cpf, pf.rg);
                } else if (var_tipo == "J") {
                    Pessoa_Juridica pj = new Pessoa_Juridica() { nome = var_nome, endereco = var_endereco };
                    
                    Console.WriteLine("Informar CNPJ:");
                    pj.cnpj = Console.ReadLine();
                    
                    Console.WriteLine("Informar IE:");
                    pj.ie = Console.ReadLine();
                    
                    float val_pag = LerValor("Informar Valor de Compra:");
                    pj.Pagar_Imposto(val_pag);

                    ExibirDados(pj, "Pessoa Jurídica", pj.cnpj, pj.ie);
                } else {
                    Console.WriteLine("Tipo de Cliente Inválido!");
                }

                Console.WriteLine("Deseja incluir novos dados? (S/N)");
                continuar = Console.ReadLine().ToUpper();
            }

            Console.WriteLine("\n=============================================");
            Console.WriteLine("              SISTEMA ENCERRADO              ");
            Console.WriteLine("                  Até Logo!                  ");
            Console.WriteLine("=============================================\n");

            System.Threading.Thread.Sleep(1500);
        }

        static void ExibirDados(Clientes c, string strTipoPessoa, string strCpfCnpj, string strRgIe) {
            string strTextoCpfCnpj = "CNPJ .............:";
            string strTextoRgIe = "IE ...............:";
            if(strTipoPessoa == "Pessoa Física") {
                strTextoCpfCnpj = "CPF ..............:";
                strTextoRgIe = "RG ...............:";
            }
            Console.WriteLine("\n---------------------------------------------");
            Console.WriteLine("              "+strTipoPessoa+"              ");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine($"Nome .............: {c.nome}");
            Console.WriteLine($"Endereço .........: {c.endereco}");
            Console.WriteLine($"{strTextoCpfCnpj} {strCpfCnpj}");
            Console.WriteLine($"{strTextoRgIe} {strRgIe}");
            Console.WriteLine($"Valor de Compra ..: {c.valor:C}");
            Console.WriteLine($"Imposto ..........: {c.valor_imposto:C}");
            Console.WriteLine($"Total a Pagar ....: {c.total:C}");
            Console.WriteLine("=============================================\n");
        }

        static float LerValor(string mensagem) {
            Console.WriteLine(mensagem);
            float.TryParse(Console.ReadLine(), out float resultado);
            return resultado;
        }
    }
}
