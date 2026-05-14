using System;

namespace Atividade
{
    class Program
    {
        static void Main(string[] args)
        {
            float val_pag;

            Console.WriteLine("Informar Nome");
            string var_nome = Console.ReadLine();

            Console.WriteLine("Informar Endereço");
            string var_endereco = Console.ReadLine();

            // CORREÇÃO 1: Removi a barra "/" que estava sobrando no final desta linha
            Console.WriteLine("Pessoa Física (f) ou Jurídica (j)?"); 
            
            // CORREÇÃO 2: Garantir que var_tipo seja lido corretamente
            string var_tipo = Console.ReadLine();

            if (var_tipo == "f")
            {
                // ----- Pessoa Física -----
                Pessoa_Fisica pf = new Pessoa_Fisica();
                pf.nome = var_nome;
                pf.endereco = var_endereco;

                Console.WriteLine("Informar CPF:");
                pf.cpf = Console.ReadLine();

                Console.WriteLine("Informar RG:");
                pf.rg = Console.ReadLine();

                Console.WriteLine("Informar Valor de Compra:");
                val_pag = float.Parse(Console.ReadLine());

                pf.Pagar_Imposto(val_pag);

                Console.WriteLine("// ----- Pessoa Física -----");
                Console.WriteLine("Nome ..........: " + pf.nome);
                Console.WriteLine("Endereço ............: " + pf.endereco);
                Console.WriteLine("CPF ............: " + pf.cpf);
                Console.WriteLine("RG ...........: " + pf.rg);
                // Usei pf.valor (certifique-se que esse atributo existe na sua classe)
                Console.WriteLine("Valor de compra: " + pf.valor.ToString("c"));
                Console.WriteLine("Imposto .......: " + pf.valor_imposto.ToString("c"));
                Console.WriteLine("Total a Pagar : " + pf.total.ToString("c"));
            }   

            if (var_tipo == "j")
            {
                // ----- Pessoa Jurídica -----
                Pessoa_Juridica pj = new Pessoa_Juridica();
                pj.nome = var_nome;
                pj.endereco = var_endereco;

                Console.WriteLine("Informar CNPJ:");
                pj.cnpj = Console.ReadLine();

                Console.WriteLine("Informar IE:");
                pj.ie = Console.ReadLine();

                Console.WriteLine("Informar Valor de Compra:");
                val_pag = float.Parse(Console.ReadLine());

                pj.Pagar_Imposto(val_pag);

                Console.WriteLine("----- Pessoa Jurídica-----");
                Console.WriteLine("Nome ..........: " + pj.nome);
                Console.WriteLine("Endereço ............: " + pj.endereco);
                Console.WriteLine("CNPJ ...........: " + pj.cnpj);
                Console.WriteLine("IE .............: " + pj.ie);
                Console.WriteLine("Valor de Compra: " + pj.valor.ToString("c"));
                Console.WriteLine("Imposto ...........: " + pj.valor_imposto.ToString("c"));
                Console.WriteLine("Total a Pagar : " + pj.total.ToString("c"));
            }
        }
    }
}